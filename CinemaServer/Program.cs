using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Newtonsoft.Json;
using CinemaModels;
using CinemaServer;

class Program {
    static DatabaseService db = new DatabaseService();
    static void Main(string[] args) {
        TcpListener server = new TcpListener(IPAddress.Any, 8080);
        server.Start();
        Console.WriteLine("SERVER STARTED on 8080...");
        while(true) {
            var client = server.AcceptTcpClient();
            new Thread(() => Handle(client)).Start();
        }
    }
    static void Handle(TcpClient client) {
        try {
            var stream = client.GetStream();
            byte[] buf = new byte[8192];
            while(true) {
                int read = stream.Read(buf, 0, buf.Length);
                if(read == 0) break;
                string json = Encoding.UTF8.GetString(buf, 0, read);
                var req = JsonConvert.DeserializeObject<NetworkPacket>(json);
                if(req == null) continue;
                var resp = new NetworkPacket { Command = req.Command };
                Console.WriteLine("CMD: " + req.Command);

                if(req.Command == "GET_MOVIES") {
                    bool isAdmin = req.JsonData == "ADMIN";
                    resp.JsonData = JsonConvert.SerializeObject(db.GetAllMovies(isAdmin));
                }
                else if(req.Command == "GET_ALL_SESSIONS") {
                    resp.JsonData = JsonConvert.SerializeObject(db.GetAllSessions());
                }
                else if(req.Command == "GET_SESSIONS") resp.JsonData = JsonConvert.SerializeObject(db.GetSessions(long.Parse(req.JsonData)));
                else if(req.Command == "GET_TAKEN") resp.JsonData = JsonConvert.SerializeObject(db.GetTickets(long.Parse(req.JsonData)));
                else if(req.Command == "BOOK") {
                    var t = JsonConvert.DeserializeObject<Ticket>(req.JsonData);
                    resp.JsonData = db.Book(t) ? "OK" : "FAIL";
                }
                else if(req.Command == "REGISTER") {
                    var u = JsonConvert.DeserializeObject<User>(req.JsonData);
                    resp.JsonData = db.Register(u) ? "OK" : "FAIL";
                }
                else if(req.Command == "LOGIN") {
                    var u = JsonConvert.DeserializeObject<User>(req.JsonData);
                    var found = db.Login(u.Phone, u.Password);
                    resp.JsonData = found != null ? JsonConvert.SerializeObject(found) : "FAIL";
                }
                else if(req.Command == "GET_HISTORY") {
                    resp.JsonData = JsonConvert.SerializeObject(db.GetUserHistory(req.JsonData));
                }
                else if(req.Command == "GET_ALL_TICKETS") {
                    resp.JsonData = JsonConvert.SerializeObject(db.GetUserHistory("ALL"));
                }
                else if(req.Command == "ADD_MOVIE") {
                    var m = JsonConvert.DeserializeObject<Movie>(req.JsonData);
                    resp.JsonData = db.AddMovie(m).ToString();
                }
                else if(req.Command == "ADD_SESSION") {
                    var s = JsonConvert.DeserializeObject<Session>(req.JsonData);
                    bool ok = db.AddSession(s);
                    resp.JsonData = ok ? "OK" : "BUSY";
                }
                else if(req.Command == "DEL_MOVIE") {
                    db.DeleteMovie(long.Parse(req.JsonData));
                    resp.JsonData = "OK";
                }
                else if(req.Command == "DEL_SESSION") {
                    db.DeleteSession(long.Parse(req.JsonData));
                    resp.JsonData = "OK";
                }

                byte[] outBytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(resp));
                stream.Write(outBytes, 0, outBytes.Length);
            }
        } catch {} finally { client.Close(); }
    }
}

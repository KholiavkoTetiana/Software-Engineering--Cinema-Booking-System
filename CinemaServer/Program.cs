using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Newtonsoft.Json;
using CinemaModels;
using CinemaServer;

class Program
{
    // Ось тут ми створюємо сервіс бази даних один раз
    static DatabaseService db = new DatabaseService();

    static void Main(string[] args)
    {
        Console.Title = "Cinema TCP Server";
        TcpListener server = new TcpListener(IPAddress.Any, 8080);
        server.Start();
        Console.WriteLine("Сервер запущено. Чекаю підключень...");

        while (true)
        {
            var client = server.AcceptTcpClient();
            // Запускаємо обробку клієнта в новому потоці
            new Thread(() => HandleClient(client)).Start();
        }
    }

    static void HandleClient(TcpClient client)
    {
        try
        {
            var stream = client.GetStream();
            byte[] buffer = new byte[8192];
            int bytesRead;

            while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) != 0)
            {
                string json = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                var request = JsonConvert.DeserializeObject<NetworkPacket>(json);
                
                // Перевірка на null, якщо прийшло сміття
                if (request == null) continue;

                var response = new NetworkPacket { Command = request.Command };

                Console.WriteLine($"Команда: {request.Command}");

                switch (request.Command)
                {
                    case "GET_MOVIES":
                        response.JsonData = JsonConvert.SerializeObject(db.GetAllMovies());
                        break;
                    case "GET_SESSIONS":
                        // Тут може бути помилка, якщо JsonData пустий, додамо перевірку
                        if (long.TryParse(request.JsonData, out long mid))
                        {
                            response.JsonData = JsonConvert.SerializeObject(db.GetSessionsForMovie(mid));
                        }
                        else 
                        {
                            response.JsonData = "[]"; 
                        }
                        break;
                    case "GET_TAKEN_SEATS":
                        if (long.TryParse(request.JsonData, out long sid))
                        {
                            response.JsonData = JsonConvert.SerializeObject(db.GetTakenSeats(sid));
                        }
                        break;
                    case "BOOK_TICKET":
                        var ticket = JsonConvert.DeserializeObject<Ticket>(request.JsonData);
                        if (ticket != null)
                        {
                            bool ok = db.BookTicket(ticket);
                            response.JsonData = ok ? "OK" : "BUSY";
                        }
                        break;
                    case "ADD_MOVIE":
                        var m = JsonConvert.DeserializeObject<Movie>(request.JsonData);
                        if (m != null) db.AddMovie(m);
                        response.JsonData = "OK";
                        break;
                }

                // Відправка відповіді
                string jsonResponse = JsonConvert.SerializeObject(response);
                byte[] respBytes = Encoding.UTF8.GetBytes(jsonResponse);
                stream.Write(respBytes, 0, respBytes.Length);
            }
        }
        catch(Exception ex) 
        { 
            Console.WriteLine("Error: " + ex.Message); 
        }
        finally
        {
            client.Close();
        }
    }
}
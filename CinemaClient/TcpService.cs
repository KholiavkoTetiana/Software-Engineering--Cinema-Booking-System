using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using CinemaModels;
using Newtonsoft.Json;
namespace CinemaClient {
    public class TcpService {
        public async Task<NetworkPacket> Send(string cmd, string data = "") {
            try {
                using var client = new TcpClient();
                await client.ConnectAsync("127.0.0.1", 8080);
                var stream = client.GetStream();
                var req = new NetworkPacket { Command = cmd, JsonData = data };
                byte[] bytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(req));
                await stream.WriteAsync(bytes, 0, bytes.Length);
                byte[] buf = new byte[8192];
                int read = await stream.ReadAsync(buf, 0, buf.Length);
                return JsonConvert.DeserializeObject<NetworkPacket>(Encoding.UTF8.GetString(buf, 0, read));
            } catch (Exception ex) { return new NetworkPacket { Command="ERROR", JsonData=ex.Message }; }
        }
    }
}

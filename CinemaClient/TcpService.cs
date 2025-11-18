using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using CinemaModels;
using Newtonsoft.Json;

namespace CinemaClient
{
    public class TcpService
    {
        private TcpClient _client;
        private NetworkStream _stream;

        // Підключення до сервера
        private async Task ConnectAsync()
        {
            if (_client == null || !_client.Connected)
            {
                _client = new TcpClient();
                // Вимога: Використання конструкції try{}catch{}
                try
                {
                    await _client.ConnectAsync("127.0.0.1", 8080);
                    _stream = _client.GetStream();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Connection error: {ex.Message}");
                    _client = null;
                }
            }
        }

        // Універсальний метод відправки запиту
        public async Task<NetworkPacket> SendRequestAsync(NetworkPacket packet)
        {
            try
            {
                await ConnectAsync();
                if (_stream == null) 
                    throw new Exception("Cannot connect to server.");

                string jsonRequest = JsonConvert.SerializeObject(packet);
                byte[] requestBytes = Encoding.UTF8.GetBytes(jsonRequest);
                await _stream.WriteAsync(requestBytes, 0, requestBytes.Length);

                byte[] buffer = new byte[4096];
                int bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length);
                string jsonResponse = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                var responsePacket = JsonConvert.DeserializeObject<NetworkPacket>(jsonResponse);
                if(responsePacket.Command == "ERROR")
                    throw new Exception(responsePacket.Payload);
                
                return responsePacket;
            }
            catch (Exception ex)
            {
                // У випадку помилки, повертаємо її
                return new NetworkPacket { Command = "ERROR", Payload = ex.Message };
            }
        }
    }
}
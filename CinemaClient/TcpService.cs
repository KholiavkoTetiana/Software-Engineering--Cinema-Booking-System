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
        // Виправлено: Прибрано '?' щоб не було конфлікту з налаштуваннями
        private TcpClient _client;
        private NetworkStream _stream;

        private async Task ConnectAsync()
        {
            if (_client == null || !_client.Connected)
            {
                _client = new TcpClient();
                try
                {
                    await _client.ConnectAsync("127.0.0.1", 8080);
                    _stream = _client.GetStream();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Connection error: " + ex.Message);
                    _client = null;
                }
            }
        }

        public async Task<NetworkPacket> SendRequestAsync(NetworkPacket packet)
        {
            try
            {
                await ConnectAsync();
                
                // Якщо не вдалось підключитись
                if (_stream == null) 
                    return new NetworkPacket { Command = "ERROR", JsonData = "No connection to server" };

                // 1. Серіалізація і відправка
                string jsonRequest = JsonConvert.SerializeObject(packet);
                byte[] requestBytes = Encoding.UTF8.GetBytes(jsonRequest);
                await _stream.WriteAsync(requestBytes, 0, requestBytes.Length);

                // 2. Читання відповіді
                byte[] buffer = new byte[8192]; // 8KB буфер
                int bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length);
                string jsonResponse = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                // 3. Десеріалізація
                var response = JsonConvert.DeserializeObject<NetworkPacket>(jsonResponse);
                
                if (response == null)
                    return new NetworkPacket { Command = "ERROR", JsonData = "Empty response" };
                
                return response;
            }
            catch (Exception ex)
            {
                // Повертаємо помилку, щоб клієнт не падав
                return new NetworkPacket { Command = "ERROR", JsonData = ex.Message };
            }
        }
    }
}
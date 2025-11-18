using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Newtonsoft.Json;
using CinemaModels;

namespace CinemaServer
{
    public class ClientHandler
    {
        private readonly TcpClient _client;
        private readonly DatabaseService _dbService;

        public ClientHandler(TcpClient client, DatabaseService dbService)
        {
            _client = client;
            _dbService = dbService;
        }

        // Обробка клієнта
        public void HandleClient()
        {
            NetworkStream stream = _client.GetStream();
            byte[] buffer = new byte[4096];
            int bytesRead;

            // Вимога: Використання конструкції try{}catch{}
            try
            {
                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) != 0)
                {
                    string requestJson = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    Console.WriteLine($"[Server] Received: {requestJson}");
                    
                    var packet = JsonConvert.DeserializeObject<NetworkPacket>(requestJson);
                    var responsePacket = ProcessPacket(packet);

                    string responseJson = JsonConvert.SerializeObject(responsePacket);
                    byte[] responseBytes = Encoding.UTF8.GetBytes(responseJson);
                    stream.Write(responseBytes, 0, responseBytes.Length);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Server] Error handling client: {ex.Message}");
            }
            finally
            {
                _client.Close();
                Console.WriteLine("[Server] Client disconnected.");
            }
        }

        // Обробка команд від клієнта
        private NetworkPacket ProcessPacket(NetworkPacket packet)
        {
            var response = new NetworkPacket { Command = packet.Command };
            try
            {
                switch (packet.Command)
                {
                    case "GET_MOVIES":
                        var movies = _dbService.GetMovies();
                        response.Payload = JsonConvert.SerializeObject(movies);
                        break;
                    
                    case "GET_SESSIONS":
                        long movieId = JsonConvert.DeserializeObject<long>(packet.Payload);
                        var sessions = _dbService.GetSessions(movieId);
                        response.Payload = JsonConvert.SerializeObject(sessions);
                        break;

                    case "GET_SEATS":
                        long sessionId = JsonConvert.DeserializeObject<long>(packet.Payload);
                        var seats = _dbService.GetBookedSeats(sessionId);
                        response.Payload = JsonConvert.SerializeObject(seats);
                        break;

                    case "BOOK_SEAT":
                        var bookingDetails = JsonConvert.DeserializeObject<dynamic>(packet.Payload);
                        long sId = bookingDetails.SessionId;
                        int row = bookingDetails.Row;
                        int num = bookingDetails.Number;
                        bool success = _dbService.BookSeat(sId, row, num);
                        response.Payload = JsonConvert.SerializeObject(success);
                        break;

                    default:
                        throw new Exception("Unknown command");
                }
            }
            catch (Exception ex)
            {
                response.Command = "ERROR";
                response.Payload = ex.Message;
            }
            return response;
        }
    }
}
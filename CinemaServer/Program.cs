using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using CinemaServer;

class Program
{
    static void Main(string[] args)
    {
        Console.Title = "Cinema Server";
        
        // 1. Створюємо сервіс БД
        var dbService = new DatabaseService();

        // 2. Запускаємо TCP-сервер
        TcpListener server = new TcpListener(IPAddress.Any, 8080);
        server.Start();
        Console.WriteLine("Server started on port 8080...");

        while (true)
        {
            // 3. Чекаємо на нове підключення
            TcpClient clientSocket = server.AcceptTcpClient();
            Console.WriteLine("Client connected!");

            // 4. Створюємо обробник для клієнта і запускаємо в новому потоці
            var clientHandler = new ClientHandler(clientSocket, dbService);
            var clientThread = new Thread(clientHandler.HandleClient);
            clientThread.Start();
        }
    }
}
using System;
using System.Collections.Generic;

namespace CinemaModels
{
    public class Movie
    {
        public long Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public int DurationMinutes { get; set; }
        // Для простоти використаємо локальні кольори або заглушки, якщо URL не вантажить
        public string PosterUrl { get; set; } = ""; 
    }

    public class Session
    {
        public long Id { get; set; }
        public long MovieId { get; set; }
        public string HallName { get; set; } = "";
        public DateTime StartTime { get; set; } // Тут дата і час разом
        public decimal Price { get; set; }
        
        // Додаткові поля для зручності відображення (Data Binding)
        public string TimeOnly => StartTime.ToString("HH:mm");
        public string DateOnly => StartTime.ToString("dd.MM.yyyy");
        public string FullInfo => $"{HallName} | {TimeOnly} | {Price} грн";
    }

    public class Ticket
    {
        public long Id { get; set; }
        public long SessionId { get; set; }
        public int Row { get; set; }
        public int SeatNumber { get; set; }
        public string CustomerName { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public bool IsPaid { get; set; }
    }

    // Пакет для спілкування Клієнт-Сервер
    public class NetworkPacket
    {
        public string Command { get; set; } = "";
        public string JsonData { get; set; } = "";
    }
}
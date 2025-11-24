using System;
namespace CinemaModels {
    public class Movie {
        public long Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public int DurationMinutes { get; set; }
        public string PosterUrl { get; set; } = "";
    }
    public class Session {
        public long Id { get; set; }
        public long MovieId { get; set; }
        public string HallName { get; set; } = "";
        public DateTime StartTime { get; set; }
        public decimal Price { get; set; }
        public string TimeOnly => StartTime.ToString("HH:mm");
        public string DateOnly => StartTime.ToString("dd.MM.yyyy");
        public string FullInfo => $"{DateOnly} {TimeOnly} | {HallName} | {Price} грн";
    }
    public class Ticket {
        public long Id { get; set; }
        public long SessionId { get; set; }
        public int Row { get; set; }
        public int SeatNumber { get; set; }
        
        // Розширені дані (тепер вони точно є!)
        public string CustomerName { get; set; } = "";
        public string CustomerPhone { get; set; } = "";
        public string CustomerEmail { get; set; } = ""; // Додано
        public string CardNumber { get; set; } = "";    // Додано
        
        public bool IsPaid { get; set; }
        
        // Для історії
        public string MovieTitle { get; set; } = "";
        public string SessionDate { get; set; } = "";
    }
    public class User {
        public long Id { get; set; }
        public string Phone { get; set; } = "";
        public string Password { get; set; } = "";
        public string Name { get; set; } = "";
    }
    public class NetworkPacket {
        public string Command { get; set; } = "";
        public string JsonData { get; set; } = "";
    }
}

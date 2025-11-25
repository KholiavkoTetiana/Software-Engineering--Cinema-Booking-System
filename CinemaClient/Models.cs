using System;
namespace CinemaModels {
    public class Movie {
        public long Id { get; set; }
        public string Title { get; set; } = "";
        public string Genre { get; set; } = "";   // ← додати
        public int DurationMinutes { get; set; }  // ← додати
        public string DurationFormatted => $"{DurationMinutes / 60} год {DurationMinutes % 60} хв"; // ← додати
        public string PosterUrl { get; set; } = "";
        public bool IsAdmin { get; set; }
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
        public string MovieTitle { get; set; } = "";
    }
    public class Ticket {
        public long Id { get; set; }
        public long SessionId { get; set; }
        public int Row { get; set; }
        public int SeatNumber { get; set; }
        public string CustomerName { get; set; } = "";
        public string CustomerPhone { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public string CardNumber { get; set; } = "";
        public bool IsPaid { get; set; }
        public string MovieTitle { get; set; } = "";
        public string SessionDate { get; set; } = "";
        public string FullInfo => $"{MovieTitle} | {SessionDate} | Ряд {Row} Місце {SeatNumber} | {CustomerName} ({CustomerPhone})";
    }
    public class User {
        public long Id { get; set; }
        public string Phone { get; set; } = "";
        public string Password { get; set; } = "";
        public string Name { get; set; } = "";
        public bool IsAdmin { get; set; }
    }
    public class NetworkPacket {
        public string Command { get; set; } = "";
        public string JsonData { get; set; } = "";
    }
}

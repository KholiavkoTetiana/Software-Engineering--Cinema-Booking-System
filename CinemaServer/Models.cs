using System.Collections.Generic;

namespace CinemaModels
{
    // Вимога: Поля класів повинні містити методи GET та SET.
    public class Movie
    {
        public long Id { get; set; }
        public string? Title { get; set; }       // Додали ?
        public string? Description { get; set; } // Додали ?
        public string? PosterUrl { get; set; }
    }

    public class Session
    {
        public long Id { get; set; }
        public long MovieId { get; set; }
        public string? ShowTime { get; set; }    // Додали ?
        public string? HallName { get; set; }    // Додали ?
        public int Price { get; set; }
        public string? MovieTitle { get; set; }  // Додали ?
    }

    public class Seat
    {
        public int Row { get; set; }
        public int Number { get; set; }
        public bool IsBooked { get; set; }
    }

    // Клас для спілкування по TCP
    public class NetworkPacket
    {
        public string? Command { get; set; }     // Додали ?
        public string? Payload { get; set; } // Дані у форматі JSON
    }
}
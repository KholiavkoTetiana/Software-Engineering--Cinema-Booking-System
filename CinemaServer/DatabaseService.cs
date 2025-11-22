using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using CinemaModels;
using System;

namespace CinemaServer
{
    public class DatabaseService
    {
        private readonly string _connStr = "Data Source=cinema_v2.db";

        public DatabaseService()
        {
            Initialize();
        }

        private void Initialize()
        {
            using var conn = new SqliteConnection(_connStr);
            conn.Open();
            
            // Створюємо таблиці
            var sql = @"
                CREATE TABLE IF NOT EXISTS Movies (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT, Description TEXT, Duration INTEGER, PosterUrl TEXT
                );
                CREATE TABLE IF NOT EXISTS Sessions (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    MovieId INTEGER, HallName TEXT, StartTime TEXT, Price DECIMAL
                );
                CREATE TABLE IF NOT EXISTS Tickets (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    SessionId INTEGER, Row INTEGER, SeatNumber INTEGER, 
                    CustomerName TEXT, CustomerEmail TEXT, IsPaid INTEGER
                );";
            
            using var cmd = new SqliteCommand(sql, conn);
            cmd.ExecuteNonQuery();

            // Додамо демо-дані, якщо база пуста
            var checkCmd = new SqliteCommand("SELECT COUNT(*) FROM Movies", conn);
            if ((long)checkCmd.ExecuteScalar() == 0)
            {
                AddMovie(new Movie { Title = "Дюна 2", Description = "Епічна фантастика", DurationMinutes = 166, PosterUrl = "https://placeholder.co/200" });
                AddMovie(new Movie { Title = "Панда Кунг-Фу 4", Description = "Мультфільм", DurationMinutes = 94, PosterUrl = "https://placeholder.co/200" });
                
                // Додамо сеанси на сьогодні і завтра
                AddSession(new Session { MovieId = 1, HallName = "RED", StartTime = DateTime.Now.Date.AddHours(18), Price = 200 });
                AddSession(new Session { MovieId = 1, HallName = "BLUE", StartTime = DateTime.Now.Date.AddDays(1).AddHours(20), Price = 220 });
                AddSession(new Session { MovieId = 2, HallName = "KIDS", StartTime = DateTime.Now.Date.AddHours(14), Price = 150 });
            }
        }

        // --- API ДЛЯ КЛІЄНТА ---

        public List<Movie> GetAllMovies()
        {
            var list = new List<Movie>();
            using var conn = new SqliteConnection(_connStr);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT * FROM Movies", conn);
            using var r = cmd.ExecuteReader();
            while(r.Read()) list.Add(new Movie { 
                Id = Convert.ToInt64(r["Id"]), 
                Title = r["Title"].ToString(), 
                Description = r["Description"].ToString(),
                DurationMinutes = Convert.ToInt32(r["Duration"])
            });
            return list;
        }

        public List<Session> GetSessionsForMovie(long movieId)
        {
            var list = new List<Session>();
            using var conn = new SqliteConnection(_connStr);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT * FROM Sessions WHERE MovieId = @mid", conn);
            cmd.Parameters.AddWithValue("@mid", movieId);
            using var r = cmd.ExecuteReader();
            while(r.Read()) list.Add(new Session {
                Id = Convert.ToInt64(r["Id"]),
                MovieId = Convert.ToInt64(r["MovieId"]),
                HallName = r["HallName"].ToString(),
                StartTime = DateTime.Parse(r["StartTime"].ToString()),
                Price = Convert.ToDecimal(r["Price"])
            });
            return list;
        }

        public List<Ticket> GetTakenSeats(long sessionId)
        {
            var list = new List<Ticket>();
            using var conn = new SqliteConnection(_connStr);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT Row, SeatNumber FROM Tickets WHERE SessionId = @sid", conn);
            cmd.Parameters.AddWithValue("@sid", sessionId);
            using var r = cmd.ExecuteReader();
            while(r.Read()) list.Add(new Ticket { Row = Convert.ToInt32(r["Row"]), SeatNumber = Convert.ToInt32(r["SeatNumber"]) });
            return list;
        }

        public bool BookTicket(Ticket t)
        {
            using var conn = new SqliteConnection(_connStr);
            conn.Open();
            // Перевірка чи місце вільне
            var check = new SqliteCommand("SELECT COUNT(*) FROM Tickets WHERE SessionId=@sid AND Row=@r AND SeatNumber=@sn", conn);
            check.Parameters.AddWithValue("@sid", t.SessionId);
            check.Parameters.AddWithValue("@r", t.Row);
            check.Parameters.AddWithValue("@sn", t.SeatNumber);
            if ((long)check.ExecuteScalar() > 0) return false;

            // Бронювання
            var cmd = new SqliteCommand("INSERT INTO Tickets (SessionId, Row, SeatNumber, CustomerName, CustomerEmail, IsPaid) VALUES (@sid, @r, @sn, @name, @email, 1)", conn);
            cmd.Parameters.AddWithValue("@sid", t.SessionId);
            cmd.Parameters.AddWithValue("@r", t.Row);
            cmd.Parameters.AddWithValue("@sn", t.SeatNumber);
            cmd.Parameters.AddWithValue("@name", t.CustomerName);
            cmd.Parameters.AddWithValue("@email", t.CustomerEmail);
            cmd.ExecuteNonQuery();
            return true;
        }

        // --- API ДЛЯ АДМІНА ---
        public void AddMovie(Movie m)
        {
            using var conn = new SqliteConnection(_connStr);
            conn.Open();
            var cmd = new SqliteCommand("INSERT INTO Movies (Title, Description, Duration, PosterUrl) VALUES (@t, @d, @dur, @url)", conn);
            cmd.Parameters.AddWithValue("@t", m.Title);
            cmd.Parameters.AddWithValue("@d", m.Description);
            cmd.Parameters.AddWithValue("@dur", m.DurationMinutes);
            cmd.Parameters.AddWithValue("@url", m.PosterUrl);
            cmd.ExecuteNonQuery();
        }

        public void AddSession(Session s)
        {
            using var conn = new SqliteConnection(_connStr);
            conn.Open();
            var cmd = new SqliteCommand("INSERT INTO Sessions (MovieId, HallName, StartTime, Price) VALUES (@mid, @hall, @time, @price)", conn);
            cmd.Parameters.AddWithValue("@mid", s.MovieId);
            cmd.Parameters.AddWithValue("@hall", s.HallName);
            cmd.Parameters.AddWithValue("@time", s.StartTime.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@price", s.Price);
            cmd.ExecuteNonQuery();
        }
    }
}
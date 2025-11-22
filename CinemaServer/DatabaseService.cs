using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using CinemaModels;
using System;

namespace CinemaServer {
    public class DatabaseService {
        private readonly string _connStr = "Data Source=cinema_v2.db";
        public DatabaseService() { Initialize(); }
        private void Initialize() {
            using var conn = new SqliteConnection(_connStr);
            conn.Open();
            var sql = @"
                CREATE TABLE IF NOT EXISTS Movies (Id INTEGER PRIMARY KEY AUTOINCREMENT, Title TEXT, Description TEXT, Duration INTEGER, PosterUrl TEXT);
                CREATE TABLE IF NOT EXISTS Sessions (Id INTEGER PRIMARY KEY AUTOINCREMENT, MovieId INTEGER, HallName TEXT, StartTime TEXT, Price DECIMAL);
                CREATE TABLE IF NOT EXISTS Tickets (Id INTEGER PRIMARY KEY AUTOINCREMENT, SessionId INTEGER, Row INTEGER, SeatNumber INTEGER, CustomerName TEXT, CustomerEmail TEXT, IsPaid INTEGER);";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }
        public List<Movie> GetAllMovies() {
            var list = new List<Movie>();
            using var conn = new SqliteConnection(_connStr);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT * FROM Movies", conn);
            using var r = cmd.ExecuteReader();
            while(r.Read()) list.Add(new Movie { Id = Convert.ToInt64(r["Id"]), Title = r["Title"].ToString(), Description = r["Description"].ToString(), DurationMinutes = Convert.ToInt32(r["Duration"]) });
            return list;
        }
        public List<Session> GetSessions(long mid) {
            var list = new List<Session>();
            using var conn = new SqliteConnection(_connStr);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT * FROM Sessions WHERE MovieId=@m", conn);
            cmd.Parameters.AddWithValue("@m", mid);
            using var r = cmd.ExecuteReader();
            while(r.Read()) list.Add(new Session { Id = Convert.ToInt64(r["Id"]), MovieId = mid, HallName = r["HallName"].ToString(), StartTime = DateTime.Parse(r["StartTime"].ToString()), Price = Convert.ToDecimal(r["Price"]) });
            return list;
        }
        public List<Ticket> GetTickets(long sid) {
            var list = new List<Ticket>();
            using var conn = new SqliteConnection(_connStr);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT * FROM Tickets WHERE SessionId=@s", conn);
            cmd.Parameters.AddWithValue("@s", sid);
            using var r = cmd.ExecuteReader();
            while(r.Read()) list.Add(new Ticket { Row=Convert.ToInt32(r["Row"]), SeatNumber=Convert.ToInt32(r["SeatNumber"]) });
            return list;
        }
        public bool Book(Ticket t) {
            using var conn = new SqliteConnection(_connStr);
            conn.Open();
            var chk = new SqliteCommand("SELECT COUNT(*) FROM Tickets WHERE SessionId=@s AND Row=@r AND SeatNumber=@n", conn);
            chk.Parameters.AddWithValue("@s", t.SessionId); chk.Parameters.AddWithValue("@r", t.Row); chk.Parameters.AddWithValue("@n", t.SeatNumber);
            if((long)chk.ExecuteScalar() > 0) return false;
            var cmd = new SqliteCommand("INSERT INTO Tickets (SessionId, Row, SeatNumber, CustomerName, CustomerEmail, IsPaid) VALUES (@s, @r, @n, @nm, @em, 1)", conn);
            cmd.Parameters.AddWithValue("@s", t.SessionId); cmd.Parameters.AddWithValue("@r", t.Row); cmd.Parameters.AddWithValue("@n", t.SeatNumber);
            cmd.Parameters.AddWithValue("@nm", t.CustomerName); cmd.Parameters.AddWithValue("@em", t.CustomerEmail);
            cmd.ExecuteNonQuery();
            return true;
        }
        public long AddMovie(Movie m) {
            using var conn = new SqliteConnection(_connStr);
            conn.Open();
            var cmd = new SqliteCommand("INSERT INTO Movies (Title, Description, Duration, PosterUrl) VALUES (@t, @d, @u, ''); SELECT last_insert_rowid();", conn);
            cmd.Parameters.AddWithValue("@t", m.Title); cmd.Parameters.AddWithValue("@d", m.Description); cmd.Parameters.AddWithValue("@u", m.DurationMinutes);
            return (long)cmd.ExecuteScalar();
        }
        public void AddSession(Session s) {
            using var conn = new SqliteConnection(_connStr);
            conn.Open();
            var cmd = new SqliteCommand("INSERT INTO Sessions (MovieId, HallName, StartTime, Price) VALUES (@m, @h, @t, @p)", conn);
            cmd.Parameters.AddWithValue("@m", s.MovieId); cmd.Parameters.AddWithValue("@h", s.HallName); cmd.Parameters.AddWithValue("@t", s.StartTime.ToString("yyyy-MM-dd HH:mm:ss")); cmd.Parameters.AddWithValue("@p", s.Price);
            cmd.ExecuteNonQuery();
        }
    }
}

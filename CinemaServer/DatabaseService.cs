using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using CinemaModels;
using System;

namespace CinemaServer {
    public class DatabaseService {
        private readonly string _connStr = "Data Source=cinema_final_v11.db";
        public DatabaseService() { Initialize(); }
        private void Initialize() {
            using var conn = new SqliteConnection(_connStr);
            conn.Open();
            var sql = @"
                CREATE TABLE IF NOT EXISTS Movies (Id INTEGER PRIMARY KEY AUTOINCREMENT, Title TEXT, Description TEXT, Duration INTEGER, PosterUrl TEXT);
                CREATE TABLE IF NOT EXISTS Sessions (Id INTEGER PRIMARY KEY AUTOINCREMENT, MovieId INTEGER, HallName TEXT, StartTime TEXT, Price DECIMAL);
                CREATE TABLE IF NOT EXISTS Tickets (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT, 
                    SessionId INTEGER, Row INTEGER, SeatNumber INTEGER, 
                    CustomerName TEXT, CustomerPhone TEXT, CustomerEmail TEXT, CardNumber TEXT, 
                    IsPaid INTEGER
                );
                CREATE TABLE IF NOT EXISTS Users (Id INTEGER PRIMARY KEY AUTOINCREMENT, Phone TEXT UNIQUE, Password TEXT, Name TEXT);";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }
        
        // [ВАЖЛИВО] isAdmin=false -> Тільки фільми з сеансами
        public List<Movie> GetAllMovies(bool isAdmin) {
            var list = new List<Movie>();
            using var conn = new SqliteConnection(_connStr); conn.Open();
            
            string sql;
            if (isAdmin) 
                sql = "SELECT * FROM Movies"; // Адмін бачить все (щоб додати сеанси)
            else 
                sql = "SELECT DISTINCT m.* FROM Movies m JOIN Sessions s ON m.Id = s.MovieId"; // Клієнт - тільки з сеансами
            
            using var cmd = new SqliteCommand(sql, conn);
            using var r = cmd.ExecuteReader();
            while(r.Read()) list.Add(new Movie { 
                Id=Convert.ToInt64(r["Id"]), 
                Title=r["Title"].ToString(), 
                Description=r["Description"].ToString(), 
                DurationMinutes=Convert.ToInt32(r["Duration"]), 
                PosterUrl=r["PosterUrl"].ToString() 
            });
            return list;
        }

        public List<Session> GetAllSessions() {
            var list = new List<Session>();
            using var conn = new SqliteConnection(_connStr); conn.Open();
            var sql = "SELECT s.*, m.Title as MovieTitle FROM Sessions s JOIN Movies m ON s.MovieId = m.Id"; 
            using var cmd = new SqliteCommand(sql, conn);
            using var r = cmd.ExecuteReader();
            while(r.Read()) list.Add(new Session { 
                Id=Convert.ToInt64(r["Id"]), MovieId=Convert.ToInt64(r["MovieId"]), 
                HallName=r["HallName"].ToString(), StartTime=DateTime.Parse(r["StartTime"].ToString()), Price=Convert.ToDecimal(r["Price"]),
                MovieTitle=r["MovieTitle"].ToString()
            });
            return list;
        }

        public List<Session> GetSessions(long mid) {
            var list = new List<Session>();
            using var conn = new SqliteConnection(_connStr); conn.Open();
            using var cmd = new SqliteCommand("SELECT * FROM Sessions WHERE MovieId=@m", conn);
            cmd.Parameters.AddWithValue("@m", mid);
            using var r = cmd.ExecuteReader();
            while(r.Read()) list.Add(new Session { Id=Convert.ToInt64(r["Id"]), MovieId=mid, HallName=r["HallName"].ToString(), StartTime=DateTime.Parse(r["StartTime"].ToString()), Price=Convert.ToDecimal(r["Price"]) });
            return list;
        }
        
        public List<Ticket> GetTickets(long sid) {
            var list = new List<Ticket>();
            using var conn = new SqliteConnection(_connStr); conn.Open();
            using var cmd = new SqliteCommand("SELECT Row, SeatNumber FROM Tickets WHERE SessionId=@s", conn);
            cmd.Parameters.AddWithValue("@s", sid);
            using var r = cmd.ExecuteReader();
            while(r.Read()) list.Add(new Ticket { Row=Convert.ToInt32(r["Row"]), SeatNumber=Convert.ToInt32(r["SeatNumber"]) });
            return list;
        }
        
        public bool Book(Ticket t) {
            using var conn = new SqliteConnection(_connStr); conn.Open();
            var chk = new SqliteCommand("SELECT COUNT(*) FROM Tickets WHERE SessionId=@s AND Row=@r AND SeatNumber=@n", conn);
            chk.Parameters.AddWithValue("@s", t.SessionId); chk.Parameters.AddWithValue("@r", t.Row); chk.Parameters.AddWithValue("@n", t.SeatNumber);
            if((long)chk.ExecuteScalar() > 0) return false;
            
            var cmd = new SqliteCommand("INSERT INTO Tickets (SessionId, Row, SeatNumber, CustomerName, CustomerPhone, CustomerEmail, CardNumber, IsPaid) VALUES (@s, @r, @n, @nm, @ph, @em, @cd, 1)", conn);
            cmd.Parameters.AddWithValue("@s", t.SessionId); 
            cmd.Parameters.AddWithValue("@r", t.Row); 
            cmd.Parameters.AddWithValue("@n", t.SeatNumber);
            cmd.Parameters.AddWithValue("@nm", t.CustomerName); 
            cmd.Parameters.AddWithValue("@ph", t.CustomerPhone);
            cmd.Parameters.AddWithValue("@em", t.CustomerEmail);
            cmd.Parameters.AddWithValue("@cd", t.CardNumber);
            cmd.ExecuteNonQuery();
            return true;
        }
        
        public bool Register(User u) {
            try {
                using var conn = new SqliteConnection(_connStr); conn.Open();
                var chk = new SqliteCommand("SELECT COUNT(*) FROM Users WHERE Phone=@p", conn);
                chk.Parameters.AddWithValue("@p", u.Phone);
                if((long)chk.ExecuteScalar() > 0) return false;

                var cmd = new SqliteCommand("INSERT INTO Users (Phone, Password, Name) VALUES (@p, @pw, @n)", conn);
                cmd.Parameters.AddWithValue("@p", u.Phone); cmd.Parameters.AddWithValue("@pw", u.Password); cmd.Parameters.AddWithValue("@n", u.Name);
                cmd.ExecuteNonQuery();
                return true;
            } catch { return false; }
        }
        
        public User Login(string phone, string pass) {
            if (phone == "admin" && pass == "admin") return new User { Id=0, Phone="admin", Name="Administrator", IsAdmin=true };
            using var conn = new SqliteConnection(_connStr); conn.Open();
            var cmd = new SqliteCommand("SELECT * FROM Users WHERE Phone=@p AND Password=@pw", conn);
            cmd.Parameters.AddWithValue("@p", phone); cmd.Parameters.AddWithValue("@pw", pass);
            using var r = cmd.ExecuteReader();
            if(r.Read()) return new User { Id=Convert.ToInt64(r["Id"]), Phone=r["Phone"].ToString(), Name=r["Name"].ToString(), IsAdmin=false };
            return null;
        }
        
        public List<Ticket> GetUserHistory(string phone) {
            var list = new List<Ticket>();
            using var conn = new SqliteConnection(_connStr); conn.Open();
            
            string sql;
            if (phone == "ALL") {
                sql = @"SELECT t.*, m.Title, s.StartTime FROM Tickets t JOIN Sessions s ON t.SessionId = s.Id JOIN Movies m ON s.MovieId = m.Id ORDER BY s.StartTime DESC";
            } else {
                sql = @"SELECT t.*, m.Title, s.StartTime FROM Tickets t JOIN Sessions s ON t.SessionId = s.Id JOIN Movies m ON s.MovieId = m.Id WHERE t.CustomerPhone = @p ORDER BY s.StartTime DESC";
            }

            using var cmd = new SqliteCommand(sql, conn);
            if (phone != "ALL") cmd.Parameters.AddWithValue("@p", phone);
            
            using var r = cmd.ExecuteReader();
            while(r.Read()) list.Add(new Ticket { 
                Row=Convert.ToInt32(r["Row"]), SeatNumber=Convert.ToInt32(r["SeatNumber"]),
                MovieTitle=r["Title"].ToString(), 
                SessionDate=DateTime.Parse(r["StartTime"].ToString()).ToString("dd.MM.yyyy HH:mm"),
                CustomerName=r["CustomerName"].ToString(),
                CustomerPhone=r["CustomerPhone"].ToString()
            });
            return list;
        }
        
        public long AddMovie(Movie m) {
            using var conn = new SqliteConnection(_connStr); conn.Open();
            var cmd = new SqliteCommand("INSERT INTO Movies (Title, Description, Duration, PosterUrl) VALUES (@t, @d, @u, @p); SELECT last_insert_rowid();", conn);
            cmd.Parameters.AddWithValue("@t", m.Title); cmd.Parameters.AddWithValue("@d", m.Description); cmd.Parameters.AddWithValue("@u", m.DurationMinutes); cmd.Parameters.AddWithValue("@p", m.PosterUrl);
            return (long)cmd.ExecuteScalar();
        }
        
        public bool AddSession(Session s) {
            using var conn = new SqliteConnection(_connStr); conn.Open();
            var chk = new SqliteCommand("SELECT COUNT(*) FROM Sessions WHERE HallName=@h AND StartTime=@t", conn);
            chk.Parameters.AddWithValue("@h", s.HallName);
            chk.Parameters.AddWithValue("@t", s.StartTime.ToString("yyyy-MM-dd HH:mm:ss"));
            if((long)chk.ExecuteScalar() > 0) return false;

            var cmd = new SqliteCommand("INSERT INTO Sessions (MovieId, HallName, StartTime, Price) VALUES (@m, @h, @t, @p)", conn);
            cmd.Parameters.AddWithValue("@m", s.MovieId); cmd.Parameters.AddWithValue("@h", s.HallName); cmd.Parameters.AddWithValue("@t", s.StartTime.ToString("yyyy-MM-dd HH:mm:ss")); cmd.Parameters.AddWithValue("@p", s.Price);
            cmd.ExecuteNonQuery();
            return true;
        }
        
        public void DeleteMovie(long mid) {
            using var conn = new SqliteConnection(_connStr); conn.Open();
            var cmd1 = new SqliteCommand("DELETE FROM Sessions WHERE MovieId=@m", conn);
            cmd1.Parameters.AddWithValue("@m", mid);
            cmd1.ExecuteNonQuery();
            var cmd2 = new SqliteCommand("DELETE FROM Movies WHERE Id=@m", conn);
            cmd2.Parameters.AddWithValue("@m", mid);
            cmd2.ExecuteNonQuery();
        }
        
        public void DeleteSession(long sid) {
            using var conn = new SqliteConnection(_connStr); conn.Open();
            var cmd = new SqliteCommand("DELETE FROM Sessions WHERE Id=@s", conn);
            cmd.Parameters.AddWithValue("@s", sid);
            cmd.ExecuteNonQuery();
        }
    }
}

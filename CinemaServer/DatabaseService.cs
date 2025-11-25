using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using CinemaModels;
using System;

namespace CinemaServer {
    public class DatabaseService {
        private readonly string _connStr = "Data Source=cinema_v12.db";
        public DatabaseService() { Initialize(); }

        // Створення таблиць, якщо їх ще немає
        private void Initialize() {
            using var conn = new SqliteConnection(_connStr);
            conn.Open();

            var sql = @"
                CREATE TABLE IF NOT EXISTS Movies (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT,
                    Genre TEXT,
                    Duration INTEGER,
                    PosterUrl TEXT
                );

                CREATE TABLE IF NOT EXISTS Sessions (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    MovieId INTEGER,
                    HallName TEXT,
                    StartTime TEXT,
                    Price DECIMAL
                );

                CREATE TABLE IF NOT EXISTS Tickets (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    SessionId INTEGER,
                    Row INTEGER,
                    SeatNumber INTEGER,
                    CustomerName TEXT,
                    CustomerPhone TEXT,
                    CustomerEmail TEXT,
                    CardNumber TEXT,
                    IsPaid INTEGER
                );

                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Phone TEXT UNIQUE,
                    Password TEXT,
                    Name TEXT
                );
            ";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }

        // isAdmin = false → тільки фільми, які мають сеанси
        public List<Movie> GetAllMovies(bool isAdmin) {
            var list = new List<Movie>();
            using var conn = new SqliteConnection(_connStr);
            conn.Open();

            string sql;

            if (isAdmin) {
                // Адмін бачить всі фільми
                sql = "SELECT Id, Title, Genre, Duration, PosterUrl FROM Movies;";
            }
            else {
                // Клієнт бачить тільки фільми, що мають сеанси
                sql = @"
                    SELECT DISTINCT Movies.Id, Movies.Title, Movies.Genre, Movies.Duration, Movies.PosterUrl
                    FROM Movies
                    JOIN Sessions ON Movies.Id = Sessions.MovieId;
                ";
            }
            using var cmd = new SqliteCommand(sql, conn);
            using var r = cmd.ExecuteReader();

            while (r.Read()) {
                list.Add(new Movie {
                    Id = Convert.ToInt64(r["Id"]),
                    Title = r["Title"].ToString(),
                    Genre = r["Genre"].ToString(),
                    DurationMinutes = Convert.ToInt32(r["Duration"]),
                    PosterUrl = r["PosterUrl"].ToString()
                });
            }
            return list;
        }

        // Всі сеанси з назвою фільму
        public List<Session> GetAllSessions() {
            var list = new List<Session>();
            using var conn = new SqliteConnection(_connStr);
            conn.Open();

            var sql = @"
                SELECT
                    Sessions.Id,
                    Sessions.MovieId,
                    Sessions.HallName,
                    Sessions.StartTime,
                    Sessions.Price,
                    Movies.Title AS MovieTitle
                FROM Sessions
                JOIN Movies ON Sessions.MovieId = Movies.Id;
            ";

            using var cmd = new SqliteCommand(sql, conn);
            using var r = cmd.ExecuteReader();

            while (r.Read()) {
                list.Add(new Session {
                    Id = Convert.ToInt64(r["Id"]),
                    MovieId = Convert.ToInt64(r["MovieId"]),
                    HallName = r["HallName"].ToString(),
                    StartTime = DateTime.Parse(r["StartTime"].ToString()),
                    Price = Convert.ToDecimal(r["Price"]),
                    MovieTitle = r["MovieTitle"].ToString()
                });
            }

            return list;
        }

        // Сеанси конкретного фільму
        public List<Session> GetSessions(long movieId) {
            var list = new List<Session>();
            using var conn = new SqliteConnection(_connStr);
            conn.Open();

            var sql = "SELECT Id, MovieId, HallName, StartTime, Price FROM Sessions WHERE MovieId = @movieId;";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@movieId", movieId);

            using var r = cmd.ExecuteReader();

            while (r.Read()) {
                list.Add(new Session {
                    Id = Convert.ToInt64(r["Id"]),
                    MovieId = movieId,
                    HallName = r["HallName"].ToString(),
                    StartTime = DateTime.Parse(r["StartTime"].ToString()),
                    Price = Convert.ToDecimal(r["Price"])
                });
            }

            return list;
        }

        // Зайняті місця на конкретний сеанс
        public List<Ticket> GetTickets(long sessionId) {
            var list = new List<Ticket>();
            using var conn = new SqliteConnection(_connStr);
            conn.Open();

            var sql = "SELECT Row, SeatNumber FROM Tickets WHERE SessionId = @sessionId;";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@sessionId", sessionId);

            using var r = cmd.ExecuteReader();

            while (r.Read()) {
                list.Add(new Ticket {
                    Row = Convert.ToInt32(r["Row"]),
                    SeatNumber = Convert.ToInt32(r["SeatNumber"])
                });
            }

            return list;
        }

        // Бронювання місця
        public bool Book(Ticket t) {
            using var conn = new SqliteConnection(_connStr);
            conn.Open();

            // Перевірка чи місце вже зайняте
            var check = @"
                SELECT COUNT(*) 
                FROM Tickets 
                WHERE SessionId = @sessionId AND Row = @row AND SeatNumber = @seat;
            ";

            using var chk = new SqliteCommand(check, conn);
            chk.Parameters.AddWithValue("@sessionId", t.SessionId);
            chk.Parameters.AddWithValue("@row", t.Row);
            chk.Parameters.AddWithValue("@seat", t.SeatNumber);

            if ((long)chk.ExecuteScalar() > 0)
                return false;

            // Додавання квитка
            var sql = @"
                INSERT INTO Tickets (
                    SessionId, Row, SeatNumber,
                    CustomerName, CustomerPhone, CustomerEmail, CardNumber, IsPaid
                ) VALUES (
                    @sessionId, @row, @seat,
                    @name, @phone, @email, @card, 1
                );
            ";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@sessionId", t.SessionId);
            cmd.Parameters.AddWithValue("@row", t.Row);
            cmd.Parameters.AddWithValue("@seat", t.SeatNumber);
            cmd.Parameters.AddWithValue("@name", t.CustomerName);
            cmd.Parameters.AddWithValue("@phone", t.CustomerPhone);
            cmd.Parameters.AddWithValue("@email", t.CustomerEmail);
            cmd.Parameters.AddWithValue("@card", t.CardNumber);

            cmd.ExecuteNonQuery();
            return true;
        }

        // Реєстрація
        public bool Register(User u) {
            try {
                using var conn = new SqliteConnection(_connStr);
                conn.Open();

                var check = "SELECT COUNT(*) FROM Users WHERE Phone = @phone;";

                using var chk = new SqliteCommand(check, conn);
                chk.Parameters.AddWithValue("@phone", u.Phone);

                if ((long)chk.ExecuteScalar() > 0)
                    return false;

                var sql = "INSERT INTO Users (Phone, Password, Name) VALUES (@phone, @pass, @name);";

                using var cmd = new SqliteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@phone", u.Phone);
                cmd.Parameters.AddWithValue("@pass", u.Password);
                cmd.Parameters.AddWithValue("@name", u.Name);

                cmd.ExecuteNonQuery();
                return true;
            }
            catch {
                return false;
            }
        }

        // Логін
        public User Login(string phone, string pass) {
            if (phone == "admin" && pass == "admin")
                return new User { Id = 0, Phone = "admin", Name = "Administrator", IsAdmin = true };

            using var conn = new SqliteConnection(_connStr);
            conn.Open();

            var sql = "SELECT * FROM Users WHERE Phone = @phone AND Password = @pass;";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@phone", phone);
            cmd.Parameters.AddWithValue("@pass", pass);

            using var r = cmd.ExecuteReader();

            if (r.Read()) {
                return new User {
                    Id = Convert.ToInt64(r["Id"]),
                    Phone = r["Phone"].ToString(),
                    Name = r["Name"].ToString(),
                    IsAdmin = false
                };
            }

            return null;
        }

        // Історія квитків
        public List<Ticket> GetUserHistory(string phone) {
            var list = new List<Ticket>();
            using var conn = new SqliteConnection(_connStr);
            conn.Open();

            string sql;

            if (phone == "ALL") {
                // Історія всіх користувачів
                sql = @"
                    SELECT Tickets.*, Movies.Title, Sessions.StartTime
                    FROM Tickets
                    JOIN Sessions ON Tickets.SessionId = Sessions.Id
                    JOIN Movies ON Sessions.MovieId = Movies.Id
                    ORDER BY Sessions.StartTime DESC;
                ";
            }
            else {
                // Історія одного користувача
                sql = @"
                    SELECT Tickets.*, Movies.Title, Sessions.StartTime
                    FROM Tickets
                    JOIN Sessions ON Tickets.SessionId = Sessions.Id
                    JOIN Movies ON Sessions.MovieId = Movies.Id
                    WHERE Tickets.CustomerPhone = @phone
                    ORDER BY Sessions.StartTime DESC;
                ";
            }

            using var cmd = new SqliteCommand(sql, conn);
            if (phone != "ALL")
                cmd.Parameters.AddWithValue("@phone", phone);

            using var r = cmd.ExecuteReader();

            while (r.Read()) {
                list.Add(new Ticket {
                    Row = Convert.ToInt32(r["Row"]),
                    SeatNumber = Convert.ToInt32(r["SeatNumber"]),
                    MovieTitle = r["Title"].ToString(),
                    SessionDate = DateTime.Parse(r["StartTime"].ToString()).ToString("dd.MM.yyyy HH:mm"),
                    CustomerName = r["CustomerName"].ToString(),
                    CustomerPhone = r["CustomerPhone"].ToString()
                });
            }

            return list;
        }

        // Додавання фільму
        public long AddMovie(Movie m) {
            using var conn = new SqliteConnection(_connStr);
            conn.Open();

            var sql = @"
                INSERT INTO Movies (Title, Genre, Duration, PosterUrl)
                VALUES (@title, @genre, @duration, @poster);

                SELECT last_insert_rowid();
            ";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@title", m.Title);
            cmd.Parameters.AddWithValue("@genre", m.Genre);
            cmd.Parameters.AddWithValue("@duration", m.DurationMinutes);
            cmd.Parameters.AddWithValue("@poster", m.PosterUrl);

            return (long)cmd.ExecuteScalar();
        }

        // Додавання сеансу
        public bool AddSession(Session s) {
            using var conn = new SqliteConnection(_connStr);
            conn.Open();

            // Перевірка конфлікту часу в залі
            var check = @"
                SELECT COUNT(*) 
                FROM Sessions
                WHERE HallName = @hall AND StartTime = @time;
            ";

            using var chk = new SqliteCommand(check, conn);
            chk.Parameters.AddWithValue("@hall", s.HallName);
            chk.Parameters.AddWithValue("@time", s.StartTime.ToString("yyyy-MM-dd HH:mm:ss"));

            if ((long)chk.ExecuteScalar() > 0)
                return false;

            var sql = @"
                INSERT INTO Sessions (MovieId, HallName, StartTime, Price)
                VALUES (@movie, @hall, @time, @price);
            ";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@movie", s.MovieId);
            cmd.Parameters.AddWithValue("@hall", s.HallName);
            cmd.Parameters.AddWithValue("@time", s.StartTime.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@price", s.Price);

            cmd.ExecuteNonQuery();
            return true;
        }

        // Видалити фільм
        public void DeleteMovie(long movieId) {
            using var conn = new SqliteConnection(_connStr);
            conn.Open();

            // Видаляємо сеанси цього фільму
            var sqlSessions = "DELETE FROM Sessions WHERE MovieId = @id;";
            using var cmd1 = new SqliteCommand(sqlSessions, conn);
            cmd1.Parameters.AddWithValue("@id", movieId);
            cmd1.ExecuteNonQuery();

            // Видаляємо сам фільм
            var sqlMovie = "DELETE FROM Movies WHERE Id = @id;";
            using var cmd2 = new SqliteCommand(sqlMovie, conn);
            cmd2.Parameters.AddWithValue("@id", movieId);
            cmd2.ExecuteNonQuery();
        }

        // Видалити сеанс
        public void DeleteSession(long sessionId) {
            using var conn = new SqliteConnection(_connStr);
            conn.Open();

            var sql = "DELETE FROM Sessions WHERE Id = @id;";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", sessionId);

            cmd.ExecuteNonQuery();
        }
    }
}

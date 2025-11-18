using Microsoft.Data.Sqlite; // <--- Нова бібліотека
using System.Collections.Generic;
using CinemaModels;
using System;

namespace CinemaServer
{
    public class DatabaseService
    {
        // Простий рядок підключення для Mac
        private readonly string _connectionString = "Data Source=cinema.db";

        public DatabaseService()
        {
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string sql = @"
                CREATE TABLE IF NOT EXISTS Movies (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Description TEXT,
                    PosterUrl TEXT
                );
                CREATE TABLE IF NOT EXISTS Sessions (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    MovieId INTEGER,
                    ShowTime TEXT,
                    HallName TEXT,
                    Price INTEGER,
                    FOREIGN KEY(MovieId) REFERENCES Movies(Id)
                );
                CREATE TABLE IF NOT EXISTS Bookings (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    SessionId INTEGER,
                    Row INTEGER,
                    Number INTEGER,
                    FOREIGN KEY(SessionId) REFERENCES Sessions(Id)
                );
                
                INSERT OR IGNORE INTO Movies (Id, Title, Description, PosterUrl) VALUES
                (1, 'Дюна: Частина друга', 'Подорож Пола Атріда...', 'https://upload.wikimedia.org/wikipedia/en/5/52/Dune_Part_Two_poster.jpg'),
                (2, 'Панда Кунг-Фу 4', 'Нові пригоди По...', 'https://upload.wikimedia.org/wikipedia/en/7/7f/Kung_Fu_Panda_4_poster.jpg');

                INSERT OR IGNORE INTO Sessions (Id, MovieId, ShowTime, HallName, Price) VALUES
                (1, 1, '18:00', 'Зал 1 (IMAX)', 250),
                (2, 1, '21:00', 'Зал 2', 220),
                (3, 2, '16:00', 'Зал 3 (3D)', 190);
                ";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            Console.WriteLine("Database initialized successfully.");
        }

        public List<Movie> GetMovies()
        {
            var movies = new List<Movie>();
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Movies";
                using (var cmd = new SqliteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        movies.Add(new Movie
                        {
                            Id = Convert.ToInt64(reader["Id"]),
                            Title = reader["Title"].ToString(),
                            Description = reader["Description"].ToString(),
                            PosterUrl = reader["PosterUrl"].ToString()
                        });
                    }
                }
            }
            return movies;
        }

        public List<Session> GetSessions(long movieId)
        {
            var sessions = new List<Session>();
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT s.*, m.Title as MovieTitle FROM Sessions s JOIN Movies m ON s.MovieId = m.Id WHERE s.MovieId = @movieId";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@movieId", movieId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            sessions.Add(new Session
                            {
                                Id = Convert.ToInt64(reader["Id"]),
                                MovieId = Convert.ToInt64(reader["MovieId"]),
                                ShowTime = reader["ShowTime"].ToString(),
                                HallName = reader["HallName"].ToString(),
                                Price = Convert.ToInt32(reader["Price"]),
                                MovieTitle = reader["MovieTitle"].ToString()
                            });
                        }
                    }
                }
            }
            return sessions;
        }

        public List<Seat> GetBookedSeats(long sessionId)
        {
            var seats = new List<Seat>();
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT Row, Number FROM Bookings WHERE SessionId = @sessionId";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@sessionId", sessionId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            seats.Add(new Seat
                            {
                                Row = Convert.ToInt32(reader["Row"]),
                                Number = Convert.ToInt32(reader["Number"]),
                                IsBooked = true
                            });
                        }
                    }
                }
            }
            return seats;
        }

        public bool BookSeat(long sessionId, int row, int number)
        {
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string checkSql = "SELECT COUNT(1) FROM Bookings WHERE SessionId = @sessionId AND Row = @row AND Number = @number";
                using(var checkCmd = new SqliteCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@sessionId", sessionId);
                    checkCmd.Parameters.AddWithValue("@row", row);
                    checkCmd.Parameters.AddWithValue("@number", number);
                    long count = (long)checkCmd.ExecuteScalar();
                    if(count > 0) return false;
                }

                string insertSql = "INSERT INTO Bookings (SessionId, Row, Number) VALUES (@sessionId, @row, @number)";
                using (var insertCmd = new SqliteCommand(insertSql, conn))
                {
                    insertCmd.Parameters.AddWithValue("@sessionId", sessionId);
                    insertCmd.Parameters.AddWithValue("@row", row);
                    insertCmd.Parameters.AddWithValue("@number", number);
                    insertCmd.ExecuteNonQuery();
                    return true;
                }
            }
        }
    }
}
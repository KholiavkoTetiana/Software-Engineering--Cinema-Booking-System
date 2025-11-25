using Xunit;
using CinemaServer;
using CinemaModels;
using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace CinemaTests
{
    public class DatabaseServiceTests : IDisposable
    {
        private readonly string _testDbName;
        private readonly DatabaseService _dbService;

        public DatabaseServiceTests()
        {
            _testDbName = $"test_cinema_{Guid.NewGuid()}.db";
            
            
            _dbService = new DatabaseService($"Data Source={_testDbName}"); 
        }

        [Fact]
        public void AddMovie_ShouldAddMovieAndReturnId()
        {
            var movie = new Movie 
            { 
                Title = "Test Movie", 
                Description = "Test Desc", 
                DurationMinutes = 120,
                PosterUrl = "http://test.com/img.jpg"
            };

            long id = _dbService.AddMovie(movie);

            Assert.True(id > 0); // ID має бути позитивним числом
            var movies = _dbService.GetAllMovies(true);
            Assert.Contains(movies, m => m.Id == id && m.Title == "Test Movie");
        }

        [Fact]
        public void AddSession_ShouldAddSession_WhenHallIsFree()
        {
            long movieId = _dbService.AddMovie(new Movie { Title = "M1" });
            var session = new Session 
            { 
                MovieId = movieId, 
                HallName = "RED", 
                StartTime = DateTime.Now.AddHours(1), 
                Price = 100 
            };

            bool result = _dbService.AddSession(session);

            Assert.True(result);
            var sessions = _dbService.GetSessions(movieId);
            Assert.NotEmpty(sessions);
        }

        [Fact]
        public void AddSession_ShouldFail_WhenHallIsBusy()
        {
            long movieId = _dbService.AddMovie(new Movie { Title = "M1" });
            var time = DateTime.Now.AddHours(2);
            
            var session1 = new Session { MovieId = movieId, HallName = "BLUE", StartTime = time, Price = 100 };
            _dbService.AddSession(session1); // Перший сеанс додали успішно

            var session2 = new Session { MovieId = movieId, HallName = "BLUE", StartTime = time, Price = 150 };
            bool result = _dbService.AddSession(session2); // Спробуємо додати ще один в той самий зал і час

            Assert.False(result, "Система не повинна дозволяти додавати два сеанси в один зал на один час");
        }

        [Fact]
        public void Register_ShouldCreateUser()
        {
            var user = new User { Phone = "1234567890", Password = "password", Name = "TestUser" };

            bool result = _dbService.Register(user);

            Assert.True(result);
            var loggedInUser = _dbService.Login("1234567890", "password");
            Assert.NotNull(loggedInUser);
            Assert.Equal("TestUser", loggedInUser.Name);
        }

        [Fact]
        public void Register_ShouldFail_IfPhoneExists()
        {
            var user1 = new User { Phone = "999", Password = "p1", Name = "U1" };
            _dbService.Register(user1);

            var user2 = new User { Phone = "999", Password = "p2", Name = "U2" };
            bool result = _dbService.Register(user2);

            Assert.False(result, "Не можна зареєструвати двох користувачів з однаковим номером");
        }

        [Fact]
        public void BookTicket_ShouldBook_WhenSeatIsFree()
        {
            
            long movieId = _dbService.AddMovie(new Movie { Title = "M1" });
            var session = new Session { MovieId = movieId, HallName = "RED", StartTime = DateTime.Now, Price = 100 };
            _dbService.AddSession(session);
            var sessions = _dbService.GetSessions(movieId);
            long sessionId = sessions[0].Id;

            var ticket = new Ticket 
            { 
                SessionId = sessionId, 
                Row = 5, 
                SeatNumber = 10, 
                CustomerName = "Client", 
                CustomerPhone = "000" 
            };

            bool result = _dbService.Book(ticket);

            Assert.True(result);
            var tickets = _dbService.GetTickets(sessionId);
            Assert.Contains(tickets, t => t.Row == 5 && t.SeatNumber == 10);
        }

        [Fact]
        public void BookTicket_ShouldFail_WhenSeatIsTaken()
        {
            long movieId = _dbService.AddMovie(new Movie { Title = "M1" });
            _dbService.AddSession(new Session { MovieId = movieId, HallName = "RED", StartTime = DateTime.Now, Price = 100 });
            long sessionId = _dbService.GetSessions(movieId)[0].Id;

            var ticket1 = new Ticket { SessionId = sessionId, Row = 1, SeatNumber = 1, CustomerName = "C1", CustomerPhone = "111" };
            _dbService.Book(ticket1);

            var ticket2 = new Ticket { SessionId = sessionId, Row = 1, SeatNumber = 1, CustomerName = "C2", CustomerPhone = "222" };
            bool result = _dbService.Book(ticket2);

            Assert.False(result, "Не можна забронювати вже зайняте місце");
        }

        public void Dispose()
        {
            if (File.Exists(_testDbName))
            {
         
                try { File.Delete(_testDbName); } catch { /* Ігноруємо помилки доступу при очистці */ }
            }
        }
    }
}
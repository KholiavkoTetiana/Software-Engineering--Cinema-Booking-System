using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using CinemaModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace CinemaClient.Views
{
    public partial class BookingWindow : Window
    {
        private readonly Session _session;
        private readonly TcpService _tcpService;

        // Конструктор для Avalonia Designer
        public BookingWindow() 
        {
            InitializeComponent();
            _session = new Session();
            _tcpService = new TcpService();
        }

        public BookingWindow(Session session, TcpService tcpService)
        {
            InitializeComponent();
            _session = session;
            _tcpService = tcpService;
            
            // ВАЖЛИВО: Прив'язуємо DataContext напряму до сесії
            this.DataContext = _session; 
            
            LoadSeats();
        }

        private async void LoadSeats()
        {
            var packet = new NetworkPacket
            {
                Command = "GET_SEATS",
                Payload = JsonConvert.SerializeObject(_session.Id)
            };
            var response = await _tcpService.SendRequestAsync(packet);
            List<Seat> bookedSeats = new List<Seat>();
            
            if (response.Command != "ERROR" && !string.IsNullOrEmpty(response.Payload))
            {
                bookedSeats = JsonConvert.DeserializeObject<List<Seat>>(response.Payload) ?? new List<Seat>();
            }

            for (int r = 1; r <= 8; r++)
            {
                for (int n = 1; n <= 10; n++)
                {
                    var seat = new Seat { Row = r, Number = n };
                    var isBooked = bookedSeats.Any(s => s.Row == r && s.Number == n);
                    
                    var button = new Button
                    {
                        Content = $"{r}-{n}",
                        Tag = seat,
                    };

                    if (isBooked)
                    {
                        button.Classes.Add("seatBooked");
                    }
                    else
                    {
                        button.Classes.Add("seatFree");
                        button.Click += OnSeatClick;
                    }
                    SeatGrid.Children.Add(button);
                }
            }
        }

        private async void OnSeatClick(object? sender, RoutedEventArgs e)
        {
            // Безпечна перевірка типів
            if (sender is not Button button || button.Tag is not Seat seat) return;
            
            StatusTextBlock.Text = $"Бронюю місце {seat.Row}-{seat.Number}...";

            try
            {
                var payload = new { SessionId = _session.Id, seat.Row, seat.Number };
                var packet = new NetworkPacket
                {
                    Command = "BOOK_SEAT",
                    Payload = JsonConvert.SerializeObject(payload)
                };
                
                var response = await _tcpService.SendRequestAsync(packet);
                // Обробка null у відповіді
                bool success = JsonConvert.DeserializeObject<bool>(response.Payload ?? "false");

                if (success)
                {
                    StatusTextBlock.Text = $"Місце {seat.Row}-{seat.Number} успішно заброньовано!";
                    button.Classes.Remove("seatFree");
                    button.Classes.Add("seatBooked");
                    button.IsEnabled = false;
                    button.Click -= OnSeatClick;
                }
                else
                {
                    StatusTextBlock.Text = "Це місце вже зайняте. Оновіть.";
                }
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"Помилка: {ex.Message}";
            }
        }
    }
}
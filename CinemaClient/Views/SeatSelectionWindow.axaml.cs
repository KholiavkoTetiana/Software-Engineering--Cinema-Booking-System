using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using CinemaModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace CinemaClient.Views
{
    public partial class SeatSelectionWindow : Window
    {
        private Session _session;
        private TcpService _tcp;
        private Ticket? _selectedTicket;

        public SeatSelectionWindow() { InitializeComponent(); }

        public SeatSelectionWindow(Session s, TcpService tcp)
        {
            InitializeComponent();
            _session = s;
            _tcp = tcp;
            LoadSeats();
        }

        private async void LoadSeats()
        {
            var req = new NetworkPacket { Command = "GET_TAKEN_SEATS", JsonData = _session.Id.ToString() };
            var resp = await _tcp.SendRequestAsync(req);
            var taken = JsonConvert.DeserializeObject<List<Ticket>>(resp.JsonData) ?? new List<Ticket>();

            for (int r = 1; r <= 5; r++)
            {
                for (int n = 1; n <= 8; n++)
                {
                    var btn = new Button
                    {
                        Content = $"{r}-{n}",
                        Margin = new(5),
                        Width = 50, Height = 50,
                        Tag = new Ticket { Row = r, SeatNumber = n } 
                    };

                    if (taken.Any(t => t.Row == r && t.SeatNumber == n))
                    {
                        btn.Background = Brushes.Red;
                        btn.IsEnabled = false;
                    }
                    else
                    {
                        btn.Background = Brushes.LightGreen;
                        btn.Click += Seat_Click;
                    }
                    SeatsGrid.Children.Add(btn);
                }
            }
        }

        private void Seat_Click(object? sender, RoutedEventArgs e)
        {
            var btn = (Button)sender!;
            var t = (Ticket)btn.Tag!;
            
            _selectedTicket = new Ticket 
            { 
                SessionId = _session.Id, 
                Row = t.Row, 
                SeatNumber = t.SeatNumber 
            };
            
            SelectedInfoText.Text = $"Ряд: {_selectedTicket.Row}, Місце: {_selectedTicket.SeatNumber}\nЦіна: {_session.Price} грн";
            BuyBtn.IsEnabled = true;
        }

        private void ToPayment_Click(object? sender, RoutedEventArgs e)
        {
            if (_selectedTicket != null)
            {
                new PaymentWindow(_selectedTicket, _tcp).Show();
                this.Close();
            }
        }
    }
}
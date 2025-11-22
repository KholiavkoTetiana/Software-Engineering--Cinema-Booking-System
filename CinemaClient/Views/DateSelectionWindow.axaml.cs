using Avalonia.Controls;
using Avalonia.Interactivity;
using CinemaModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace CinemaClient.Views
{
    public partial class DateSelectionWindow : Window
    {
        private Movie _movie;
        private TcpService _tcp;
        private List<Session> _allSessions = new();

        public DateSelectionWindow() { InitializeComponent(); }

        public DateSelectionWindow(Movie movie, TcpService tcp)
        {
            InitializeComponent();
            _movie = movie;
            _tcp = tcp;
            MovieTitle.Text = _movie.Title;
            LoadSessions();
        }

        private async void LoadSessions()
        {
            var packet = new NetworkPacket { Command = "GET_SESSIONS", JsonData = _movie.Id.ToString() };
            var resp = await _tcp.SendRequestAsync(packet);
            _allSessions = JsonConvert.DeserializeObject<List<Session>>(resp.JsonData) ?? new List<Session>();

            var dates = _allSessions.Select(s => s.DateOnly).Distinct().ToList();
            DateCombo.ItemsSource = dates;
            if (dates.Count > 0) DateCombo.SelectedIndex = 0;
        }

        private void Date_Changed(object? sender, SelectionChangedEventArgs e)
        {
            if (DateCombo.SelectedItem is string dateStr)
            {
                var filtered = _allSessions.Where(s => s.DateOnly == dateStr).ToList();
                SessionsList.ItemsSource = filtered;
            }
        }

        private void SelectSeat_Click(object? sender, RoutedEventArgs e)
        {
            var btn = (Button)sender!;
            var session = (Session)btn.Tag!;
            new SeatSelectionWindow(session, _tcp).Show();
            this.Close();
        }
    }
}
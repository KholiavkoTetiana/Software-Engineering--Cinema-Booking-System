using Avalonia.Controls;
using Avalonia.Interactivity;
using CinemaModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace CinemaClient.Views
{
    public partial class SessionWindow : Window
    {
        private readonly Movie _movie;
        private readonly TcpService _tcpService;

        // Потрібен порожній конструктор для XAML
        public SessionWindow() { }

        public SessionWindow(Movie movie, TcpService tcpService)
        {
            InitializeComponent();
            _movie = movie;
            _tcpService = tcpService;
            this.DataContext = _movie; // DataBinding для Title
            LoadSessions();
        }

        private async void LoadSessions()
        {
            var packet = new NetworkPacket
            {
                Command = "GET_SESSIONS",
                Payload = JsonConvert.SerializeObject(_movie.Id)
            };
            var response = await _tcpService.SendRequestAsync(packet);

            if (response.Command != "ERROR")
            {
                var sessions = JsonConvert.DeserializeObject<List<Session>>(response.Payload);
                SessionsListBox.ItemsSource = sessions;
            }
            else
            {
                // TODO: Показати помилку
            }
        }

        private async void BookSession_Click(object sender, RoutedEventArgs e)
        {
            var selectedSession = SessionsListBox.SelectedItem as Session;
            if (selectedSession == null) return;

            // Вимога: Багатовіконний інтерфейс
            var bookingWindow = new BookingWindow(selectedSession, _tcpService);
            await bookingWindow.ShowDialog(this);
            
            // Можливо, закрити це вікно після бронювання
            // this.Close();
        }
    }
}
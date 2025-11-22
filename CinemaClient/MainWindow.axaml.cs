using Avalonia.Controls;
using Avalonia.Interactivity;
using CinemaModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using CinemaClient.Views;

namespace CinemaClient
{
    public partial class MainWindow : Window
    {
        private TcpService _tcp = new TcpService();

        public MainWindow()
        {
            InitializeComponent();
            LoadMovies();
        }

        private async void LoadMovies()
        {
            var packet = new NetworkPacket { Command = "GET_MOVIES" };
            var response = await _tcp.SendRequestAsync(packet);
            if (!string.IsNullOrEmpty(response.JsonData))
            {
                MoviesList.ItemsSource = JsonConvert.DeserializeObject<List<Movie>>(response.JsonData);
            }
        }

        private void Refresh_Click(object? sender, RoutedEventArgs e) => LoadMovies();

        private void OpenAdmin_Click(object? sender, RoutedEventArgs e)
        {
            new AdminWindow(_tcp).Show();
        }

        private void Movie_Click(object? sender, RoutedEventArgs e)
        {
            var btn = (Button)sender!;
            var movie = (Movie)btn.Tag!;
            // Перехід на Екран 2: Вибір дати
            new DateSelectionWindow(movie, _tcp).Show();
        }
    }
}
using Avalonia.Controls;
using Avalonia.Input;
using CinemaClient.Views;
using CinemaModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace CinemaClient
{
    public partial class MainWindow : Window
    {
        private readonly TcpService _tcpService;

        public MainWindow()
        {
            InitializeComponent();
            _tcpService = new TcpService();
            LoadMovies();
        }

        // 1. Завантажуємо фільми з сервера
        private async void LoadMovies()
        {
            var packet = new NetworkPacket { Command = "GET_MOVIES" };
            var response = await _tcpService.SendRequestAsync(packet);

            if (response.Command != "ERROR")
            {
                var movies = JsonConvert.DeserializeObject<List<Movie>>(response.Payload);
                MoviesListBox.ItemsSource = movies; // DataBinding
            }
            else
            {
                // Тут можна показати вікно з помилкою
                // (Виконання вимоги про Багатовіконність)
                var errorDialog = new Window
                {
                    Title = "Помилка",
                    Content = new TextBlock { Text = $"Не вдалось підключитись: {response.Payload}", Margin = new(20) },
                    Width = 400, Height = 150
                };
                await errorDialog.ShowDialog(this);
            }
        }

        // 2. Обробка кліку на фільм
        private async void Movie_Tapped(object sender, TappedEventArgs e)
        {
            var border = (Border)sender;
            var movie = (Movie)border.DataContext;
            
            if(movie != null)
            {
                // Вимога: Багатовіконний інтерфейс
                var sessionWindow = new SessionWindow(movie, _tcpService);
                await sessionWindow.ShowDialog(this);
            }
        }
    }
}
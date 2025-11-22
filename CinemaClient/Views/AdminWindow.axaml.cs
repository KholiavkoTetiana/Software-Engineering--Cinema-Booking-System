using Avalonia.Controls;
using Avalonia.Interactivity;
using CinemaModels;
using Newtonsoft.Json;

namespace CinemaClient.Views
{
    public partial class AdminWindow : Window
    {
        private TcpService _tcp;
        public AdminWindow() { InitializeComponent(); }
        public AdminWindow(TcpService tcp) { InitializeComponent(); _tcp = tcp; }

        private async void Save_Click(object? sender, RoutedEventArgs e)
        {
            try {
                var m = new Movie {
                    Title = TitleBox.Text,
                    Description = DescBox.Text,
                    DurationMinutes = int.Parse(DurBox.Text)
                };
                await _tcp.SendRequestAsync(new NetworkPacket { 
                    Command = "ADD_MOVIE", 
                    JsonData = JsonConvert.SerializeObject(m) 
                });
                ResultText.Text = "Фільм додано!";
            } catch { ResultText.Text = "Помилка вводу!"; }
        }
    }
}
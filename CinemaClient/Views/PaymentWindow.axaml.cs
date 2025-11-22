using Avalonia.Controls;
using Avalonia.Interactivity;
using CinemaModels;
using Newtonsoft.Json;

namespace CinemaClient.Views
{
    public partial class PaymentWindow : Window
    {
        private Ticket _ticket;
        private TcpService _tcp;

        public PaymentWindow() { InitializeComponent(); }

        public PaymentWindow(Ticket t, TcpService tcp)
        {
            InitializeComponent();
            _ticket = t;
            _tcp = tcp;
        }

        private async void Pay_Click(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text)) return;

            _ticket.CustomerName = NameBox.Text;
            _ticket.CustomerEmail = EmailBox.Text ?? "";

            var packet = new NetworkPacket 
            { 
                Command = "BOOK_TICKET", 
                JsonData = JsonConvert.SerializeObject(_ticket) 
            };
            
            var resp = await _tcp.SendRequestAsync(packet);
            
            if (resp.JsonData == "OK")
            {
                NameBox.Text = "Успішно оплачено!";
                ((Button)sender!).IsEnabled = false;
            }
            else
            {
                NameBox.Text = "Помилка: місце зайнято";
            }
        }
    }
}
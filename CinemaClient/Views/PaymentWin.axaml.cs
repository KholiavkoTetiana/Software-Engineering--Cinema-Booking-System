using Avalonia.Controls;
using Avalonia.Interactivity;
using CinemaModels;
using Newtonsoft.Json;
using Avalonia.Media;
namespace CinemaClient.Views {
    public partial class PaymentWin : Window {
        TcpService tcp = new TcpService();
        Ticket ticket;
        
        public PaymentWin() { InitializeComponent(); }
        public PaymentWin(Ticket t, decimal price) : this() {
            ticket = t;
            TotalTxt.Text = $"До сплати: {price} грн";
            
            if (App.CurrentUser != null) {
                TName.Text = App.CurrentUser.Name;
                TPhone.Text = App.CurrentUser.Phone;
            }
        }
        
        async void OnPay(object s, RoutedEventArgs e) {
            if(string.IsNullOrWhiteSpace(TName.Text) || string.IsNullOrWhiteSpace(TEmail.Text) || string.IsNullOrWhiteSpace(TPhone.Text)) {
                ResTxt.Text = "Заповніть всі поля!"; ResTxt.Foreground = Brushes.Red; return;
            }
            
            ticket.CustomerName = TName.Text;
            ticket.CustomerPhone = TPhone.Text;
            ticket.CustomerEmail = TEmail.Text;
            ticket.CardNumber = TCard.Text;

            var btn = s as Button;
            btn.IsEnabled = false; btn.Content = "Обробка...";

            var res = await tcp.Send("BOOK", JsonConvert.SerializeObject(ticket));
            
            if(res.JsonData == "OK") {
                ResTxt.Text = $"КУПЛЕНО!\nКвиток надіслано на {ticket.CustomerEmail}";
                ResTxt.Foreground = Brushes.Green;
                btn.Content = "Успіх";
            } else {
                ResTxt.Text = "Помилка: місце вже зайнято!";
                ResTxt.Foreground = Brushes.Red;
                btn.IsEnabled = true; btn.Content = "Спробувати ще раз";
            }
        }
    }
}

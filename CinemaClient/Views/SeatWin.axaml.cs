using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using CinemaModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
namespace CinemaClient.Views {
    public partial class SeatWin : Window {
        TcpService tcp = new TcpService();
        Session sess;
        Ticket sel;
        public SeatWin() { InitializeComponent(); }
        public SeatWin(Session s) : this() { sess = s; Load(); }
        async void Load() {
            var res = await tcp.Send("GET_TAKEN", sess.Id.ToString());
            var taken = JsonConvert.DeserializeObject<List<Ticket>>(res.JsonData) ?? new List<Ticket>();
            for(int r=1; r<=5; r++) 
                for(int n=1; n<=8; n++) {
                    var b = new Button { Content=$"{r}-{n}", Width=45, Height=45, Margin=new(3) };
                    if(taken.Any(t => t.Row==r && t.SeatNumber==n)) { b.Background=Brushes.Red; b.IsEnabled=false; } 
                    else { b.Click += OnSeat; b.Tag = new Ticket { Row=r, SeatNumber=n }; b.Background=Brushes.LightGreen; }
                    Grid.Children.Add(b);
                }
        }
        void OnSeat(object s, RoutedEventArgs e) {
            var b = s as Button;
            sel = b.Tag as Ticket;
            Info.Text = $"Ряд: {sel.Row}\nМісце: {sel.SeatNumber}\nЦіна: {sess.Price} грн";
            BuyBtn.IsEnabled = true;
        }
        async void OnToPay(object s, RoutedEventArgs e) {
            if(App.CurrentUser == null) { Err.Text = "Спочатку увійдіть в акаунт!"; return; }
            sel.SessionId = sess.Id;
            sel.CustomerName = App.CurrentUser.Name;
            sel.CustomerPhone = App.CurrentUser.Phone;
            var res = await tcp.Send("BOOK", JsonConvert.SerializeObject(sel));
            if(res.JsonData == "OK") { Info.Text = "КУПЛЕНО!"; BuyBtn.IsEnabled=false; } 
            else Err.Text = "Помилка!";
        }
    }
}

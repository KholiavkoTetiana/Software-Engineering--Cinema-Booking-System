using Avalonia.Controls;
using Avalonia.Interactivity;
using CinemaModels;
using Newtonsoft.Json;
namespace CinemaClient.Views {
    public partial class AuthWin : Window {
        TcpService tcp = new TcpService();
        MainWindow _main;
        public AuthWin(MainWindow m) { InitializeComponent(); _main = m; }
        async void OnLogin(object s, RoutedEventArgs e) {
            var u = new User { Phone = LPhone.Text, Password = LPass.Text };
            var res = await tcp.Send("LOGIN", JsonConvert.SerializeObject(u));
            if(res.JsonData != "FAIL") {
                App.CurrentUser = JsonConvert.DeserializeObject<User>(res.JsonData);
                _main.UpdateUI(); Close();
            } else LMsg.Text = "Невірні дані";
        }
        async void OnReg(object s, RoutedEventArgs e) {
            if(string.IsNullOrWhiteSpace(RPhone.Text) || string.IsNullOrWhiteSpace(RPass.Text)) { RMsg.Text="Заповніть поля!"; return; }
            var u = new User { Name=RName.Text, Phone=RPhone.Text, Password=RPass.Text };
            var res = await tcp.Send("REGISTER", JsonConvert.SerializeObject(u));
            if (res.JsonData == "OK") RMsg.Text = "Успішно! Увійдіть.";
            else RMsg.Text = "Помилка: телефон вже існує!";
        }
    }
}

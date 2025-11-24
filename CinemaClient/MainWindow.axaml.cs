using Avalonia.Controls;
using Avalonia.Interactivity;
using CinemaModels;
using Newtonsoft.Json;
using System.Collections.Generic;
namespace CinemaClient {
    public partial class MainWindow : Window {
        TcpService tcp = new TcpService();
        public MainWindow() { InitializeComponent(); OnRefresh(null, null); UpdateUI(); }
        public void UpdateUI() {
            bool isAuth = App.CurrentUser != null;
            BtnLogin.IsVisible = !isAuth; BtnProfile.IsVisible = isAuth; BtnLogout.IsVisible = isAuth;
            if(isAuth) BtnProfile.Content = App.CurrentUser.Name;
        }
        async void OnRefresh(object s, RoutedEventArgs e) {
            var res = await tcp.Send("GET_MOVIES");
            if(res.JsonData.StartsWith("[")) List.ItemsSource = JsonConvert.DeserializeObject<List<Movie>>(res.JsonData);
        }
        void OnAdmin(object s, RoutedEventArgs e) { var w = new Views.AdminWin(); w.Show(); w.Activate(); }
        void OnMovie(object s, RoutedEventArgs e) { 
            var m = (s as Button).Tag as Movie;
            var w = new Views.SessionWin(m); w.Show(); w.Activate();
        }
        void OnLogin(object s, RoutedEventArgs e) { new Views.AuthWin(this).Show(); }
        void OnProfile(object s, RoutedEventArgs e) { new Views.ProfileWin().Show(); }
        void OnLogout(object s, RoutedEventArgs e) { App.CurrentUser = null; UpdateUI(); }
    }
}

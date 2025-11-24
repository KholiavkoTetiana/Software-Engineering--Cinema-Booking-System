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
            bool isAdmin = isAuth && App.CurrentUser.IsAdmin;

            BtnLogin.IsVisible = !isAuth;
            BtnProfile.IsVisible = isAuth;
            BtnLogout.IsVisible = isAuth;
            AdminPanel.IsVisible = isAdmin;

            if(isAuth) BtnProfile.Content = App.CurrentUser.Name;
            OnRefresh(null, null);
        }
        
        async void OnRefresh(object s, RoutedEventArgs e) {
            // Адмін бачить всі фільми, звичайні люди - тільки ті, де є сеанси
            string param = (App.CurrentUser?.IsAdmin == true) ? "ADMIN" : "";
            var res = await tcp.Send("GET_MOVIES", param);
            if(res.JsonData.StartsWith("[")) {
                List.ItemsSource = JsonConvert.DeserializeObject<List<Movie>>(res.JsonData);
            }
        }
        void OnAdd(object s, RoutedEventArgs e) { var w = new Views.AdminAddWin(); w.Show(); w.Activate(); }
        void OnDelSession(object s, RoutedEventArgs e) { var w = new Views.AdminDelWin(); w.Show(); w.Activate(); }
        
        void OnMovie(object s, RoutedEventArgs e) { 
            var m = (s as Button).Tag as Movie;
            var w = new Views.SessionWin(m); w.Show(); w.Activate();
        }
        
        void OnLogin(object s, RoutedEventArgs e) { new Views.AuthWin(this).Show(); }
        void OnProfile(object s, RoutedEventArgs e) { new Views.ProfileWin().Show(); }
        void OnLogout(object s, RoutedEventArgs e) { App.CurrentUser = null; UpdateUI(); }
    }
}

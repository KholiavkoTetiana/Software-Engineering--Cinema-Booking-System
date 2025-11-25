using Avalonia.Controls;
using Avalonia.Interactivity;
using CinemaModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace CinemaClient {
    public partial class MainWindow : Window {
        TcpService tcp = new TcpService();

        public MainWindow() { 
            InitializeComponent(); 
            OnRefresh(null, null); 
            UpdateUI(); 
        }
        
        public void UpdateUI() {
            bool isAuth = App.CurrentUser != null;
            bool isAdmin = isAuth && App.CurrentUser.IsAdmin;

            // Кнопки Вхід/Вихід
            BtnLogin.IsVisible = !isAuth;
            BtnLogout.IsVisible = isAuth;
            
            // Панель Адміна (зелена, червона, помаранчева кнопки) - тільки для адміна
            AdminPanel.IsVisible = isAdmin;

            // Кнопка Кабінет - ТІЛЬКИ для звичайного користувача (не адміна)
            BtnProfile.IsVisible = isAuth && !isAdmin;

            if (isAuth && !isAdmin) {
                BtnProfile.Content = App.CurrentUser.Name;
            }
            
            // Оновлюємо список фільмів при зміні статусу
            OnRefresh(null, null);
        }
        
        async void OnRefresh(object? s, RoutedEventArgs? e) {
            // Адмін бачить всі фільми (щоб додати сеанси), користувачі - тільки ті, що мають сеанси
            string param = (App.CurrentUser?.IsAdmin == true) ? "ADMIN" : "";
            
            var res = await tcp.Send("GET_MOVIES", param);
            if(res.JsonData.StartsWith("[")) {
                var list = JsonConvert.DeserializeObject<List<Movie>>(res.JsonData);
                List.ItemsSource = list;
            }
        }

        // --- Кнопки Адмін-панелі ---
        void OnAllTickets(object s, RoutedEventArgs e) { new Views.TicketsListWin().Show(); }
        void OnAdd(object s, RoutedEventArgs e) { var w = new Views.AdminAddWin(); w.Show(); w.Activate(); }
        void OnDelSession(object s, RoutedEventArgs e) { var w = new Views.AdminDelWin(); w.Show(); w.Activate(); }
        
        // --- Взаємодія ---
        void OnMovie(object s, RoutedEventArgs e) { 
            var m = (s as Button).Tag as Movie;
            var w = new Views.SessionWin(m); w.Show(); w.Activate();
        }

        // Метод видалення (залишаємо для сумісності, хоча кнопку з UI ми прибрали)
        async void OnDelete(object s, RoutedEventArgs e) {
            var m = (s as Button).Tag as Movie;
            await tcp.Send("DEL_MOVIE", m.Id.ToString());
            OnRefresh(null, null);
        }

        // --- Акаунт ---
        void OnLogin(object s, RoutedEventArgs e) { new Views.AuthWin(this).Show(); }
        void OnProfile(object s, RoutedEventArgs e) { new Views.ProfileWin().Show(); }
        
        void OnLogout(object s, RoutedEventArgs e) { 
            App.CurrentUser = null; 
            UpdateUI(); 
        }
    }
}
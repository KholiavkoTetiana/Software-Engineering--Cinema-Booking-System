using Avalonia.Controls;
using Avalonia.Interactivity;
using CinemaModels;
using Newtonsoft.Json;
using System.Collections.Generic;
namespace CinemaClient.Views {
    public partial class AdminDelWin : Window {
        TcpService tcp = new TcpService();
        public AdminDelWin() { InitializeComponent(); Load(); }
        async void Load() {
            var resM = await tcp.Send("GET_MOVIES", "ADMIN");
            MList.ItemsSource = JsonConvert.DeserializeObject<List<Movie>>(resM.JsonData);
            
            var resS = await tcp.Send("GET_ALL_SESSIONS"); // Треба додати на сервер
            if(resS.JsonData != "") SList.ItemsSource = JsonConvert.DeserializeObject<List<Session>>(resS.JsonData);
        }
        async void OnDelMovie(object s, RoutedEventArgs e) {
            var m = (s as Button).Tag as Movie;
            await tcp.Send("DEL_MOVIE", m.Id.ToString());
            Load();
        }
        async void OnDelSess(object s, RoutedEventArgs e) {
            var ss = (s as Button).Tag as Session;
            await tcp.Send("DEL_SESSION", ss.Id.ToString());
            Load();
        }
    }
}

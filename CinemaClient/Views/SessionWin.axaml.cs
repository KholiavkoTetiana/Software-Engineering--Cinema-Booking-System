using Avalonia.Controls;
using Avalonia.Interactivity;
using CinemaModels;
using Newtonsoft.Json;
using System.Collections.Generic;
namespace CinemaClient.Views {
    public partial class SessionWin : Window {
        TcpService tcp = new TcpService();
        public SessionWin() { InitializeComponent(); }
        public SessionWin(Movie m) : this() {
            TitleTxt.Text = m.Title;
            Load(m.Id);
        }
        async void Load(long mid) {
            var res = await tcp.Send("GET_SESSIONS", mid.ToString());
            if(res.JsonData.StartsWith("[")) SList.ItemsSource = JsonConvert.DeserializeObject<List<Session>>(res.JsonData);
        }
        void OnPick(object s, RoutedEventArgs e) {
            var sess = (s as Button).Tag as Session;
            var w = new SeatWin(sess); w.Show(); w.Activate();
            Close();
        }
    }
}

using Avalonia.Controls;
using CinemaModels;
using Newtonsoft.Json;
using System.Collections.Generic;
namespace CinemaClient.Views {
    public partial class ProfileWin : Window {
        TcpService tcp = new TcpService();
        public ProfileWin() { InitializeComponent(); Load(); }
        async void Load() {
            if(App.CurrentUser == null) return;
            var res = await tcp.Send("GET_HISTORY", App.CurrentUser.Phone);
            HistoryList.ItemsSource = JsonConvert.DeserializeObject<List<Ticket>>(res.JsonData);
        }
    }
}

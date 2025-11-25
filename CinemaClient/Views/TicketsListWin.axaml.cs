using Avalonia.Controls;
using CinemaModels;
using Newtonsoft.Json;
using System.Collections.Generic;
namespace CinemaClient.Views {
    public partial class TicketsListWin : Window {
        TcpService tcp = new TcpService();
        public TicketsListWin() { InitializeComponent(); Load(); }
        async void Load() {
            var res = await tcp.Send("GET_ALL_TICKETS");
            AllTicketsList.ItemsSource = JsonConvert.DeserializeObject<List<Ticket>>(res.JsonData);
        }
    }
}

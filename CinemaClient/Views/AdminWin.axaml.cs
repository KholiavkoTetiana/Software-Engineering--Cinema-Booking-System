using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using CinemaModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace CinemaClient.Views {
    public partial class AdminWin : Window {
        TcpService tcp = new TcpService();
        long mid = -1;
        public AdminWin() { InitializeComponent(); }
        
        void OnLogin(object s, RoutedEventArgs e) {
            if(Pass.Text == "admin") { LoginP.IsVisible=false; MainP.IsVisible=true; }
        }
        
        async void OnBrowse(object s, RoutedEventArgs e) {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions {
                Title = "Оберіть постер", AllowMultiple = false,
                FileTypeFilter = new[] { FilePickerFileTypes.ImageAll }
            });
            if(files.Count >= 1) TPoster.Text = files[0].Path.ToString();
        }

        async void OnAddMovie(object s, RoutedEventArgs e) {
            try {
                var m = new Movie { 
                    Title=TTitle.Text, Description=TDesc.Text, 
                    DurationMinutes=int.Parse(TDur.Text), PosterUrl=TPoster.Text ?? "" 
                };
                var res = await tcp.Send("ADD_MOVIE", JsonConvert.SerializeObject(m));
                mid = long.Parse(res.JsonData);
                Msg.Text = "Фільм OK! ID="+mid;
                Msg.Foreground = Avalonia.Media.Brushes.Green;
                SessP.IsEnabled = true;
            } catch { Msg.Text = "Помилка вводу"; Msg.Foreground = Avalonia.Media.Brushes.Red; }
        }
        
        async void OnAddSess(object s, RoutedEventArgs e) {
            try {
                var dt = DDate.SelectedDate.Value.Date + DTime.SelectedTime.Value;
                var sess = new Session { MovieId=mid, StartTime=dt, Price=decimal.Parse(TPrice.Text), HallName=THall.Text };
                await tcp.Send("ADD_SESSION", JsonConvert.SerializeObject(sess));
                Msg.Text = "Сеанс додано!";
            } catch { Msg.Text = "Помилка сеансу"; }
        }
    }
}

using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using CinemaModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
namespace CinemaClient.Views {
    public partial class AdminAddWin : Window {
        TcpService tcp = new TcpService();
        long mid = -1;
        public AdminAddWin() { InitializeComponent(); }
        async void OnBrowse(object s, RoutedEventArgs e) {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions { Title="Оберіть постер", AllowMultiple=false });
            if(files.Count >= 1) TPoster.Text = files[0].Path.ToString();
        }
        async void OnAddMovie(object s, RoutedEventArgs e) {
            if(string.IsNullOrEmpty(TTitle.Text) || string.IsNullOrEmpty(TDur.Text)) { Msg.Text="Назва і тривалість обов'язкові!"; return; }
            try {
                var m = new Movie { Title=TTitle.Text, Description=TDesc.Text, DurationMinutes=int.Parse(TDur.Text), PosterUrl=TPoster.Text ?? "" };
                var res = await tcp.Send("ADD_MOVIE", JsonConvert.SerializeObject(m));
                mid = long.Parse(res.JsonData);
                Msg.Text = "Фільм OK! ID="+mid; SessP.IsEnabled = true;
            } catch { Msg.Text = "Помилка вводу"; }
        }
        async void OnAddSess(object s, RoutedEventArgs e) {
            if (DStart.SelectedDate == null || DEnd.SelectedDate == null) return;
            try {
                var start = DStart.SelectedDate.Value.Date;
                var end = DEnd.SelectedDate.Value.Date;
                var times = TTimes.Text.Split(',');
                int added = 0; int busy = 0;

                for (var day = start; day <= end; day = day.AddDays(1)) {
                    foreach(var tStr in times) {
                        if(TimeSpan.TryParse(tStr.Trim(), out var ts)) {
                            var sess = new Session { 
                                MovieId=mid, StartTime=day+ts, 
                                Price=decimal.Parse(TPrice.Text), HallName=THall.Text 
                            };
                            var res = await tcp.Send("ADD_SESSION", JsonConvert.SerializeObject(sess));
                            if (res.JsonData == "OK") added++; else busy++;
                        }
                    }
                }
                Msg.Text = $"Додано: {added}, Зайнято: {busy}";
                TTimes.Text = ""; // [ВИПРАВЛЕНО] Очищаємо тільки години
            } catch { Msg.Text = "Помилка формату!"; }
        }
        // [ВИПРАВЛЕНО] Повне очищення форми
        void OnClear(object s, RoutedEventArgs e) {
            TTitle.Text=""; TDesc.Text=""; TDur.Text=""; TPoster.Text="";
            mid = -1; SessP.IsEnabled = false; Msg.Text=""; TTimes.Text="";
        }
    }
}

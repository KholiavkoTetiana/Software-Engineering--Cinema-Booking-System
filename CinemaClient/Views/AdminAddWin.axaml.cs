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
        
        public AdminAddWin() { InitializeComponent(); }
        
        async void OnBrowse(object s, RoutedEventArgs e) {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions { Title="Оберіть постер", AllowMultiple=false });
            if(files.Count >= 1) TPoster.Text = files[0].Path.ToString();
        }
        
        async void OnSaveAndGenerate(object s, RoutedEventArgs e) {
            // 1. ВАЛІДАЦІЯ (Перевіряємо все одразу)
            if(string.IsNullOrEmpty(TTitle.Text) || string.IsNullOrEmpty(TDur.Text)) { 
                Msg.Text="Введіть назву та тривалість фільму!"; Msg.Foreground = Avalonia.Media.Brushes.Red; return; 
            }
            if(string.IsNullOrEmpty(TTimes.Text) || string.IsNullOrEmpty(TPrice.Text)) { 
                Msg.Text="Введіть час та ціну сеансів!"; Msg.Foreground = Avalonia.Media.Brushes.Red; return; 
            }

            try {
                // 2. СТВОРЕННЯ ФІЛЬМУ
                var m = new Movie { 
                    Title = TTitle.Text, 
                    Genre = TDesc.Text ?? "", // Записуємо в Genre
                    DurationMinutes = int.Parse(TDur.Text), 
                    PosterUrl = TPoster.Text ?? "" 
                };
                var res = await tcp.Send("ADD_MOVIE", JsonConvert.SerializeObject(m));
                
                if (!long.TryParse(res.JsonData, out long mid)) {
                    Msg.Text = "Помилка сервера при створенні фільму"; return;
                }

                // 3. ГЕНЕРАЦІЯ СЕАНСІВ
                var start = DStart.SelectedDate?.Date ?? DateTime.Now.Date;
                var end = DEnd.SelectedDate?.Date ?? start;
                var times = TTimes.Text.Split(',');
                int added = 0; int busy = 0;

                for (var day = start; day <= end; day = day.AddDays(1)) {
                    foreach(var tStr in times) {
                        if(TimeSpan.TryParse(tStr.Trim(), out var ts)) {
                            var sess = new Session { 
                                MovieId=mid, 
                                StartTime=day+ts, 
                                Price=decimal.Parse(TPrice.Text), 
                                HallName=THall.Text ?? "RED"
                            };
                            var resS = await tcp.Send("ADD_SESSION", JsonConvert.SerializeObject(sess));
                            if (resS.JsonData == "OK") added++; else busy++;
                        }
                    }
                }
                
                // 4. РЕЗУЛЬТАТ
                if (added == 0 && busy > 0) {
                     Msg.Text = "Увага! Всі сеанси зайняті (конфлікт часу/залу). Фільм створено без сеансів.";
                     Msg.Foreground = Avalonia.Media.Brushes.Orange;
                }
                else {
                     Msg.Text = $"Успіх! Фільм додано. Сеансів: {added}.";
                     Msg.Foreground = Avalonia.Media.Brushes.Green;
                     
                     // [ВИПРАВЛЕНО] Очищаємо тільки години, щоб можна було додати ще сеанси до цього фільму
                     TTimes.Text = "";
                }

            } catch (Exception ex) { 
                Msg.Text = "Помилка даних: " + ex.Message; 
                Msg.Foreground = Avalonia.Media.Brushes.Red;
            }
        }
        
        // [ВИПРАВЛЕНО] Повне очищення по кнопці "Очистити"
        void OnClear(object? s, RoutedEventArgs? e) {
            TTitle.Text=""; TDesc.Text=""; TDur.Text=""; TPoster.Text="";
            TTimes.Text=""; TPrice.Text=""; THall.Text="";
            Msg.Text = "Форму очищено";
        }
    }
}

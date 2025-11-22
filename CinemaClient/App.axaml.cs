using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CinemaModels;
namespace CinemaClient {
    public partial class App : Application {
        // Глобальний користувач
        public static User? CurrentUser;
        
        public override void Initialize() { AvaloniaXamlLoader.Load(this); }
        public override void OnFrameworkInitializationCompleted() {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                desktop.MainWindow = new MainWindow();
            base.OnFrameworkInitializationCompleted();
        }
    }
}

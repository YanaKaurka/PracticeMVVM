using System.Windows;
using PracticeMVVM.Services;
using PracticeMVVM.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace PracticeMVVM;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    public static ServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var sc = new ServiceCollection();

        // Сервисы
        sc.AddSingleton<IHabitRepository, HabitRepository>();
        sc.AddSingleton<IDialogService, WpfDialogService>();
        sc.AddSingleton<INavigationService, NavigationService>();

        // ViewModels
        sc.AddSingleton<MainViewModel>();
        sc.AddTransient<HabitListViewModel>();
        sc.AddTransient<HabitEditViewModel>();
        sc.AddTransient<HabitDashboardViewModel>();

        Services = sc.BuildServiceProvider();

        var mainVm = Services.GetRequiredService<MainViewModel>();
        var window = new MainWindow { DataContext = mainVm };
        window.Show();
    }
}

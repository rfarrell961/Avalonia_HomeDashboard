using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using HomeDashboard.ViewModels;
using HomeDashboard.Views;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace HomeDashboard;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        ServiceCollection services = new ServiceCollection();
        services.AddScoped<MainViewModel>();

        IServiceProvider serviceProvider = services.BuildServiceProvider();
        MainViewModel mainViewModel = serviceProvider.GetRequiredService<MainViewModel>();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = mainViewModel,
            };
        }
        else
        {
            throw new Exception("Unsupported application lifetime");
        }

        base.OnFrameworkInitializationCompleted();
    }
}
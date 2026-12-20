using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using HomeDashboard.Models;
using HomeDashboard.Models.Contexts;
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
        EnvironmentVariables env = EnvironmentVariables.Load(EnvironmentVariables.ENVIRONMENT_FILE);

        MainViewModel mainViewModel = new MainViewModel(env);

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
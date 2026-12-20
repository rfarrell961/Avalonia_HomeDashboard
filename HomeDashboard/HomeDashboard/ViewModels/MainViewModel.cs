using CommunityToolkit.Mvvm.ComponentModel;
using HomeDashboard.Models;
using HomeDashboard.Models.Contexts;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace HomeDashboard.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly IServiceProvider _services;

    public SessionContext Session { get; }

    public MainViewModel(EnvironmentVariables env)
    {
        ServiceCollection services = new ServiceCollection();

        services.AddSingleton(env);

        // View Models
        services.AddTransient<MainViewModel>();
        services.AddTransient<HomePageViewModel>();

        // Models
        services.AddSingleton<CalendarContext>();
        services.AddSingleton<SessionContext>();

        _services = services.BuildServiceProvider();

        Session = _services.GetRequiredService<SessionContext>();
        Session.CurrentViewModel = _services.GetRequiredService<HomePageViewModel>();
    }
}

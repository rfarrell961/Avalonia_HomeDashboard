using CommunityToolkit.Mvvm.ComponentModel;
using HomeDashboard.Models;
using HomeDashboard.Models.Contexts;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace HomeDashboard.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public static string APPLICATION_NAME = "HomeDashboard";

    private readonly IServiceProvider _services;
    private readonly CalendarContext _calendarContext;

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
        _calendarContext = _services.GetRequiredService<CalendarContext>();

        Task startup = StartupAsync();
    }

    private async Task StartupAsync()
    {
        await _calendarContext.LoadCalendarData(CancellationToken.None);
    }
}

using Microsoft.Extensions.DependencyInjection;
using System;
using System.Net.Http;
using System.Windows;
using TodoApp.WPF.Services;
using TodoApp.WPF.ViewModels;

namespace TodoApp.WPF;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private readonly IServiceProvider _serviceProvider;

    public App()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();
    }

    private void ConfigureServices(IServiceCollection services)
    {
        // 注册HttpClient
        services.AddSingleton<HttpClient>(sp =>
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5000/") // 需要与API地址匹配
            };
            client.DefaultRequestHeaders.Add("Accept", "application/json");
            return client;
        });

        // 注册服务
        services.AddSingleton<ITodoService, ApiTodoService>();
        services.AddSingleton<IReminderService, ApiReminderService>();
        services.AddSingleton<IStatisticsService, ApiStatisticsService>();

        // 注册视图模型
        services.AddSingleton<MainViewModel>();
        services.AddTransient<TodoItemViewModel>();

        // 注册主窗口
        services.AddSingleton<MainWindow>();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // 获取主窗口并显示
        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.DataContext = _serviceProvider.GetRequiredService<MainViewModel>();
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        // 停止提醒检查
        var reminderService = _serviceProvider.GetRequiredService<IReminderService>();
        reminderService.StopReminderCheckingAsync().Wait();

        base.OnExit(e);
    }
}


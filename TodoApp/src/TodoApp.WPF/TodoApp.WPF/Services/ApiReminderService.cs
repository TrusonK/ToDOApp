using System.Net.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using TodoApp.Core.DTOs;

namespace TodoApp.WPF.Services;

public class ApiReminderService : ApiServiceBase, IReminderService
{
    private const string BaseUrl = "api/reminders";
    private System.Timers.Timer? _reminderTimer;

    public ApiReminderService(HttpClient httpClient) : base(httpClient)
    {
    }

    public async Task<IEnumerable<ReminderDto>> GetRemindersAsync()
    {
        var reminders = await GetAsync<List<ReminderDto>>(BaseUrl);
        return reminders ?? new List<ReminderDto>();
    }

    public async Task<IEnumerable<ReminderDto>> GetPendingRemindersAsync()
    {
        var reminders = await GetAsync<List<ReminderDto>>($"{BaseUrl}/pending");
        return reminders ?? new List<ReminderDto>();
    }

    public async Task<ReminderDto?> GetReminderByIdAsync(int id)
    {
        return await GetAsync<ReminderDto>($"{BaseUrl}/{id}");
    }

    public async Task<ReminderDto> CreateReminderAsync(CreateReminderDto createDto)
    {
        var result = await PostAsync<ReminderDto>(BaseUrl, createDto);
        return result ?? throw new InvalidOperationException("创建提醒失败");
    }

    public async Task<bool> UpdateReminderAsync(ReminderDto reminderDto)
    {
        return await PutAsync($"{BaseUrl}/{reminderDto.Id}", reminderDto);
    }

    public async Task<bool> DeleteReminderAsync(int id)
    {
        return await DeleteAsync($"{BaseUrl}/{id}");
    }

    public async Task<bool> MarkAsNotifiedAsync(int id)
    {
        var result = await PatchAsync<object>($"{BaseUrl}/{id}/mark-notified", new { });
        return result != null;
    }

    public async Task StartReminderCheckingAsync()
    {
        // 停止现有的定时器
        await StopReminderCheckingAsync();

        // 创建新定时器
        _reminderTimer = new System.Timers.Timer(60000); // 每60秒检查一次
        _reminderTimer.Elapsed += async (sender, e) => await CheckRemindersAsync();
        _reminderTimer.Start();

        // 立即检查一次
        await CheckRemindersAsync();
    }

    public Task StopReminderCheckingAsync()
    {
        if (_reminderTimer != null)
        {
            _reminderTimer.Stop();
            _reminderTimer.Dispose();
            _reminderTimer = null;
        }
        return Task.CompletedTask;
    }

    private async Task CheckRemindersAsync()
    {
        try
        {
            var pendingReminders = await GetPendingRemindersAsync();
            foreach (var reminder in pendingReminders)
            {
                await ShowReminderNotificationAsync(reminder);
                await MarkAsNotifiedAsync(reminder.Id);
            }
        }
        catch (Exception ex)
        {
            // 在实际应用中应该记录日志
            Console.WriteLine($"检查提醒时发生错误: {ex.Message}");
        }
    }

    private Task ShowReminderNotificationAsync(ReminderDto reminder)
    {
        // 在UI线程上显示消息框
        if (Application.Current != null)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(
                    $"待办事项ID {reminder.TodoItemId} 的提醒时间已到!\n提醒时间: {reminder.ReminderTime:yyyy-MM-dd HH:mm}",
                    "提醒通知",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            });
        }
        else
        {
            // 如果Application.Current为null，回退到控制台输出
            Console.WriteLine($"提醒: 待办事项ID {reminder.TodoItemId} 的提醒时间已到!");
        }

        return Task.CompletedTask;
    }
}
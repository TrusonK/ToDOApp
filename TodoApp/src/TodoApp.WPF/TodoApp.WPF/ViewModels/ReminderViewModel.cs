using CommunityToolkit.Mvvm.ComponentModel;
using TodoApp.Core.DTOs;

namespace TodoApp.WPF.ViewModels;

public partial class ReminderViewModel : ObservableObject
{
    [ObservableProperty]
    private int id;

    [ObservableProperty]
    private int todoItemId;

    [ObservableProperty]
    private DateTime reminderTime;

    [ObservableProperty]
    private bool isNotified;

    [ObservableProperty]
    private string notificationType = "Toast";

    [ObservableProperty]
    private string? todoItemTitle;

    public ReminderViewModel() { }

    public ReminderViewModel(ReminderDto dto, string? todoItemTitle = null)
    {
        Id = dto.Id;
        TodoItemId = dto.TodoItemId;
        ReminderTime = dto.ReminderTime;
        IsNotified = dto.IsNotified;
        NotificationType = dto.NotificationType;
        TodoItemTitle = todoItemTitle;
    }

    public ReminderDto ToDto()
    {
        return new ReminderDto
        {
            Id = Id,
            TodoItemId = TodoItemId,
            ReminderTime = ReminderTime,
            IsNotified = IsNotified,
            NotificationType = NotificationType
        };
    }

    public CreateReminderDto ToCreateDto()
    {
        return new CreateReminderDto
        {
            TodoItemId = TodoItemId,
            ReminderTime = ReminderTime,
            NotificationType = NotificationType
        };
    }

    public string ReminderTimeText => ReminderTime.ToString("yyyy-MM-dd HH:mm");

    public string StatusText => IsNotified ? "已通知" : "待通知";

    public string StatusColor => IsNotified ? "#28A745" : "#FFC107";

    public bool IsOverdue => ReminderTime < DateTime.UtcNow && !IsNotified;

    public string OverdueStatus => IsOverdue ? "已过期" : "正常";

    public string OverdueColor => IsOverdue ? "#DC3545" : "#28A745";
}
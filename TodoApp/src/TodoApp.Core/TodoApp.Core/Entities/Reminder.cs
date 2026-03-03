using System;

namespace TodoApp.Core.Entities;

public class Reminder
{
    public int Id { get; set; }
    public int TodoItemId { get; set; }
    public DateTime ReminderTime { get; set; }
    public bool IsNotified { get; set; }
    public string NotificationType { get; set; } = "Toast"; // "Toast", "Dialog", "Sound"

    // 导航属性
    public virtual TodoItem TodoItem { get; set; } = null!;
}
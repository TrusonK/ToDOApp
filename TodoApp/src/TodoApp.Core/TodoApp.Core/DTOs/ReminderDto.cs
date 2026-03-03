using System;

namespace TodoApp.Core.DTOs;

public class ReminderDto
{
    public int Id { get; set; }
    public int TodoItemId { get; set; }
    public DateTime ReminderTime { get; set; }
    public bool IsNotified { get; set; }
    public string NotificationType { get; set; } = "Toast";
}

public class CreateReminderDto
{
    public int TodoItemId { get; set; }
    public DateTime ReminderTime { get; set; }
    public string NotificationType { get; set; } = "Toast";
}
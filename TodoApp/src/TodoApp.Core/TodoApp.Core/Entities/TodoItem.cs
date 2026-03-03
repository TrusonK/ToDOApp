using System;
using System.Collections.Generic;

namespace TodoApp.Core.Entities;

public class TodoItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public int Priority { get; set; } = 3; // 1-5, 1为最高优先级
    public bool IsCompleted { get; set; }
    public string Category { get; set; } = "未分类";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // 导航属性
    public virtual ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();
}
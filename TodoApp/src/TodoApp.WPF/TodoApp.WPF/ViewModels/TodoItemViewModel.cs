using CommunityToolkit.Mvvm.ComponentModel;
using TodoApp.Core.DTOs;

namespace TodoApp.WPF.ViewModels;

public partial class TodoItemViewModel : ObservableObject
{
    [ObservableProperty]
    private int id;

    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private DateTime? dueDate;

    [ObservableProperty]
    private int priority = 3;

    [ObservableProperty]
    private bool isCompleted;

    [ObservableProperty]
    private string category = "未分类";

    [ObservableProperty]
    private DateTime createdAt;

    [ObservableProperty]
    private DateTime updatedAt;

    public TodoItemViewModel() { }

    public TodoItemViewModel(TodoItemDto dto)
    {
        Id = dto.Id;
        Title = dto.Title;
        Description = dto.Description;
        DueDate = dto.DueDate;
        Priority = dto.Priority;
        IsCompleted = dto.IsCompleted;
        Category = dto.Category;
        CreatedAt = dto.CreatedAt;
        UpdatedAt = dto.UpdatedAt;
    }

    public TodoItemDto ToDto()
    {
        return new TodoItemDto
        {
            Id = Id,
            Title = Title,
            Description = Description,
            DueDate = DueDate,
            Priority = Priority,
            IsCompleted = IsCompleted,
            Category = Category,
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt
        };
    }

    public CreateTodoItemDto ToCreateDto()
    {
        return new CreateTodoItemDto
        {
            Title = Title,
            Description = Description,
            DueDate = DueDate,
            Priority = Priority,
            Category = Category
        };
    }

    public UpdateTodoItemDto ToUpdateDto()
    {
        return new UpdateTodoItemDto
        {
            Title = Title,
            Description = Description,
            DueDate = DueDate,
            Priority = Priority,
            IsCompleted = IsCompleted,
            Category = Category
        };
    }

    public string PriorityText => Priority switch
    {
        1 => "紧急",
        2 => "高",
        3 => "中",
        4 => "低",
        5 => "最低",
        _ => "中"
    };

    public string PriorityColor => Priority switch
    {
        1 => "#dc3545", // 红色
        2 => "#fd7e14", // 橙色
        3 => "#ffc107", // 黄色
        4 => "#0dcaf0", // 浅蓝色
        5 => "#6c757d", // 灰色
        _ => "#ffc107"
    };

    public string DueDateText => DueDate.HasValue ? DueDate.Value.ToString("yyyy-MM-dd") : "无期限";

    public bool IsOverdue => DueDate.HasValue && DueDate < DateTime.UtcNow && !IsCompleted;

    public string StatusText => IsCompleted ? "已完成" : IsOverdue ? "已逾期" : "进行中";

    public string StatusColor => IsCompleted ? "#198754" : IsOverdue ? "#dc3545" : "#0dcaf0";
}
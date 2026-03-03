using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using TodoApp.Core.DTOs;
using TodoApp.WPF.Services;
using TodoApp.WPF.ViewModels;
using Xunit;
using FluentAssertions;

namespace TodoApp.WPF.Tests.ViewModels;

public class MainViewModelTests
{
    private readonly Mock<ITodoService> _todoServiceMock;
    private readonly Mock<IReminderService> _reminderServiceMock;
    private readonly Mock<IStatisticsService> _statisticsServiceMock;
    private readonly MainViewModel _viewModel;

    public MainViewModelTests()
    {
        _todoServiceMock = new Mock<ITodoService>();
        _reminderServiceMock = new Mock<IReminderService>();
        _statisticsServiceMock = new Mock<IStatisticsService>();
        _viewModel = new MainViewModel(
            _todoServiceMock.Object,
            _reminderServiceMock.Object,
            _statisticsServiceMock.Object);
    }

    [Fact]
    public async Task LoadDataAsync_ShouldPopulateTodoItems()
    {
        // Arrange
        var todoItems = new List<TodoItemDto>
        {
            new TodoItemDto { Id = 1, Title = "Test 1" },
            new TodoItemDto { Id = 2, Title = "Test 2" }
        };
        var reminders = new List<ReminderDto>();
        var summary = new StatisticsSummaryDto { TotalTasks = 2 };

        _todoServiceMock.Setup(s => s.GetTodoItemsAsync()).ReturnsAsync(todoItems);
        _reminderServiceMock.Setup(s => s.GetRemindersAsync()).ReturnsAsync(reminders);
        _statisticsServiceMock.Setup(s => s.GetStatisticsSummaryAsync()).ReturnsAsync(summary);

        // Act
        await _viewModel.LoadDataCommand.ExecuteAsync(null);

        // Assert
        _viewModel.TodoItems.Should().HaveCount(2);
        _viewModel.StatisticsSummary.Should().NotBeNull();
        _viewModel.StatisticsSummary?.TotalTasks.Should().Be(2);
    }

    [Fact]
    public async Task LoadDataAsync_WhenServiceFails_ShouldSetErrorMessage()
    {
        // Arrange
        _todoServiceMock.Setup(s => s.GetTodoItemsAsync()).ThrowsAsync(new Exception("API error"));

        // Act
        await _viewModel.LoadDataCommand.ExecuteAsync(null);

        // Assert
        _viewModel.StatusMessage.Should().Contain("加载失败");
    }

    [Fact]
    public async Task DeleteTodoAsync_WithValidItem_ShouldRemoveFromList()
    {
        // Arrange
        var todoItem = new TodoItemDto { Id = 1, Title = "To delete" };
        var viewModelItem = new TodoItemViewModel(todoItem);
        _viewModel.TodoItems.Add(viewModelItem);
        _todoServiceMock.Setup(s => s.DeleteTodoItemAsync(1)).ReturnsAsync(true);

        // Act
        await _viewModel.DeleteTodoCommand.ExecuteAsync(viewModelItem);

        // Assert
        _viewModel.TodoItems.Should().NotContain(viewModelItem);
        _viewModel.StatusMessage.Should().Be("删除成功");
    }

    [Fact]
    public async Task MarkCompleteAsync_ShouldToggleCompletion()
    {
        // Arrange
        var todoItem = new TodoItemDto { Id = 1, Title = "Test", IsCompleted = false };
        var viewModelItem = new TodoItemViewModel(todoItem);
        _viewModel.TodoItems.Add(viewModelItem);
        _todoServiceMock.Setup(s => s.ToggleCompletionAsync(1)).ReturnsAsync(true);

        // Act
        await _viewModel.MarkCompleteCommand.ExecuteAsync(viewModelItem);

        // Assert
        viewModelItem.IsCompleted.Should().BeTrue();
        _viewModel.StatusMessage.Should().Contain("完成");
    }
}
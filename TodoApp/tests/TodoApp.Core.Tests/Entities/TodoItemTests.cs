using System;
using TodoApp.Core.Entities;
using Xunit;
using FluentAssertions;

namespace TodoApp.Core.Tests.Entities;

public class TodoItemTests
{
    [Fact]
    public void TodoItem_DefaultValues_ShouldBeSet()
    {
        var item = new TodoItem();

        item.Title.Should().BeEmpty();
        item.Description.Should().BeEmpty();
        item.Priority.Should().Be(3);
        item.IsCompleted.Should().BeFalse();
        item.Category.Should().Be("未分类");
        item.CreatedAt.Should().BeCloseTo(System.DateTime.UtcNow, TimeSpan.FromSeconds(1));
        item.UpdatedAt.Should().BeCloseTo(System.DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void TodoItem_SetProperties_ShouldHoldValues()
    {
        var now = System.DateTime.UtcNow;
        var item = new TodoItem
        {
            Id = 1,
            Title = "Test",
            Description = "Desc",
            DueDate = now.AddDays(1),
            Priority = 1,
            IsCompleted = true,
            Category = "Work",
            CreatedAt = now,
            UpdatedAt = now
        };

        item.Id.Should().Be(1);
        item.Title.Should().Be("Test");
        item.Description.Should().Be("Desc");
        item.DueDate.Should().Be(now.AddDays(1));
        item.Priority.Should().Be(1);
        item.IsCompleted.Should().BeTrue();
        item.Category.Should().Be("Work");
        item.CreatedAt.Should().Be(now);
        item.UpdatedAt.Should().Be(now);
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Moq.Protected;
using TodoApp.Core.DTOs;
using TodoApp.WPF.Services;
using Xunit;
using FluentAssertions;

namespace TodoApp.WPF.Tests.Services;

public class ApiTodoServiceTests
{
    private readonly Mock<HttpMessageHandler> _handlerMock;
    private readonly HttpClient _httpClient;
    private readonly ApiTodoService _service;

    public ApiTodoServiceTests()
    {
        _handlerMock = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_handlerMock.Object)
        {
            BaseAddress = new Uri("http://localhost/")
        };
        _service = new ApiTodoService(_httpClient);
    }

    [Fact]
    public async Task GetTodoItemsAsync_CallsCorrectUrl()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("[]")
        };
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Get &&
                    req.RequestUri.ToString().EndsWith("api/todoitems")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetTodoItemsAsync();

        // Assert
        result.Should().NotBeNull();
        _handlerMock.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Get &&
                req.RequestUri.ToString().EndsWith("api/todoitems")),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task GetTodoItemByIdAsync_CallsCorrectUrl()
    {
        // Arrange
        var todoItem = new TodoItemDto { Id = 1, Title = "Test" };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(todoItem))
        };
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Get &&
                    req.RequestUri.ToString().EndsWith("api/todoitems/1")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetTodoItemByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result?.Id.Should().Be(1);
    }

    [Fact]
    public async Task CreateTodoItemAsync_CallsPostWithData()
    {
        // Arrange
        var createDto = new CreateTodoItemDto { Title = "New" };
        var todoItem = new TodoItemDto { Id = 1, Title = "New" };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(todoItem))
        };
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Post &&
                    req.RequestUri.ToString().EndsWith("api/todoitems")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _service.CreateTodoItemAsync(createDto);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
    }

    [Fact]
    public async Task DeleteTodoItemAsync_CallsDelete()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.NoContent);
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Delete &&
                    req.RequestUri.ToString().EndsWith("api/todoitems/1")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _service.DeleteTodoItemAsync(1);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task UpdateTodoItemAsync_CallsPutAndGet()
    {
        // Arrange
        var updateDto = new UpdateTodoItemDto { Title = "Updated", Priority = 2 };
        var todoItem = new TodoItemDto { Id = 1, Title = "Updated", Priority = 2 };
        var putResponse = new HttpResponseMessage(HttpStatusCode.OK);
        var getResponse = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(todoItem))
        };
        // Setup for PUT request
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Put &&
                    req.RequestUri.ToString().EndsWith("api/todoitems/1")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(putResponse);
        // Setup for GET request (called after successful PUT)
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Get &&
                    req.RequestUri.ToString().EndsWith("api/todoitems/1")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(getResponse);

        // Act
        var result = await _service.UpdateTodoItemAsync(1, updateDto);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.Title.Should().Be("Updated");
        // Verify PUT was called once
        _handlerMock.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Put &&
                req.RequestUri.ToString().EndsWith("api/todoitems/1")),
            ItExpr.IsAny<CancellationToken>());
        // Verify GET was called once
        _handlerMock.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Get &&
                req.RequestUri.ToString().EndsWith("api/todoitems/1")),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task ToggleCompletionAsync_CallsPatch()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{}")
        };
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Patch &&
                    req.RequestUri.ToString().EndsWith("api/todoitems/1/complete")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _service.ToggleCompletionAsync(1);

        // Assert
        result.Should().BeTrue();
        _handlerMock.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Patch &&
                req.RequestUri.ToString().EndsWith("api/todoitems/1/complete")),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task GetTodoItemsByCategoryAsync_CallsCorrectUrl()
    {
        // Arrange
        var category = "work";
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("[]")
        };
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Get &&
                    req.RequestUri.ToString().EndsWith("api/todoitems/category/work")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetTodoItemsByCategoryAsync(category);

        // Assert
        result.Should().NotBeNull();
        _handlerMock.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Get &&
                req.RequestUri.ToString().EndsWith("api/todoitems/category/work")),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task GetTodoItemsByPriorityAsync_FiltersByPriority()
    {
        // Arrange
        var todoItems = new List<TodoItemDto>
        {
            new TodoItemDto { Id = 1, Title = "High", Priority = 1 },
            new TodoItemDto { Id = 2, Title = "Low", Priority = 3 },
            new TodoItemDto { Id = 3, Title = "High", Priority = 1 }
        };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(todoItems))
        };
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Get &&
                    req.RequestUri.ToString().EndsWith("api/todoitems")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetTodoItemsByPriorityAsync(1);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.All(item => item.Priority == 1).Should().BeTrue();
    }

    [Fact]
    public async Task GetOverdueTodoItemsAsync_FiltersOverdueItems()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var todoItems = new List<TodoItemDto>
        {
            new TodoItemDto { Id = 1, Title = "Overdue", DueDate = now.AddDays(-1), IsCompleted = false },
            new TodoItemDto { Id = 2, Title = "Not Overdue", DueDate = now.AddDays(1), IsCompleted = false },
            new TodoItemDto { Id = 3, Title = "Completed", DueDate = now.AddDays(-1), IsCompleted = true }
        };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(todoItems))
        };
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Get &&
                    req.RequestUri.ToString().EndsWith("api/todoitems")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetOverdueTodoItemsAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result.First().Id.Should().Be(1);
    }
}
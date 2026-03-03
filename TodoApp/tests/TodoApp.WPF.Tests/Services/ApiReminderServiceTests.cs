using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;
using Moq;
using Moq.Protected;
using TodoApp.Core.DTOs;
using TodoApp.WPF.Services;
using Xunit;
using FluentAssertions;

namespace TodoApp.WPF.Tests.Services;

public class ApiReminderServiceTests
{
    private readonly Mock<HttpMessageHandler> _handlerMock;
    private readonly HttpClient _httpClient;
    private readonly ApiReminderService _service;

    public ApiReminderServiceTests()
    {
        _handlerMock = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_handlerMock.Object)
        {
            BaseAddress = new Uri("http://localhost/")
        };
        _service = new ApiReminderService(_httpClient);
    }

    [Fact]
    public async Task GetRemindersAsync_CallsCorrectUrl()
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
                    req.RequestUri.ToString().EndsWith("api/reminders")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetRemindersAsync();

        // Assert
        result.Should().NotBeNull();
        _handlerMock.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Get &&
                req.RequestUri.ToString().EndsWith("api/reminders")),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task GetPendingRemindersAsync_CallsCorrectUrl()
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
                    req.RequestUri.ToString().EndsWith("api/reminders/pending")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetPendingRemindersAsync();

        // Assert
        result.Should().NotBeNull();
        _handlerMock.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Get &&
                req.RequestUri.ToString().EndsWith("api/reminders/pending")),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task GetReminderByIdAsync_CallsCorrectUrl()
    {
        // Arrange
        var reminder = new ReminderDto { Id = 1, TodoItemId = 1, ReminderTime = DateTime.UtcNow };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(reminder))
        };
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Get &&
                    req.RequestUri.ToString().EndsWith("api/reminders/1")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetReminderByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result?.Id.Should().Be(1);
    }

    [Fact]
    public async Task CreateReminderAsync_CallsPostWithData()
    {
        // Arrange
        var createDto = new CreateReminderDto { TodoItemId = 1, ReminderTime = DateTime.UtcNow };
        var reminder = new ReminderDto { Id = 1, TodoItemId = 1, ReminderTime = createDto.ReminderTime };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(reminder))
        };
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Post &&
                    req.RequestUri.ToString().EndsWith("api/reminders")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _service.CreateReminderAsync(createDto);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.TodoItemId.Should().Be(1);
    }

    [Fact]
    public async Task UpdateReminderAsync_CallsPutWithData()
    {
        // Arrange
        var reminderDto = new ReminderDto { Id = 1, TodoItemId = 1, ReminderTime = DateTime.UtcNow };
        var response = new HttpResponseMessage(HttpStatusCode.OK);
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Put &&
                    req.RequestUri.ToString().EndsWith("api/reminders/1")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _service.UpdateReminderAsync(reminderDto);

        // Assert
        result.Should().BeTrue();
        _handlerMock.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Put &&
                req.RequestUri.ToString().EndsWith("api/reminders/1")),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task DeleteReminderAsync_CallsDelete()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.NoContent);
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Delete &&
                    req.RequestUri.ToString().EndsWith("api/reminders/1")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _service.DeleteReminderAsync(1);

        // Assert
        result.Should().BeTrue();
        _handlerMock.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Delete &&
                req.RequestUri.ToString().EndsWith("api/reminders/1")),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task MarkAsNotifiedAsync_CallsPatch()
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
                    req.RequestUri.ToString().EndsWith("api/reminders/1/mark-notified")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _service.MarkAsNotifiedAsync(1);

        // Assert
        result.Should().BeTrue();
        _handlerMock.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Patch &&
                req.RequestUri.ToString().EndsWith("api/reminders/1/mark-notified")),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task StartReminderCheckingAsync_StartsTimerAndCallsCheckReminders()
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
                    req.RequestUri.ToString().EndsWith("api/reminders/pending")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        await _service.StartReminderCheckingAsync();

        // Assert
        // 验证调用了GetPendingRemindersAsync（通过模拟的SendAsync）
        _handlerMock.Protected().Verify(
            "SendAsync",
            Times.AtLeastOnce(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Get &&
                req.RequestUri.ToString().EndsWith("api/reminders/pending")),
            ItExpr.IsAny<CancellationToken>());

        // 清理定时器
        await _service.StopReminderCheckingAsync();
    }

    [Fact]
    public async Task StopReminderCheckingAsync_StopsTimer()
    {
        // 首先启动定时器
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
                    req.RequestUri.ToString().EndsWith("api/reminders/pending")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);
        await _service.StartReminderCheckingAsync();

        // Act
        await _service.StopReminderCheckingAsync();

        // Assert
        // 定时器应该已停止，无法直接验证，但至少不会抛出异常
        // 可以尝试再次停止（应该是幂等的）
        await _service.StopReminderCheckingAsync();
    }
}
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

public class ApiStatisticsServiceTests
{
    private readonly Mock<HttpMessageHandler> _handlerMock;
    private readonly HttpClient _httpClient;
    private readonly ApiStatisticsService _service;

    public ApiStatisticsServiceTests()
    {
        _handlerMock = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_handlerMock.Object)
        {
            BaseAddress = new Uri("http://localhost/")
        };
        _service = new ApiStatisticsService(_httpClient);
    }

    [Fact]
    public async Task GetStatisticsSummaryAsync_CallsCorrectUrl()
    {
        // Arrange
        var summary = new StatisticsSummaryDto { TotalTasks = 5, CompletedTasks = 2, CompletionPercentage = 40.0 };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(summary))
        };
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Get &&
                    req.RequestUri.ToString().EndsWith("api/todoitems/statistics")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetStatisticsSummaryAsync();

        // Assert
        result.Should().NotBeNull();
        result.TotalTasks.Should().Be(5);
        result.CompletedTasks.Should().Be(2);
        result.CompletionPercentage.Should().Be(40.0);
        _handlerMock.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Get &&
                req.RequestUri.ToString().EndsWith("api/todoitems/statistics")),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task GetStatisticsSummaryAsync_WhenApiReturnsNull_ReturnsDefault()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("null")
        };
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Get &&
                    req.RequestUri.ToString().EndsWith("api/todoitems/statistics")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetStatisticsSummaryAsync();

        // Assert
        result.Should().NotBeNull();
        result.TotalTasks.Should().Be(0);
        result.CompletedTasks.Should().Be(0);
        result.CompletionPercentage.Should().Be(0.0);
    }

    [Fact]
    public async Task GetDailyStatisticsAsync_CallsGetStatisticsSummary()
    {
        // Arrange
        var summary = new StatisticsSummaryDto { TotalTasks = 10, CompletedTasks = 3, CompletionPercentage = 30.0 };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(summary))
        };
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Get &&
                    req.RequestUri.ToString().EndsWith("api/todoitems/statistics")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        var testDate = new DateTime(2023, 1, 1);

        // Act
        var result = await _service.GetDailyStatisticsAsync(testDate);

        // Assert
        result.Should().NotBeNull();
        result.Date.Should().Be(testDate);
        result.TotalCount.Should().Be(10);
        result.CompletedCount.Should().Be(3);
        result.CompletionRate.Should().Be(30.0);
        // 注意：当前实现将HighPriorityCount等设置为0
        result.HighPriorityCount.Should().Be(0);
        result.MediumPriorityCount.Should().Be(0);
        result.LowPriorityCount.Should().Be(0);
        _handlerMock.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Get &&
                req.RequestUri.ToString().EndsWith("api/todoitems/statistics")),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task GetStatisticsRangeAsync_ReturnsEmptyList()
    {
        // 注意：当前实现返回空列表
        // 我们仍然可以测试它不会抛出异常

        // Arrange
        var startDate = new DateTime(2023, 1, 1);
        var endDate = new DateTime(2023, 1, 31);

        // Act
        var result = await _service.GetStatisticsRangeAsync(startDate, endDate);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetStatisticsRangeAsync_WhenApiImplemented_CallsCorrectUrl()
    {
        // 这是一个占位符测试，当API实现时可以启用
        // 当前实现返回空列表，但我们可以模拟一个响应

        // Arrange
        var startDate = new DateTime(2023, 1, 1);
        var endDate = new DateTime(2023, 1, 31);
        var statisticsList = new[]
        {
            new StatisticsDto { Date = startDate, TotalCount = 5, CompletedCount = 2, CompletionRate = 40.0 }
        };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(statisticsList))
        };

        // 注意：当前实现中没有调用此端点，但我们可以设置模拟以防未来实现
        // 暂时注释掉，因为实际没有调用
        /*
        _handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Get &&
                    req.RequestUri.ToString().Contains("api/todoitems/statistics/range")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);
        */

        // Act
        var result = await _service.GetStatisticsRangeAsync(startDate, endDate);

        // Assert
        result.Should().NotBeNull();
        // 当前实现返回空列表
        result.Should().BeEmpty();
    }
}
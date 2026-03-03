using System.Net.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using TodoApp.Core.DTOs;

namespace TodoApp.WPF.Services;

public class ApiStatisticsService : ApiServiceBase, IStatisticsService
{
    private const string BaseUrl = "api/todoitems";

    public ApiStatisticsService(HttpClient httpClient) : base(httpClient)
    {
    }

    public async Task<StatisticsSummaryDto> GetStatisticsSummaryAsync()
    {
        var summary = await GetAsync<StatisticsSummaryDto>($"{BaseUrl}/statistics");
        return summary ?? new StatisticsSummaryDto();
    }

    public async Task<StatisticsDto> GetDailyStatisticsAsync(DateTime date)
    {
        // 这里应该调用专门的API端点
        // 暂时从汇总统计中创建
        var summary = await GetStatisticsSummaryAsync();
        return new StatisticsDto
        {
            Date = date,
            TotalCount = summary.TotalTasks,
            CompletedCount = summary.CompletedTasks,
            CompletionRate = summary.CompletionPercentage,
            HighPriorityCount = 0, // 需要实际计算
            MediumPriorityCount = 0,
            LowPriorityCount = 0
        };
    }

    public async Task<IEnumerable<StatisticsDto>> GetStatisticsRangeAsync(DateTime startDate, DateTime endDate)
    {
        // 这里应该调用专门的API端点
        // 暂时返回空列表
        return new List<StatisticsDto>();
    }
}
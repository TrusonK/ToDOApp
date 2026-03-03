using System.Threading.Tasks;
using TodoApp.Core.DTOs;

namespace TodoApp.WPF.Services;

public interface IStatisticsService
{
    Task<StatisticsSummaryDto> GetStatisticsSummaryAsync();
    Task<StatisticsDto> GetDailyStatisticsAsync(DateTime date);
    Task<IEnumerable<StatisticsDto>> GetStatisticsRangeAsync(DateTime startDate, DateTime endDate);
}
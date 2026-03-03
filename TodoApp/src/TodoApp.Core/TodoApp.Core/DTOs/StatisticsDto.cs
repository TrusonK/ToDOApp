using System;

namespace TodoApp.Core.DTOs;

public class StatisticsDto
{
    public DateTime Date { get; set; }
    public int TotalCount { get; set; }
    public int CompletedCount { get; set; }
    public double CompletionRate { get; set; }
    public int HighPriorityCount { get; set; }
    public int MediumPriorityCount { get; set; }
    public int LowPriorityCount { get; set; }
}

public class StatisticsSummaryDto
{
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int PendingTasks { get; set; }
    public double CompletionPercentage { get; set; }
    public int OverdueTasks { get; set; }
    public Dictionary<string, int> TasksByCategory { get; set; } = new Dictionary<string, int>();
}
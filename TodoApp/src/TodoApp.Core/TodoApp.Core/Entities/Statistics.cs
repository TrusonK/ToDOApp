using System;

namespace TodoApp.Core.Entities;

public class Statistics
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow.Date;
    public int TotalCount { get; set; }
    public int CompletedCount { get; set; }
    public double CompletionRate => TotalCount > 0 ? (double)CompletedCount / TotalCount * 100 : 0;
}
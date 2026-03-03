using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
using OxyPlot.Wpf;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using TodoApp.Core.DTOs;
using TodoApp.WPF.Services;

namespace TodoApp.WPF.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ITodoService _todoService;
    private readonly IReminderService _reminderService;
    private readonly IStatisticsService _statisticsService;

    [ObservableProperty]
    private ObservableCollection<TodoItemViewModel> todoItems = new();

    [ObservableProperty]
    private TodoItemViewModel? selectedTodoItem;

    [ObservableProperty]
    private ObservableCollection<ReminderViewModel> reminders = new();

    [ObservableProperty]
    private ReminderViewModel? selectedReminder;

    [ObservableProperty]
    private StatisticsSummaryDto? statisticsSummary;

    [ObservableProperty]
    private ObservableCollection<ChartData> completionChartData = new();

    [ObservableProperty]
    private ObservableCollection<ChartData> priorityChartData = new();

    [ObservableProperty]
    private ObservableCollection<ChartData> categoryChartData = new();

    [ObservableProperty]
    private ObservableCollection<Series> completionSeries = new();

    [ObservableProperty]
    private ObservableCollection<Series> prioritySeries = new();

    [ObservableProperty]
    private ObservableCollection<Series> categorySeries = new();

    [ObservableProperty]
    private OxyPlot.Axes.Axis[] categoryXAxis = Array.Empty<Axis>();

    [ObservableProperty]
    private OxyPlot.Axes.Axis[] categoryYAxis = Array.Empty<Axis>();

    [ObservableProperty]
    private PlotModel? completionPlotModel;

    [ObservableProperty]
    private PlotModel? priorityPlotModel;

    [ObservableProperty]
    private PlotModel? categoryPlotModel;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string statusMessage = "就绪";

    public MainViewModel(
        ITodoService todoService,
        IReminderService reminderService,
        IStatisticsService statisticsService)
    {
        _todoService = todoService;
        _reminderService = reminderService;
        _statisticsService = statisticsService;

        // 初始化命令
        LoadDataCommand = new AsyncRelayCommand(LoadDataAsync);
        AddTodoCommand = new AsyncRelayCommand(AddTodoAsync);
        EditTodoCommand = new AsyncRelayCommand<TodoItemViewModel>(EditTodoAsync);
        DeleteTodoCommand = new AsyncRelayCommand<TodoItemViewModel>(DeleteTodoAsync);
        MarkCompleteCommand = new AsyncRelayCommand<TodoItemViewModel>(MarkCompleteAsync);
        RefreshCommand = new AsyncRelayCommand(RefreshAsync);
        AddReminderCommand = new AsyncRelayCommand(AddReminderAsync);
        DeleteReminderCommand = new AsyncRelayCommand<ReminderViewModel>(DeleteReminderAsync);
        RefreshRemindersCommand = new AsyncRelayCommand(RefreshRemindersAsync);
    }

    public IAsyncRelayCommand LoadDataCommand { get; }
    public IAsyncRelayCommand AddTodoCommand { get; }
    public IAsyncRelayCommand<TodoItemViewModel> EditTodoCommand { get; }
    public IAsyncRelayCommand<TodoItemViewModel> DeleteTodoCommand { get; }
    public IAsyncRelayCommand<TodoItemViewModel> MarkCompleteCommand { get; }
    public IAsyncRelayCommand RefreshCommand { get; }
    public IAsyncRelayCommand AddReminderCommand { get; }
    public IAsyncRelayCommand<ReminderViewModel> DeleteReminderCommand { get; }
    public IAsyncRelayCommand RefreshRemindersCommand { get; }

    private async Task LoadDataAsync()
    {
        try
        {
            IsLoading = true;
            StatusMessage = "正在加载数据...";

            // 加载待办事项
            var todoItems = await _todoService.GetTodoItemsAsync();
            TodoItems.Clear();
            foreach (var item in todoItems)
            {
                TodoItems.Add(new TodoItemViewModel(item));
            }

            // 加载提醒
            await LoadRemindersAsync();

            // 加载统计信息
            StatisticsSummary = await _statisticsService.GetStatisticsSummaryAsync();

            // 生成图表数据
            GenerateChartData();

            // 启动提醒检查
            await _reminderService.StartReminderCheckingAsync();

            StatusMessage = $"已加载 {TodoItems.Count} 个待办事项和 {Reminders.Count} 个提醒";
        }
        catch (Exception ex)
        {
            StatusMessage = $"加载失败: {ex.Message}";
            // 在实际应用中应该记录日志
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task LoadRemindersAsync()
    {
        try
        {
            // 加载提醒
            var reminderDtos = await _reminderService.GetRemindersAsync();

            // 创建待办事项ID到标题的映射
            var todoItemTitleMap = new Dictionary<int, string>();
            foreach (var todoItem in TodoItems)
            {
                todoItemTitleMap[todoItem.Id] = todoItem.Title;
            }

            // 更新提醒集合
            Reminders.Clear();
            foreach (var reminderDto in reminderDtos)
            {
                string? title = null;
                if (todoItemTitleMap.TryGetValue(reminderDto.TodoItemId, out var todoTitle))
                {
                    title = todoTitle;
                }
                Reminders.Add(new ReminderViewModel(reminderDto, title));
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"加载提醒失败: {ex.Message}";
        }
    }

    private async Task AddTodoAsync()
    {
        try
        {
            // 创建新的待办事项视图模型
            var newTodo = new TodoItemViewModel();

            // 创建并显示对话框
            var dialog = new Views.AddTodoDialog(newTodo);
            var mainWindow = Application.Current.MainWindow;
            dialog.Owner = mainWindow;

            if (dialog.ShowDialog() == true)
            {
                IsLoading = true;
                StatusMessage = "正在创建待办事项...";

                // 调用API创建待办事项
                var createdTodo = await _todoService.CreateTodoItemAsync(newTodo.ToCreateDto());

                // 添加到列表
                TodoItems.Add(new TodoItemViewModel(createdTodo));
                StatusMessage = $"已添加: {createdTodo.Title}";

                // 刷新统计
                await RefreshStatisticsAsync();
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"添加失败: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task EditTodoAsync(TodoItemViewModel? todoItem)
    {
        if (todoItem == null) return;

        try
        {
            // 创建副本进行编辑
            var todoToEdit = new TodoItemViewModel(todoItem.ToDto());

            // 创建并显示编辑对话框
            var dialog = new Views.AddTodoDialog(todoToEdit);
            dialog.Title = "编辑待办事项";
            var mainWindow = Application.Current.MainWindow;
            dialog.Owner = mainWindow;

            if (dialog.ShowDialog() == true)
            {
                IsLoading = true;
                StatusMessage = $"正在更新: {todoToEdit.Title}";

                // 调用API更新待办事项
                var updatedTodo = await _todoService.UpdateTodoItemAsync(todoItem.Id, todoToEdit.ToUpdateDto());

                // 更新列表中的项
                var index = TodoItems.IndexOf(todoItem);
                if (index >= 0)
                {
                    TodoItems[index] = new TodoItemViewModel(updatedTodo);
                }

                StatusMessage = $"已更新: {updatedTodo.Title}";
                await RefreshStatisticsAsync();
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"编辑失败: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task DeleteTodoAsync(TodoItemViewModel? todoItem)
    {
        if (todoItem == null) return;

        // 这里应该显示确认对话框
        try
        {
            IsLoading = true;
            StatusMessage = $"正在删除: {todoItem.Title}";

            var success = await _todoService.DeleteTodoItemAsync(todoItem.Id);
            if (success)
            {
                TodoItems.Remove(todoItem);
                StatusMessage = "删除成功";
                await RefreshStatisticsAsync();
            }
            else
            {
                StatusMessage = "删除失败";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"删除失败: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task MarkCompleteAsync(TodoItemViewModel? todoItem)
    {
        if (todoItem == null) return;

        try
        {
            todoItem.IsCompleted = !todoItem.IsCompleted;
            var success = await _todoService.ToggleCompletionAsync(todoItem.Id);
            if (success)
            {
                StatusMessage = $"已标记为 {(todoItem.IsCompleted ? "完成" : "未完成")}";
                await RefreshStatisticsAsync();
            }
            else
            {
                todoItem.IsCompleted = !todoItem.IsCompleted; // 恢复状态
                StatusMessage = "操作失败";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"操作失败: {ex.Message}";
        }
    }

    private async Task RefreshAsync()
    {
        await LoadDataAsync();
    }

    private void GenerateChartData()
    {
        try
        {
            // 清空现有图表数据
            CompletionChartData.Clear();
            PriorityChartData.Clear();
            CategoryChartData.Clear();
            CompletionSeries.Clear();
            PrioritySeries.Clear();
            CategorySeries.Clear();

            if (StatisticsSummary == null || TodoItems.Count == 0)
                return;

            // 1. 完成情况图表数据
            CompletionChartData.Add(new ChartData("已完成", StatisticsSummary.CompletedTasks, "#28A745"));
            CompletionChartData.Add(new ChartData("进行中", StatisticsSummary.PendingTasks, "#FFC107"));
            CompletionChartData.Add(new ChartData("已逾期", StatisticsSummary.OverdueTasks, "#DC3545"));

            // 创建完成情况饼图
            var completionPlot = new PlotModel { Title = "完成情况" };
            completionPlot.PlotAreaBackground = OxyColors.White;
            completionPlot.TextColor = OxyColors.Black;
            var completionPieSeries = new PieSeries
            {
                Stroke = OxyColors.Black,
                StrokeThickness = 1
            };
            foreach (var item in CompletionChartData)
            {
                completionPieSeries.Slices.Add(new PieSlice(item.Label, item.Value)
                {
                    Fill = OxyColor.Parse(item.Color)
                });
            }
            completionPlot.Series.Add(completionPieSeries);
            CompletionPlotModel = completionPlot;

            // 2. 优先级分布图表数据
            // 统计不同优先级的任务数量
            var priorityCounts = new Dictionary<int, int>
            {
                { 1, 0 }, // 紧急
                { 2, 0 }, // 高
                { 3, 0 }, // 中
                { 4, 0 }, // 低
                { 5, 0 }  // 最低
            };

            foreach (var todoItem in TodoItems)
            {
                if (priorityCounts.ContainsKey(todoItem.Priority))
                {
                    priorityCounts[todoItem.Priority]++;
                }
            }

            PriorityChartData.Add(new ChartData("紧急", priorityCounts[1], "#DC3545"));
            PriorityChartData.Add(new ChartData("高", priorityCounts[2], "#FD7E14"));
            PriorityChartData.Add(new ChartData("中", priorityCounts[3], "#FFC107"));
            PriorityChartData.Add(new ChartData("低", priorityCounts[4], "#0DCAF0"));
            PriorityChartData.Add(new ChartData("最低", priorityCounts[5], "#6C757D"));

            // 创建优先级饼图
            var priorityPlot = new PlotModel { Title = "优先级分布" };
            priorityPlot.PlotAreaBackground = OxyColors.White;
            priorityPlot.TextColor = OxyColors.Black;
            var priorityPieSeries = new PieSeries
            {
                Stroke = OxyColors.Black,
                StrokeThickness = 1
            };
            foreach (var item in PriorityChartData)
            {
                priorityPieSeries.Slices.Add(new PieSlice(item.Label, item.Value)
                {
                    Fill = OxyColor.Parse(item.Color)
                });
            }
            priorityPlot.Series.Add(priorityPieSeries);
            PriorityPlotModel = priorityPlot;

            // 3. 分类分布图表数据
            // 统计不同分类的任务数量
            var categoryCounts = new Dictionary<string, int>();
            foreach (var todoItem in TodoItems)
            {
                var category = string.IsNullOrWhiteSpace(todoItem.Category) ? "未分类" : todoItem.Category;
                if (categoryCounts.ContainsKey(category))
                {
                    categoryCounts[category]++;
                }
                else
                {
                    categoryCounts[category] = 1;
                }
            }

            // 如果没有分类数据，创建一个默认条目
            if (categoryCounts.Count == 0)
            {
                categoryCounts["无分类"] = 1;
            }

            // 使用不同颜色
            var categoryColors = new[]
            {
                "#0078D4", "#28A745", "#FFC107", "#DC3545", "#6F42C1",
                "#20C997", "#E83E8C", "#6C757D", "#17A2B8", "#343A40"
            };

            int colorIndex = 0;
            foreach (var category in categoryCounts)
            {
                var color = categoryColors[colorIndex % categoryColors.Length];
                CategoryChartData.Add(new ChartData(category.Key, category.Value, color));
                colorIndex++;
            }

            // 创建分类柱状图
            var categoryPlot = new PlotModel { Title = "分类分布" };
            categoryPlot.PlotAreaBackground = OxyColors.White;
            categoryPlot.TextColor = OxyColors.Black;
            var categorySeries = new BarSeries
            {
                StrokeColor = OxyColors.Black,
                StrokeThickness = 1
            };
            for (int i = 0; i < CategoryChartData.Count; i++)
            {
                var item = CategoryChartData[i];
                categorySeries.Items.Add(new BarItem(item.Value, i) { Color = OxyColor.Parse(item.Color) });
            }
            categoryPlot.Series.Add(categorySeries);

            // 设置X轴类别标签
            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                ItemsSource = CategoryChartData.Select(c => c.Label).ToList(),
                TextColor = OxyColors.Black,
                AxislineColor = OxyColors.Black,
                TicklineColor = OxyColors.Black
            };
            categoryPlot.Axes.Add(categoryAxis);

            // 设置Y轴
            var valueAxis = new LinearAxis
            {
                Position = AxisPosition.Left,
                MinimumPadding = 0,
                MaximumPadding = 0.06,
                AbsoluteMinimum = 0,
                TextColor = OxyColors.Black,
                AxislineColor = OxyColors.Black,
                TicklineColor = OxyColors.Black,
                MajorGridlineColor = OxyColors.LightGray,
                MinorGridlineColor = OxyColors.LightGray
            };
            categoryPlot.Axes.Add(valueAxis);

            CategoryPlotModel = categoryPlot;
        }
        catch (Exception ex)
        {
            StatusMessage = $"生成图表数据失败: {ex.Message}";
        }
    }

    private async Task RefreshStatisticsAsync()
    {
        try
        {
            StatisticsSummary = await _statisticsService.GetStatisticsSummaryAsync();
            GenerateChartData();
        }
        catch (Exception ex)
        {
            StatusMessage = $"更新统计失败: {ex.Message}";
        }
    }

    private async Task AddReminderAsync()
    {
        try
        {
            if (SelectedTodoItem == null)
            {
                StatusMessage = "请先选择一个待办事项";
                return;
            }

            // 创建新的提醒视图模型
            var newReminder = new ReminderViewModel
            {
                TodoItemId = SelectedTodoItem.Id,
                ReminderTime = DateTime.Now.AddDays(1), // 默认明天
                TodoItemTitle = SelectedTodoItem.Title
            };

            // 创建并显示添加提醒对话框
            // 这里应该创建一个专门的添加提醒对话框
            // 暂时使用简单实现
            StatusMessage = "添加提醒功能待实现 - 请稍后查看完整实现";

            // TODO: 实现添加提醒对话框
            // 示例代码:
            // var dialog = new AddReminderDialog(newReminder);
            // if (dialog.ShowDialog() == true)
            // {
            //     await _reminderService.CreateReminderAsync(newReminder.ToCreateDto());
            //     await LoadRemindersAsync();
            //     StatusMessage = "提醒添加成功";
            // }
        }
        catch (Exception ex)
        {
            StatusMessage = $"添加提醒失败: {ex.Message}";
        }
    }

    private async Task DeleteReminderAsync(ReminderViewModel? reminder)
    {
        if (reminder == null) return;

        try
        {
            IsLoading = true;
            StatusMessage = $"正在删除提醒...";

            var success = await _reminderService.DeleteReminderAsync(reminder.Id);
            if (success)
            {
                Reminders.Remove(reminder);
                StatusMessage = "提醒删除成功";
            }
            else
            {
                StatusMessage = "提醒删除失败";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"删除提醒失败: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task RefreshRemindersAsync()
    {
        await LoadRemindersAsync();
        StatusMessage = "提醒已刷新";
    }
}
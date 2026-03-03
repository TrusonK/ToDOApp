using System.Net.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using TodoApp.Core.DTOs;

namespace TodoApp.WPF.Services;

public class ApiTodoService : ApiServiceBase, ITodoService
{
    private const string BaseUrl = "api/todoitems";

    public ApiTodoService(HttpClient httpClient) : base(httpClient)
    {
    }

    public async Task<IEnumerable<TodoItemDto>> GetTodoItemsAsync()
    {
        var items = await GetAsync<List<TodoItemDto>>(BaseUrl);
        return items ?? new List<TodoItemDto>();
    }

    public async Task<TodoItemDto?> GetTodoItemByIdAsync(int id)
    {
        return await GetAsync<TodoItemDto>($"{BaseUrl}/{id}");
    }

    public async Task<TodoItemDto> CreateTodoItemAsync(CreateTodoItemDto createDto)
    {
        var result = await PostAsync<TodoItemDto>(BaseUrl, createDto);
        return result ?? throw new InvalidOperationException("创建待办事项失败");
    }

    public async Task<TodoItemDto> UpdateTodoItemAsync(int id, UpdateTodoItemDto updateDto)
    {
        var success = await PutAsync($"{BaseUrl}/{id}", updateDto);
        if (!success)
        {
            throw new InvalidOperationException("更新待办事项失败");
        }

        return await GetTodoItemByIdAsync(id) ?? throw new InvalidOperationException("获取更新后的待办事项失败");
    }

    public async Task<bool> DeleteTodoItemAsync(int id)
    {
        return await DeleteAsync($"{BaseUrl}/{id}");
    }

    public async Task<bool> ToggleCompletionAsync(int id)
    {
        var result = await PatchAsync<object>($"{BaseUrl}/{id}/complete", new { });
        return result != null;
    }

    public async Task<IEnumerable<TodoItemDto>> GetTodoItemsByCategoryAsync(string category)
    {
        var items = await GetAsync<List<TodoItemDto>>($"{BaseUrl}/category/{Uri.EscapeDataString(category)}");
        return items ?? new List<TodoItemDto>();
    }

    public async Task<IEnumerable<TodoItemDto>> GetTodoItemsByPriorityAsync(int priority)
    {
        var allItems = await GetTodoItemsAsync();
        return allItems.Where(item => item.Priority == priority);
    }

    public async Task<IEnumerable<TodoItemDto>> GetOverdueTodoItemsAsync()
    {
        var allItems = await GetTodoItemsAsync();
        var now = DateTime.UtcNow;
        return allItems.Where(item => item.DueDate.HasValue && item.DueDate < now && !item.IsCompleted);
    }
}
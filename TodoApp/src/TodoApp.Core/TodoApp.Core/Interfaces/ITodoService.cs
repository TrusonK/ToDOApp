using System.Collections.Generic;
using System.Threading.Tasks;
using TodoApp.Core.DTOs;

namespace TodoApp.Core.Interfaces;

public interface ITodoService
{
    Task<IEnumerable<TodoItemDto>> GetTodoItemsAsync();
    Task<TodoItemDto?> GetTodoItemByIdAsync(int id);
    Task<TodoItemDto> CreateTodoItemAsync(CreateTodoItemDto createDto);
    Task<TodoItemDto> UpdateTodoItemAsync(int id, UpdateTodoItemDto updateDto);
    Task<bool> DeleteTodoItemAsync(int id);
    Task<bool> ToggleCompletionAsync(int id);
    Task<IEnumerable<TodoItemDto>> GetTodoItemsByCategoryAsync(string category);
    Task<IEnumerable<TodoItemDto>> GetTodoItemsByPriorityAsync(int priority);
    Task<IEnumerable<TodoItemDto>> GetOverdueTodoItemsAsync();
}
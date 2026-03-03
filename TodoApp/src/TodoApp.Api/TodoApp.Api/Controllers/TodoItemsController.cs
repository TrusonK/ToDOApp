using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Data;
using TodoApp.Core.DTOs;
using TodoApp.Core.Entities;

namespace TodoApp.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TodoItemsController : ControllerBase
{
    private readonly TodoDbContext _context;
    private readonly ILogger<TodoItemsController> _logger;

    public TodoItemsController(TodoDbContext context, ILogger<TodoItemsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: api/TodoItems
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoItemDto>>> GetTodoItems()
    {
        try
        {
            var todoItems = await _context.TodoItems
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => MapToDto(t))
                .ToListAsync();

            return Ok(todoItems);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取待办事项列表时发生错误");
            return StatusCode(500, "服务器内部错误");
        }
    }

    // GET: api/TodoItems/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TodoItemDto>> GetTodoItem(int id)
    {
        try
        {
            var todoItem = await _context.TodoItems.FindAsync(id);

            if (todoItem == null)
            {
                return NotFound();
            }

            return MapToDto(todoItem);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取待办事项时发生错误，ID: {Id}", id);
            return StatusCode(500, "服务器内部错误");
        }
    }

    // POST: api/TodoItems
    [HttpPost]
    public async Task<ActionResult<TodoItemDto>> PostTodoItem(CreateTodoItemDto createDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var todoItem = new TodoItem
            {
                Title = createDto.Title,
                Description = createDto.Description,
                DueDate = createDto.DueDate,
                Priority = createDto.Priority,
                Category = createDto.Category,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.TodoItems.Add(todoItem);
            await _context.SaveChangesAsync();

            var todoItemDto = MapToDto(todoItem);
            return CreatedAtAction(nameof(GetTodoItem), new { id = todoItem.Id }, todoItemDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建待办事项时发生错误");
            return StatusCode(500, "服务器内部错误");
        }
    }

    // PUT: api/TodoItems/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTodoItem(int id, UpdateTodoItemDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var todoItem = await _context.TodoItems.FindAsync(id);
            if (todoItem == null)
            {
                return NotFound();
            }

            todoItem.Title = updateDto.Title;
            todoItem.Description = updateDto.Description;
            todoItem.DueDate = updateDto.DueDate;
            todoItem.Priority = updateDto.Priority;
            todoItem.IsCompleted = updateDto.IsCompleted;
            todoItem.Category = updateDto.Category;
            todoItem.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TodoItemExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新待办事项时发生错误，ID: {Id}", id);
            return StatusCode(500, "服务器内部错误");
        }
    }

    // DELETE: api/TodoItems/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTodoItem(int id)
    {
        try
        {
            var todoItem = await _context.TodoItems.FindAsync(id);
            if (todoItem == null)
            {
                return NotFound();
            }

            _context.TodoItems.Remove(todoItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除待办事项时发生错误，ID: {Id}", id);
            return StatusCode(500, "服务器内部错误");
        }
    }

    // PATCH: api/TodoItems/5/complete
    [HttpPatch("{id}/complete")]
    public async Task<IActionResult> ToggleComplete(int id)
    {
        try
        {
            var todoItem = await _context.TodoItems.FindAsync(id);
            if (todoItem == null)
            {
                return NotFound();
            }

            todoItem.IsCompleted = !todoItem.IsCompleted;
            todoItem.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Ok(new { id = todoItem.Id, isCompleted = todoItem.IsCompleted });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "切换待办事项完成状态时发生错误，ID: {Id}", id);
            return StatusCode(500, "服务器内部错误");
        }
    }

    // GET: api/TodoItems/statistics
    [HttpGet("statistics")]
    public async Task<ActionResult<StatisticsSummaryDto>> GetStatistics()
    {
        try
        {
            var totalCount = await _context.TodoItems.CountAsync();
            var completedCount = await _context.TodoItems.CountAsync(t => t.IsCompleted);
            var pendingCount = totalCount - completedCount;

            var overdueCount = await _context.TodoItems
                .CountAsync(t => t.DueDate.HasValue && t.DueDate < DateTime.UtcNow && !t.IsCompleted);

            var tasksByCategory = await _context.TodoItems
                .GroupBy(t => t.Category)
                .Select(g => new { Category = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Category, x => x.Count);

            var summary = new StatisticsSummaryDto
            {
                TotalTasks = totalCount,
                CompletedTasks = completedCount,
                PendingTasks = pendingCount,
                CompletionPercentage = totalCount > 0 ? (double)completedCount / totalCount * 100 : 0,
                OverdueTasks = overdueCount,
                TasksByCategory = tasksByCategory
            };

            return Ok(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取统计信息时发生错误");
            return StatusCode(500, "服务器内部错误");
        }
    }

    // GET: api/TodoItems/category/{category}
    [HttpGet("category/{category}")]
    public async Task<ActionResult<IEnumerable<TodoItemDto>>> GetByCategory(string category)
    {
        try
        {
            var todoItems = await _context.TodoItems
                .Where(t => t.Category == category)
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => MapToDto(t))
                .ToListAsync();

            return Ok(todoItems);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "按分类获取待办事项时发生错误，分类: {Category}", category);
            return StatusCode(500, "服务器内部错误");
        }
    }

    private bool TodoItemExists(int id)
    {
        return _context.TodoItems.Any(e => e.Id == id);
    }

    private static TodoItemDto MapToDto(TodoItem todoItem)
    {
        return new TodoItemDto
        {
            Id = todoItem.Id,
            Title = todoItem.Title,
            Description = todoItem.Description,
            DueDate = todoItem.DueDate,
            Priority = todoItem.Priority,
            IsCompleted = todoItem.IsCompleted,
            Category = todoItem.Category,
            CreatedAt = todoItem.CreatedAt,
            UpdatedAt = todoItem.UpdatedAt
        };
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Data;
using TodoApp.Core.DTOs;
using TodoApp.Core.Entities;

namespace TodoApp.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RemindersController : ControllerBase
{
    private readonly TodoDbContext _context;
    private readonly ILogger<RemindersController> _logger;

    public RemindersController(TodoDbContext context, ILogger<RemindersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: api/Reminders
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReminderDto>>> GetReminders()
    {
        try
        {
            var reminders = await _context.Reminders
                .Include(r => r.TodoItem)
                .OrderBy(r => r.ReminderTime)
                .Select(r => MapToDto(r))
                .ToListAsync();

            return Ok(reminders);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取提醒列表时发生错误");
            return StatusCode(500, "服务器内部错误");
        }
    }

    // GET: api/Reminders/pending
    [HttpGet("pending")]
    public async Task<ActionResult<IEnumerable<ReminderDto>>> GetPendingReminders()
    {
        try
        {
            var now = DateTime.UtcNow;
            var reminders = await _context.Reminders
                .Include(r => r.TodoItem)
                .Where(r => r.ReminderTime <= now && !r.IsNotified)
                .OrderBy(r => r.ReminderTime)
                .Select(r => MapToDto(r))
                .ToListAsync();

            return Ok(reminders);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取待处理提醒时发生错误");
            return StatusCode(500, "服务器内部错误");
        }
    }

    // GET: api/Reminders/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ReminderDto>> GetReminder(int id)
    {
        try
        {
            var reminder = await _context.Reminders
                .Include(r => r.TodoItem)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reminder == null)
            {
                return NotFound();
            }

            return MapToDto(reminder);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取提醒时发生错误，ID: {Id}", id);
            return StatusCode(500, "服务器内部错误");
        }
    }

    // POST: api/Reminders
    [HttpPost]
    public async Task<ActionResult<ReminderDto>> PostReminder(CreateReminderDto createDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // 验证TodoItem是否存在
            var todoItem = await _context.TodoItems.FindAsync(createDto.TodoItemId);
            if (todoItem == null)
            {
                return BadRequest("指定的待办事项不存在");
            }

            var reminder = new Reminder
            {
                TodoItemId = createDto.TodoItemId,
                ReminderTime = createDto.ReminderTime,
                NotificationType = createDto.NotificationType,
                IsNotified = false
            };

            _context.Reminders.Add(reminder);
            await _context.SaveChangesAsync();

            await _context.Entry(reminder)
                .Reference(r => r.TodoItem)
                .LoadAsync();

            var reminderDto = MapToDto(reminder);
            return CreatedAtAction(nameof(GetReminder), new { id = reminder.Id }, reminderDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建提醒时发生错误");
            return StatusCode(500, "服务器内部错误");
        }
    }

    // PUT: api/Reminders/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutReminder(int id, ReminderDto reminderDto)
    {
        try
        {
            if (id != reminderDto.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var reminder = await _context.Reminders.FindAsync(id);
            if (reminder == null)
            {
                return NotFound();
            }

            // 验证TodoItem是否存在（如果TodoItemId改变了）
            if (reminder.TodoItemId != reminderDto.TodoItemId)
            {
                var todoItem = await _context.TodoItems.FindAsync(reminderDto.TodoItemId);
                if (todoItem == null)
                {
                    return BadRequest("指定的待办事项不存在");
                }
            }

            reminder.TodoItemId = reminderDto.TodoItemId;
            reminder.ReminderTime = reminderDto.ReminderTime;
            reminder.IsNotified = reminderDto.IsNotified;
            reminder.NotificationType = reminderDto.NotificationType;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReminderExists(id))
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
            _logger.LogError(ex, "更新提醒时发生错误，ID: {Id}", id);
            return StatusCode(500, "服务器内部错误");
        }
    }

    // DELETE: api/Reminders/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReminder(int id)
    {
        try
        {
            var reminder = await _context.Reminders.FindAsync(id);
            if (reminder == null)
            {
                return NotFound();
            }

            _context.Reminders.Remove(reminder);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除提醒时发生错误，ID: {Id}", id);
            return StatusCode(500, "服务器内部错误");
        }
    }

    // PATCH: api/Reminders/5/mark-notified
    [HttpPatch("{id}/mark-notified")]
    public async Task<IActionResult> MarkAsNotified(int id)
    {
        try
        {
            var reminder = await _context.Reminders.FindAsync(id);
            if (reminder == null)
            {
                return NotFound();
            }

            reminder.IsNotified = true;
            await _context.SaveChangesAsync();

            return Ok(new { id = reminder.Id, isNotified = reminder.IsNotified });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "标记提醒为已通知时发生错误，ID: {Id}", id);
            return StatusCode(500, "服务器内部错误");
        }
    }

    private bool ReminderExists(int id)
    {
        return _context.Reminders.Any(e => e.Id == id);
    }

    private static ReminderDto MapToDto(Reminder reminder)
    {
        return new ReminderDto
        {
            Id = reminder.Id,
            TodoItemId = reminder.TodoItemId,
            ReminderTime = reminder.ReminderTime,
            IsNotified = reminder.IsNotified,
            NotificationType = reminder.NotificationType
        };
    }
}
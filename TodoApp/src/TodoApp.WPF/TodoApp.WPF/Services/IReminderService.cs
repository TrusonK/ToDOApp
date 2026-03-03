using System.Collections.Generic;
using System.Threading.Tasks;
using TodoApp.Core.DTOs;

namespace TodoApp.WPF.Services;

public interface IReminderService
{
    Task<IEnumerable<ReminderDto>> GetRemindersAsync();
    Task<IEnumerable<ReminderDto>> GetPendingRemindersAsync();
    Task<ReminderDto?> GetReminderByIdAsync(int id);
    Task<ReminderDto> CreateReminderAsync(CreateReminderDto createDto);
    Task<bool> UpdateReminderAsync(ReminderDto reminderDto);
    Task<bool> DeleteReminderAsync(int id);
    Task<bool> MarkAsNotifiedAsync(int id);
    Task StartReminderCheckingAsync();
    Task StopReminderCheckingAsync();
}
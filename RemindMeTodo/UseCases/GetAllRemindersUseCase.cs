using Microsoft.EntityFrameworkCore;
using RemindMeTodo.Models.Entities;
using RemindMeTodo.RemindMeTodoDbContext;

namespace RemindMeTodo.UseCases;

internal class GetAllRemindersUseCase(RemindMeTodoContext context)
{
    public async Task<List<Reminder>> ExecuteAsync()
    {
        try
        {
            return await context.Reminders.ToListAsync();
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to retrieve reminders: {ex.Message}", ex);
        }
    }
}

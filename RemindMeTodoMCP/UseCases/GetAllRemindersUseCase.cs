using Microsoft.AspNetCore.Mvc;
using RemindMeTodo.Models.Entities;
using RemindMeTodoMCP.Services;


namespace RemindMeTodoMCP.UseCases;

internal class GetAllRemindersUseCase([FromServices] RemindMeService remindMeService)
{
    public async Task<List<Reminder>?> ExecuteAsync()
    {
        try
        {
            var reminders = await remindMeService.GetAllRemindersAsync();

            return reminders?.ToList();
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to retrieve reminders: {ex.Message}", ex);
        }
    }
}

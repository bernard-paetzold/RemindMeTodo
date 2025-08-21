using Microsoft.AspNetCore.Mvc;
using RemindMeTodo.Models.Requests;
using RemindMeTodo.Models.Responses;
using RemindMeTodo.Services;

namespace RemindMeTodo.UseCases;
internal class AddReminderUseCase([FromServices] ReminderService reminderService)
{
    public async Task<AddReminderResponse> ExecuteAsync(AddReminderRequest request)
    {
        try
        {
            var reminder = await reminderService.AddReminderAsync(request);

            var response = new AddReminderResponse
            {
                Id = reminder.Id,
                Title = reminder.Title,
                Description = reminder.Description,
                DateTime = reminder.DateTime,
                Recurring = reminder.Recurring,
                Type = reminder.Type,
                WindowTitle = reminder.AppTrigger?.App?.WindowTitle,
                AppName = reminder.AppTrigger?.App?.Name,
                MinDurationSeconds = reminder.AppTrigger?.MinDurationSeconds
            };

            return response;
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to add reminder: {ex.Message}", ex);
        }
    }
}

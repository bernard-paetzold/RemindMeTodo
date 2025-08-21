using Microsoft.AspNetCore.Mvc;
using ModelContextProtocol.Server;
using RemindMeTodo.Models.Entities;
using RemindMeTodo.Models.Requests;
using RemindMeTodo.Models.Responses;
using RemindMeTodoMCP.UseCases;
using System.ComponentModel;

[McpServerToolType]
internal class ReminderTools([FromServices] AddReminderUseCase addReminderUseCase, [FromServices] GetAllRemindersUseCase getAllRemindersUseCase)
{
    [McpServerTool, Description("Adds a reminder for the user, taking in a title, description, and a date or time when the user should be reminded. It also takes in a type, such as if a user wants to add a todo item. As well as the option to include a app in which the user wants to be reminded, which would trigger the reminder when the user opens a specific app or webpage. If the user does not provide all the information needed, prompt them for it.")]
    internal async Task<AddReminderResponse?> AddReminder(AddReminderRequest request)
    {
        try
        {
            var reminderResult = await addReminderUseCase.ExecuteAsync(request);

            return reminderResult;
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to add reminder: {ex.Message}", ex);
        }

    }

    [McpServerTool, Description("Gets all the reminders a user currently has set.")]
    internal async Task<IEnumerable<Reminder>> GetAllReminders()
    {
        try
        {
            var reminders = await getAllRemindersUseCase.ExecuteAsync();

            if (reminders == null)
            {
                return [];
            }

            return reminders;
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to retrieve reminders: {ex.Message}", ex);
        }
    }
}
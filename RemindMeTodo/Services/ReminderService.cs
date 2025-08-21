using RemindMeTodo.Models.Entities;
using RemindMeTodo.Models.Requests;
using RemindMeTodo.RemindMeTodoDbContext;

namespace RemindMeTodo.Services;

public class ReminderService(RemindMeTodoContext context)
{
    public async Task<Reminder> AddReminderAsync(AddReminderRequest request)
    {
        try
        {
            var reminder = new Reminder
            {
                Title = request.Title,
                Description = request.Description,
                DateTime = request.DateTime,
                Recurring = false,
                Type = request.Type.ToString()
            };

            await context.Reminders.AddAsync(reminder);

            if (request.App != null)
            {
                var app = request.App;

                var appTrigger = new AppTrigger
                {
                    App = app
                };

                await context.Apps.AddAsync(app);

                reminder.AppTrigger = appTrigger;

                await context.AppTriggers.AddAsync(appTrigger);
            }

            await context.SaveChangesAsync();

            return reminder;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error adding reminder: {ex.Message}", ex);
        }
    }
}

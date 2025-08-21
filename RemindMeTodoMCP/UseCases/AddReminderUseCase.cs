using Microsoft.AspNetCore.Mvc;
using RemindMeTodo.Models.Requests;
using RemindMeTodo.Models.Responses;
using RemindMeTodoMCP.Services;

namespace RemindMeTodoMCP.UseCases;
internal class AddReminderUseCase([FromServices] RemindMeService remindMeService)
{
    public async Task<AddReminderResponse?> ExecuteAsync(AddReminderRequest request)
    {
        try
        {
            var response = await remindMeService.AddReminderAsync(request);

            return response;
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to add reminder: {ex.Message}", ex);
        }
    }
}

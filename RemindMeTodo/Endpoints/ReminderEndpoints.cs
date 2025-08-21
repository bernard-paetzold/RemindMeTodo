using Microsoft.AspNetCore.Mvc;
using RemindMeTodo.Models.Entities;
using RemindMeTodo.Models.Requests;
using RemindMeTodo.Models.Responses;
using RemindMeTodo.UseCases;

namespace RemindMeTodo.Endpoints;

public static class ReminderEndpoints
{
    public static IEndpointRouteBuilder AddReminderEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/reminders", AddReminderHandler)
            .WithName("AddReminder")
            .Accepts<AddReminderRequest>("application/json")
            .Produces<AddReminderResponse>()
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        endpoints.MapGet("/reminders", GetAllRemindersHandler)
            .WithName("GetAllReminders")
            .Produces<IEnumerable<Reminder>>()
            .Produces(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        endpoints.MapGet("/reminders/{reminderId}", GetReminderByIdHandler);

        return endpoints;
    }

    private static async Task GetReminderByIdHandler(HttpContext context, [FromRoute] int reminderId)
    {
        throw new NotImplementedException();
    }

    private static async Task<IResult> GetAllRemindersHandler(HttpContext context, [FromServices] GetAllRemindersUseCase getAllRemindersUseCase)
    {

        try
        {
            var reminders = await getAllRemindersUseCase.ExecuteAsync();

            if (reminders == null || !reminders.Any())
            {
                return Results.Ok(new List<Reminder>());
            }

            return Results.Ok(reminders);
        }
        catch (Exception ex)
        {
            return Results.Problem($"Failed to retrieve reminders: {ex.Message}", statusCode: StatusCodes.Status500InternalServerError);
        }
    }

    private static async Task<IResult> AddReminderHandler(HttpContext context, [FromBody] AddReminderRequest request, [FromServices] AddReminderUseCase addReminderUseCase)
    {
        try
        {
            var response = await addReminderUseCase.ExecuteAsync(request);

            if (response == null)
            {
                return Results.Problem("Failed to add reminder. Please check the request data.", statusCode: StatusCodes.Status400BadRequest);
            }

            return Results.Created($"/reminders/{response.Id}", response);
        }
        catch (Exception ex)
        {
            return Results.Problem($"Failed to add reminder: {ex.Message}", statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}


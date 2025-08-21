using RemindMeTodo.Endpoints;

namespace RemindMeTodo.Configuration;

public static class ApiConfiguration
{
    public static void RegisterEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.AddReminderEndpoints();
        endpoints.AddActivityWatchEndpoints();
    }
}

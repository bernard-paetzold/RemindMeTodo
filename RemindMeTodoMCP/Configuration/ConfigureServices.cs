using Microsoft.Extensions.DependencyInjection;
using RemindMeTodoMCP.Services;
using RemindMeTodoMCP.UseCases;

namespace RemindMeTodoMCP.Configuration;
public static class ConfigureServices
{
    public static IServiceCollection Configure(this IServiceCollection services)
    {
        services.AddHttpClient<RemindMeService>();
        services.AddScoped<AddReminderUseCase>();
        services.AddScoped<GetAllRemindersUseCase>();

        services.AddOptions<RemindMeServiceOptions>()
            .BindConfiguration(RemindMeServiceOptions.Section)
            .ValidateDataAnnotations();

        return services;
    }
}

using RemindMeTodo.Services;
using RemindMeTodo.Services.ActivityWatch;
using RemindMeTodo.UseCases;

namespace RemindMeTodo.Configuration;
internal static class ConfigureServices
{
    public static void Configure(this IServiceCollection services)
    {
        services.AddOptions<ActivityWatchOptions>()
            .BindConfiguration(ActivityWatchOptions.Section)
            .ValidateDataAnnotations();

        services.AddHttpClient<ActivityWatchService>();

        services.AddScoped<ReminderService>();
        services.AddScoped<AddReminderUseCase>();
        services.AddScoped<GetAllRemindersUseCase>();
    }
}

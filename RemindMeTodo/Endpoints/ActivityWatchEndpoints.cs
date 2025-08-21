using Microsoft.AspNetCore.Mvc;
using RemindMeTodo.Services.ActivityWatch;

namespace RemindMeTodo.Endpoints;

public static class ActivityWatchEndpoints
{
    public static IEndpointRouteBuilder AddActivityWatchEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/activity-watch/bucket-id", GetAwBucket);
        endpoints.MapGet("/activity-watch/apps-with-titles", GetAppsWithTitles);

        return endpoints;
    }

    private static async Task<IResult> GetAwBucket(HttpContext context, [FromServices] ActivityWatchService activityWatchService)
    {
        var bucket = await activityWatchService.GetWindowWatcherBucketAsync();

        if (bucket == null)
        {
            return Results.Problem("WindowWatcherBucketId not found.", statusCode: StatusCodes.Status404NotFound);
        }

        return Results.Ok(bucket);
    }

    private static async Task<IResult> GetAppsWithTitles(
        HttpContext context,
        [FromServices] ActivityWatchService activityWatchService,
        [FromQuery] string startDate = "2025-07-07",
        [FromQuery] string endDate = "2025-07-23")
    {
        try
        {
            var appsWithTitles = await activityWatchService.GetAppsWithTitlesAsync(startDate, endDate);

            return Results.Ok(new { apps = appsWithTitles });
        }
        catch (Exception ex)
        {
            return Results.Problem($"Error retrieving apps with titles: {ex.Message}", statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}


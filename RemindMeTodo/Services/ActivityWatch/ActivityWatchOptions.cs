using Microsoft.Extensions.Options;

namespace RemindMeTodo.Services.ActivityWatch;

public class ActivityWatchOptions : IOptions<ActivityWatchOptions>
{
    public string BaseUrl { get; set; } = "http://localhost:5600";
    public string BucketSelector { get; set; } = "watcher-window";
    public string HeaderHost { get; set; } = "localhost:5600";
    public string WindowWatcherBucketId { get; set; }
    public static string Section => "ActivityWatch";
    public ActivityWatchOptions Value => this;
}

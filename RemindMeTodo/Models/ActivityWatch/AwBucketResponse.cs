using System.Text.Json.Serialization;

namespace RemindMeTodo.Models.ActivityWatch;

public class AwBucketResponse
{
    [JsonExtensionData]
    public Dictionary<string, AwBucket> Buckets { get; set; } = new();
}

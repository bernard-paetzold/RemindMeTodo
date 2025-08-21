using System.Text.Json.Serialization;

namespace RemindMeTodo.Models.ActivityWatch;

public class AwEvent
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("duration")]
    public double Duration { get; set; }

    [JsonPropertyName("data")]
    public AwEventData Data { get; set; } = new();
}

public class AwEventData
{
    [JsonPropertyName("app")]
    public string App { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;
}
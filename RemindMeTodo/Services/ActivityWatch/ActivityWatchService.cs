using Microsoft.Extensions.Options;
using RemindMeTodo.Models.ActivityWatch;
using System.Text.Json;

namespace RemindMeTodo.Services.ActivityWatch;

public class ActivityWatchService(HttpClient httpClient, IOptions<ActivityWatchOptions> options)
{
    private readonly JsonSerializerOptions jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    public async Task<AwBucket> GetWindowWatcherBucketAsync()
    {
        try
        {
            var baseUrl = options.Value.BaseUrl;

            var uri = new Uri(new Uri(baseUrl), "api/0/buckets/");

            using var request = new HttpRequestMessage(HttpMethod.Get, uri);
            request.Headers.Host = options.Value.HeaderHost;

            var response = await httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();

            var bucketsDict = JsonSerializer.Deserialize<Dictionary<string, AwBucket>>(responseContent, jsonOptions);

            var windowWatcherBucket = bucketsDict?.FirstOrDefault(bucket => bucket.Key.Contains(options.Value.BucketSelector)).Value;

            if (windowWatcherBucket == null)
            {
                throw new Exception("WindowWatcherBucketId not found in ActivityWatch buckets.");
            }

            options.Value.WindowWatcherBucketId = windowWatcherBucket.Id;

            return windowWatcherBucket;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error fetching WindowWatcherBucketId: {ex.Message}", ex);
        }

    }

    public async Task<string> GetWindowWatcherBucketIdAsync()
    {
        try
        {
            if (!string.IsNullOrEmpty(options.Value.WindowWatcherBucketId))
            {
                return options.Value.WindowWatcherBucketId;
            }

            var windowWatcherBucket = await GetWindowWatcherBucketAsync();

            if (windowWatcherBucket == null)
            {
                throw new Exception("WindowWatcherBucketId not found in ActivityWatch buckets.");
            }

            options.Value.WindowWatcherBucketId = windowWatcherBucket.Id;

            return windowWatcherBucket.Id;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error fetching WindowWatcherBucketId: {ex.Message}", ex);
        }

    }

    public async Task<List<AwEvent>> GetBucketEventsAsync(int limit)
    {
        try
        {
            var bucketId = await GetWindowWatcherBucketIdAsync();

            var baseUrl = options.Value.BaseUrl;
            var uri = new Uri(new Uri(baseUrl), $"api/0/buckets/{bucketId}/events?limit={limit}");

            using var request = new HttpRequestMessage(HttpMethod.Get, uri);
            request.Headers.Host = options.Value.HeaderHost;

            var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();

            var events = JsonSerializer.Deserialize<List<AwEvent>>(responseContent, jsonOptions);

            return events ?? new List<AwEvent>();
        }
        catch (Exception ex)
        {
            throw new Exception($"Error fetching events from bucket: {ex.Message}", ex);
        }
    }

    public async Task<Dictionary<string, List<string>>> GetAppsWithTitlesAsync(string startDate, string endDate)
    {
        try
        {
            var bucketId = await GetWindowWatcherBucketIdAsync();

            var queryPayload = new
            {
                query = new[]
                {
                    $"events = query_bucket(\"aw-watcher-window_bernard-desktop\"); merged_events = merge_events_by_keys(events, [\"app\", \"title\"]); RETURN = merged_events;"
                },
                timeperiods = new[] { $"{startDate}/{endDate}" }
            };

            var baseUrl = options.Value.BaseUrl;
            var uri = new Uri(new Uri(baseUrl), "api/0/query/");

            var json = JsonSerializer.Serialize(queryPayload, jsonOptions);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            using var request = new HttpRequestMessage(HttpMethod.Post, uri)
            {
                Content = content
            };
            request.Headers.Host = options.Value.HeaderHost;

            var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();

            var queryResults = JsonSerializer.Deserialize<JsonElement[]>(responseContent, jsonOptions);

            if (queryResults?.Length > 0 && queryResults[0].TryGetProperty("apps", out var appsElement))
            {
                return JsonSerializer.Deserialize<Dictionary<string, List<string>>>(appsElement.GetRawText(), jsonOptions)
                       ?? new Dictionary<string, List<string>>();
            }

            return new Dictionary<string, List<string>>();
        }
        catch (Exception ex)
        {
            throw new Exception($"Error querying apps with titles: {ex.Message}", ex);
        }
    }
}

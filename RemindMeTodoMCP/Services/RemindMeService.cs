using Microsoft.Extensions.Options;
using RemindMeTodo.Models.Entities;
using RemindMeTodo.Models.Requests;
using RemindMeTodo.Models.Responses;
using System.Net.Http.Json;
using System.Text.Json;

namespace RemindMeTodoMCP.Services;

internal class RemindMeService(HttpClient httpClient, IOptions<RemindMeServiceOptions> options)
{
    private readonly JsonSerializerOptions jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<AddReminderResponse?> AddReminderAsync(AddReminderRequest request)
    {
        try
        {
            //var baseUrl = options.Value.BaseUrl;
            var baseUrl = "http://localhost:8080";

            var uri = new Uri(new Uri(baseUrl), "reminders");

            var response = await httpClient.PostAsJsonAsync(uri, request);

            response.EnsureSuccessStatusCode();

            var reminder = await response.Content.ReadFromJsonAsync<AddReminderResponse>(jsonOptions);

            return reminder;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error adding reminder: {ex.Message}", ex);
        }
    }

    public async Task<IEnumerable<Reminder>?> GetAllRemindersAsync()
    {
        try
        {
            //var baseUrl = options.Value.BaseUrl;
            var baseUrl = "http://localhost:8080";

            var uri = new Uri(new Uri(baseUrl), "reminders");

            var response = await httpClient.GetAsync(uri);

            response.EnsureSuccessStatusCode();

            var reminders = await response.Content.ReadFromJsonAsync<IEnumerable<Reminder>>(jsonOptions);

            return reminders;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error adding reminder: {ex.Message}", ex);
        }
    }
}

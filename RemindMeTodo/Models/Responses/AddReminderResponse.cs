namespace RemindMeTodo.Models.Responses;
public class AddReminderResponse
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Recurring { get; set; } = false;
    public DateTime? DateTime { get; set; }
    public string? WindowTitle { get; set; }
    public string? AppName { get; set; }
    public int? MinDurationSeconds { get; set; } = 0;
}

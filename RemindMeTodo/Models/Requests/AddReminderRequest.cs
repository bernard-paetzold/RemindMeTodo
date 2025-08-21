using RemindMeTodo.Models.Entities;
using RemindMeTodo.Models.Enums;

namespace RemindMeTodo.Models.Requests;
public class AddReminderRequest
{
    public string Title { get; set; }
    public ReminderTypeEnum Type { get; set; } = ReminderTypeEnum.ReminderOnly;
    public string? Description { get; set; }
    public DateTime? DateTime { get; set; }
    public App? App { get; set; }
}

using Microsoft.Extensions.Options;

namespace RemindMeTodoMCP.Services;
public class RemindMeServiceOptions : IOptions<RemindMeServiceOptions>
{
    public string BaseUrl { get; set; }
    public static string Section = "RemindMeService";
    public RemindMeServiceOptions Value => this;
}

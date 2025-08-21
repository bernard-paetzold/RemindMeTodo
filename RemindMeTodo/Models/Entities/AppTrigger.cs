using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RemindMeTodo.Models.Entities;

[Table("app_trigger")]
public class AppTrigger
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [ForeignKey("App")]
    [Column("app_id")]
    public int AppId { get; set; }

    public App? App { get; set; }

    [Required]
    [Column("min_duration_seconds")]
    public int MinDurationSeconds { get; set; } = 0;
}

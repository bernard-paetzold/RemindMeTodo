using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RemindMeTodo.Models.Entities;

[Table("reminder")]
public class Reminder
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("type")]
    [StringLength(50)]
    public string Type { get; set; } = string.Empty;

    [Required]
    [Column("title")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Column("description")]
    [StringLength(1000)]
    public string? Description { get; set; }

    [Required]
    [Column("recurring")]
    public bool Recurring { get; set; } = false;

    [Column("date_time")]
    public DateTime? DateTime { get; set; }

    [ForeignKey("AppTrigger")]
    [Column("app_trigger_id")]
    public int? AppTriggerId { get; set; }

    public AppTrigger? AppTrigger { get; set; }
}

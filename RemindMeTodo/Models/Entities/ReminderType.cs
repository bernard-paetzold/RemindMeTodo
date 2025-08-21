using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RemindMeTodo.Models.Entities;

[Table("reminder_types")]
public class ReminderType
{
    [Key]
    [Column("name")]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;
}

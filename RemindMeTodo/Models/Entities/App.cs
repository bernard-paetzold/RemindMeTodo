using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RemindMeTodo.Models.Entities;

[Table("app")]
public class App
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("window_title")]
    [StringLength(200)]
    public string? WindowTitle { get; set; }

    [Column("name")]
    [StringLength(200)]
    public string? Name { get; set; }
}

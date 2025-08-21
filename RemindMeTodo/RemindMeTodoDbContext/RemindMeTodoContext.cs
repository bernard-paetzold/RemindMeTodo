using Microsoft.EntityFrameworkCore;
using RemindMeTodo.Models.Entities;
using System.Reflection;

namespace RemindMeTodo.RemindMeTodoDbContext;

public class RemindMeTodoContext(DbContextOptions<RemindMeTodoContext> options) : DbContext(options)
{
    public DbSet<Reminder> Reminders { get; set; }
    public DbSet<ReminderType> ReminderTypes { get; set; }
    public DbSet<App> Apps { get; set; }
    public DbSet<AppTrigger> AppTriggers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}

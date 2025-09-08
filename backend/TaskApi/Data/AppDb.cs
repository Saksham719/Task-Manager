using Microsoft.EntityFrameworkCore;
using TaskApi.Models;

namespace TaskApi.Data;

public class AppDb : DbContext
{
  public AppDb(DbContextOptions<AppDb> options) : base(options) { }
  public DbSet<TaskItem> Tasks => Set<TaskItem>();

  public override int SaveChanges()
  {
    foreach (var e in ChangeTracker.Entries<TaskItem>())
    {
      if (e.State == EntityState.Modified)
        e.Entity.UpdatedAt = DateTime.UtcNow;
    }
    return base.SaveChanges();
  }
}

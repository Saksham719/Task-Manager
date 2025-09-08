using TaskApi.Models;
using TaskStatusEnum = TaskApi.Models.TaskStatus;


namespace TaskApi.Data;

public static class Seed
{
  public static void EnsureSeed(AppDb db)
  {
    if (db.Tasks.Any()) return;
    db.Tasks.AddRange(
      new TaskItem { Title = "Plan UI", Category="Design", Priority="High" },
new TaskItem { Title = "Build API", Category="Backend", Priority="High", Status = TaskStatusEnum.InProgress },
      new TaskItem { Title = "Hook React", Category="Frontend", Priority="Medium" }
    );
    db.SaveChanges();
  }
}

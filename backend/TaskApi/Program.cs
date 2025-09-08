using System.Text.Json.Serialization;

using Microsoft.EntityFrameworkCore;
using TaskApi.Data;
using TaskApi.Models;
using TaskStatusEnum = TaskApi.Models.TaskStatus;


var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(opts =>
{
  opts.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// DB (SQLite)
builder.Services.AddDbContext<AppDb>(o => o.UseSqlite("Data Source=tasks.db"));

// CORS (allow Vite dev server)
builder.Services.AddCors(opt => opt.AddDefaultPolicy(p =>
  p.WithOrigins("http://localhost:5173")
   .AllowAnyHeader()
   .AllowAnyMethod()
));

builder.Services.AddControllers();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
  var db = scope.ServiceProvider.GetRequiredService<AppDb>();
  db.Database.EnsureCreated();
  TaskApi.Data.Seed.EnsureSeed(db);
}


app.UseCors();

var group = app.MapGroup("/api/tasks");

// List with filters: ?status=Todo|InProgress|Done&category=&q=&sort=dueDate|priority|createdAt
group.MapGet("/", async (AppDb db, string? status, string? category, string? q, string? sort) =>
{
  var query = db.Tasks.AsQueryable();
if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<TaskStatusEnum>(status, out var st))
    query = query.Where(t => t.Status == st);
  if (!string.IsNullOrWhiteSpace(category))
    query = query.Where(t => t.Category == category);
  if (!string.IsNullOrWhiteSpace(q))
    query = query.Where(t => t.Title.Contains(q));
  query = sort switch
  {
    "dueDate" => query.OrderBy(t => t.DueDate),
    "priority" => query.OrderBy(t => t.Priority),
    "createdAt" => query.OrderByDescending(t => t.CreatedAt),
    _ => query.OrderByDescending(t => t.CreatedAt)
  };
  return Results.Ok(await query.ToListAsync());
});

group.MapGet("/{id:int}", async (AppDb db, int id) =>
{
  var item = await db.Tasks.FindAsync(id);
  return item is null ? Results.NotFound() : Results.Ok(item);
});

group.MapPost("/", async (AppDb db, TaskItem input) =>
{
  db.Tasks.Add(input);
  await db.SaveChangesAsync();
  return Results.Created($"/api/tasks/{input.Id}", input);
});

group.MapPut("/{id:int}", async (AppDb db, int id, TaskItem input) =>
{
  var entity = await db.Tasks.FindAsync(id);
  if (entity is null) return Results.NotFound();
  entity.Title = input.Title;
  entity.Description = input.Description;
  entity.Category = input.Category;
  entity.Priority = input.Priority;
  entity.DueDate = input.DueDate;
  entity.Status = input.Status;
  await db.SaveChangesAsync();
  return Results.NoContent();
});

group.MapDelete("/{id:int}", async (AppDb db, int id) =>
{
  var entity = await db.Tasks.FindAsync(id);
  if (entity is null) return Results.NotFound();
  db.Remove(entity);
  await db.SaveChangesAsync();
  return Results.NoContent();
});

group.MapPost("/{id:int}/toggle", async (AppDb db, int id) =>
{
  var e = await db.Tasks.FindAsync(id);
  if (e is null) return Results.NotFound();
  e.Status = e.Status switch
  {
  TaskStatusEnum.Todo => TaskStatusEnum.InProgress,
  TaskStatusEnum.InProgress => TaskStatusEnum.Done,
  _ => TaskStatusEnum.Todo
};
  await db.SaveChangesAsync();
  return Results.Ok(e);
});

app.MapControllers();
app.Run();

using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using TaskApi.Data;
using TaskApi.Models;

// Alias to avoid clash with System.Threading.Tasks.TaskStatus
using TaskStatusEnum = TaskApi.Models.TaskStatus;

var builder = WebApplication.CreateBuilder(args);

// ----------------------
// Configure Services
// ----------------------

// Database (SQLite)
builder.Services.AddDbContext<AppDb>(options =>
    options.UseSqlite("Data Source=tasks.db"));

// JSON serialization (enums as strings)
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// Enable CORS (for Vite frontend on port 5173)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Add controllers
builder.Services.AddControllers();

var app = builder.Build();

// ----------------------
// Database Initialization
// ----------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDb>();
    db.Database.EnsureCreated();
    Seed.EnsureSeed(db);
}

// ----------------------
// Middleware
// ----------------------
app.UseCors();
app.MapControllers();

// ----------------------
// Minimal APIs for Tasks
// ----------------------
var taskGroup = app.MapGroup("/api/tasks");

// GET all with filters
taskGroup.MapGet("/", async (AppDb db, string? status, string? category, string? q, string? sort) =>
{
    var query = db.Tasks.AsQueryable();

    if (!string.IsNullOrWhiteSpace(status) &&
        Enum.TryParse<TaskStatusEnum>(status, out var parsedStatus))
    {
        query = query.Where(t => t.Status == parsedStatus);
    }

    if (!string.IsNullOrWhiteSpace(category))
        query = query.Where(t => t.Category == category);

    if (!string.IsNullOrWhiteSpace(q))
        query = query.Where(t => t.Title.Contains(q));

    query = sort switch
    {
        "dueDate"   => query.OrderBy(t => t.DueDate),
        "priority"  => query.OrderBy(t => t.Priority),
        "createdAt" => query.OrderByDescending(t => t.CreatedAt),
        _           => query.OrderByDescending(t => t.CreatedAt)
    };

    return Results.Ok(await query.ToListAsync());
});

// GET by ID
taskGroup.MapGet("/{id:int}", async (AppDb db, int id) =>
{
    var task = await db.Tasks.FindAsync(id);
    return task is null ? Results.NotFound() : Results.Ok(task);
});

// POST create
taskGroup.MapPost("/", async (AppDb db, TaskItem input) =>
{
    db.Tasks.Add(input);
    await db.SaveChangesAsync();
    return Results.Created($"/api/tasks/{input.Id}", input);
});

// PUT update
taskGroup.MapPut("/{id:int}", async (AppDb db, int id, TaskItem input) =>
{
    var entity = await db.Tasks.FindAsync(id);
    if (entity is null) return Results.NotFound();

    entity.Title       = input.Title;
    entity.Description = input.Description;
    entity.Category    = input.Category;
    entity.Priority    = input.Priority;
    entity.DueDate     = input.DueDate;
    entity.Status      = input.Status;

    await db.SaveChangesAsync();
    return Results.NoContent();
});

// DELETE
taskGroup.MapDelete("/{id:int}", async (AppDb db, int id) =>
{
    var entity = await db.Tasks.FindAsync(id);
    if (entity is null) return Results.NotFound();

    db.Tasks.Remove(entity);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// TOGGLE status
taskGroup.MapPost("/{id:int}/toggle", async (AppDb db, int id) =>
{
    var entity = await db.Tasks.FindAsync(id);
    if (entity is null) return Results.NotFound();

    entity.Status = entity.Status switch
    {
        TaskStatusEnum.Todo       => TaskStatusEnum.InProgress,
        TaskStatusEnum.InProgress => TaskStatusEnum.Done,
        _                         => TaskStatusEnum.Todo
    };

    await db.SaveChangesAsync();
    return Results.Ok(entity);
});

app.Run();

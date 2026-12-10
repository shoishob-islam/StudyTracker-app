var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
            "http://localhost:5500",
            "http://127.0.0.1:5500"
        )
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("AllowFrontend");

var tasks = new List<StudyTask>();
int nextId = 1;

// 4. GET: Get all tasks
app.MapGet("/api/tasks", () =>
{
    return Results.Ok(tasks);
});

// 5. POST: Add a new task
app.MapPost("/api/tasks", (CreateTaskRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
    {
        return Results.BadRequest("Task title is required.");
    }

    var newTask = new StudyTask
    {
        Id = nextId++,
        Title = request.Title,
        IsCompleted = false
    };

    tasks.Add(newTask);

    return Results.Created(
        $"/api/tasks/{newTask.Id}",
        newTask
    );
});

// 6. PUT: Update task completion status
app.MapPut("/api/tasks/{id:int}", (int id, UpdateTaskRequest request) =>
{
    var task = tasks.FirstOrDefault(t => t.Id == id);

    if (task == null)
    {
        return Results.NotFound("Task not found.");
    }

    task.IsCompleted = request.IsCompleted;

    return Results.Ok(task);
});

// 7. DELETE: Delete a task
app.MapDelete("/api/tasks/{id:int}", (int id) =>
{
    var task = tasks.FirstOrDefault(t => t.Id == id);

    if (task == null)
    {
        return Results.NotFound("Task not found.");
    }

    tasks.Remove(task);

    return Results.Ok("Task deleted successfully.");
});

// 8. Start server
app.Run();

// Task Model
public class StudyTask
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsCompleted { get; set; }
}

// Request Models
public record CreateTaskRequest(string Title);
public record UpdateTaskRequest(bool IsCompleted);
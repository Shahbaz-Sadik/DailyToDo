using DailyToDo.PersistandDB;
using DailyToDo.Web.Models;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);
Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "logs"));
builder.Logging.ClearProviders();
builder.Logging.AddLog4Net("log4net.config");
var keyDirectorySetting = builder.Configuration["DataProtection:KeysDirectory"];
var keyDirectory = string.IsNullOrWhiteSpace(keyDirectorySetting)
    ? Path.Combine(builder.Environment.ContentRootPath, "data-protection-keys")
    : Path.IsPathRooted(keyDirectorySetting)
        ? keyDirectorySetting
        : Path.Combine(builder.Environment.ContentRootPath, keyDirectorySetting);
Directory.CreateDirectory(keyDirectory);
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keyDirectory))
    .SetApplicationName("DailyToDo");
builder.Services.AddControllersWithViews();

var mongoSettings = builder.Configuration.GetSection("MongoDb").Get<MongoDbSettings>() ?? new MongoDbSettings();
builder.Services.AddPersistandDB(mongoSettings);

var app = builder.Build();
app.Logger.LogInformation("Starting {ApplicationName} in {EnvironmentName}",
    builder.Environment.ApplicationName, builder.Environment.EnvironmentName);
app.Logger.LogInformation("ASP.NET Data Protection keys are stored in {KeyDirectory}", keyDirectory);

try
{
    await app.Services.GetRequiredService<TodoStore>().SeedIfEmptyAsync();
}
catch (Exception exception)
{
    app.Logger.LogCritical(exception, "Application startup failed while initializing MongoDB");
    throw;
}

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception exception)
    {
        app.Logger.LogError(exception, "Unhandled error processing {RequestMethod} {RequestPath}",
            context.Request.Method, context.Request.Path);
        throw;
    }
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Todos}/{action=Index}/{id?}");

app.MapGet("/api/todos", async (TodoStore store, CancellationToken cancellationToken) =>
    Results.Ok(await store.GetAllAsync(cancellationToken)));

app.MapGet("/api/todos/{id}", async (string id, TodoStore store, CancellationToken cancellationToken) =>
{
    var todo = await store.GetAsync(id, cancellationToken);
    return todo is null ? Results.NotFound() : Results.Ok(todo);
});

app.MapPost("/api/todos", async (
    CreateTodo request,
    TodoStore store,
    ILogger<Program> logger,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
    {
        logger.LogWarning("Rejected todo creation because the title was empty");
        return Results.BadRequest(new { error = "Title is required." });
    }

    var todo = await store.AddAsync(request.Title, cancellationToken);
    return Results.Created($"/api/todos/{todo.Id}", todo);
});

app.Lifetime.ApplicationStopped.Register(() => app.Logger.LogInformation("Application stopped"));
app.Run();

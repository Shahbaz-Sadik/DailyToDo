using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace DailyToDo.PersistandDB;

public sealed class TodoStore
{
    private readonly IMongoCollection<TodoItem> _todos;
    private readonly ILogger<TodoStore> _logger;

    public TodoStore(IMongoDatabase database, MongoDbSettings settings, ILogger<TodoStore> logger)
    {
        _todos = database.GetCollection<TodoItem>(settings.TodosCollectionName);
        _logger = logger;
        _logger.LogInformation("Todo store connected to database {DatabaseName}, collection {CollectionName}",
            settings.DatabaseName, settings.TodosCollectionName);
    }

    public async Task<List<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var todos = await _todos.Find(Builders<TodoItem>.Filter.Empty)
            .SortBy(todo => todo.Id)
            .ToListAsync(cancellationToken);
        _logger.LogDebug("Read {TodoCount} todo items", todos.Count);
        return todos;
    }

    public async Task<TodoItem?> GetAsync(string id, CancellationToken cancellationToken = default)
    {
        var todo = (TodoItem?)await _todos.Find(item => item.Id == id).FirstOrDefaultAsync(cancellationToken);
        if (todo is null)
            _logger.LogDebug("Todo item {TodoId} was not found", id);
        else
            _logger.LogDebug("Read todo item {TodoId}", id);
        return todo;
    }

    public async Task<TodoItem> AddAsync(string title, CancellationToken cancellationToken = default)
    {
        var todo = TodoItem.Create(title);
        await _todos.InsertOneAsync(todo, cancellationToken: cancellationToken);
        _logger.LogInformation("Created todo item {TodoId}", todo.Id);
        return todo;
    }

    public async Task<bool> ToggleAsync(string id, CancellationToken cancellationToken = default)
    {
        var todo = await GetAsync(id, cancellationToken);
        if (todo is null)
        {
            _logger.LogWarning("Could not toggle missing todo item {TodoId}", id);
            return false;
        }

        todo.Toggle();
        var result = await _todos.ReplaceOneAsync(
            item => item.Id == id,
            todo,
            cancellationToken: cancellationToken);

        if (result.MatchedCount > 0)
            _logger.LogInformation("Toggled todo item {TodoId} to complete={IsComplete}", id, todo.IsComplete);
        else
            _logger.LogWarning("Todo item {TodoId} disappeared before it could be updated", id);
        return result.MatchedCount > 0;
    }

    public async Task SeedIfEmptyAsync(CancellationToken cancellationToken = default)
    {
        var count = await _todos.EstimatedDocumentCountAsync(cancellationToken: cancellationToken);
        if (count > 0)
        {
            _logger.LogInformation("Database already has {TodoCount} todo items; skipping seed", count);
            return;
        }

        await _todos.InsertManyAsync(
        [
            new TodoItem { Id = "seed-complete", Title = "Explore the DailyToDo API", IsComplete = true },
            new TodoItem { Id = "seed-open", Title = "Add your own task", IsComplete = false }
        ],
        cancellationToken: cancellationToken);
        _logger.LogInformation("Seeded starter todo items into MongoDB");
    }
}

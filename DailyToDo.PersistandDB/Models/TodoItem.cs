using MongoDB.Bson.Serialization.Attributes;

namespace DailyToDo.PersistandDB;

public sealed class TodoItem
{
    [BsonId]
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public string Title { get; set; } = string.Empty;

    public bool IsComplete { get; set; }

    public static TodoItem Create(string title) => new()
    {
        Title = title.Trim(),
        IsComplete = false
    };

    public void Toggle() => IsComplete = !IsComplete;
}

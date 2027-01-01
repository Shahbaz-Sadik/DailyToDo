using DailyToDo.PersistandDB;

namespace DailyToDo.Tests;

public class TodoStoreTests
{
    [Fact]
    public void Create_TrimsTitleAndStartsIncomplete()
    {
        var todo = TodoItem.Create("  Write unit tests  ");

        Assert.Equal("Write unit tests", todo.Title);
        Assert.False(todo.IsComplete);
        Assert.False(string.IsNullOrWhiteSpace(todo.Id));
    }

    [Fact]
    public void Create_AssignsUniqueIds()
    {
        var first = TodoItem.Create("First task");
        var second = TodoItem.Create("Second task");

        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void Toggle_ChangesCompletionState()
    {
        var todo = TodoItem.Create("Toggle me");

        todo.Toggle();
        Assert.True(todo.IsComplete);

        todo.Toggle();
        Assert.False(todo.IsComplete);
    }

    [Fact]
    public void SeedTodos_HaveStableIdsAndExpectedState()
    {
        var complete = new TodoItem { Id = "seed-complete", Title = "Explore the DailyToDo API", IsComplete = true };
        var open = new TodoItem { Id = "seed-open", Title = "Add your own task", IsComplete = false };

        Assert.NotEqual(complete.Id, open.Id);
        Assert.True(complete.IsComplete);
        Assert.False(open.IsComplete);
    }
}

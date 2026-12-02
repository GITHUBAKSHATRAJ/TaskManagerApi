using TaskManagerApi.Models;

namespace TaskManagerApi.Services;

/// <summary>
/// In-memory service for managing todo items.
/// </summary>
public class TodoService
{
    private readonly List<TodoItem> _tasks =
    [
        new TodoItem { Id = 1, Title = "Build ASP.NET Core Web API", IsCompleted = true },
        new TodoItem { Id = 2, Title = "Take Swagger UI Screenshots", IsCompleted = false }
    ];

    public IEnumerable<TodoItem> GetAll() => _tasks;

    public TodoItem? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

    public TodoItem Add(TodoItem item)
    {
        item.Id = _tasks.Count > 0 ? _tasks.Max(t => t.Id) + 1 : 1;
        _tasks.Add(item);
        return item;
    }

    public bool Update(int id, TodoItem updated)
    {
        var existing = GetById(id);
        if (existing is null) return false;

        existing.Title = updated.Title;
        existing.IsCompleted = updated.IsCompleted;
        return true;
    }

    public bool Delete(int id)
    {
        var existing = GetById(id);
        if (existing is null) return false;

        _tasks.Remove(existing);
        return true;
    }
}

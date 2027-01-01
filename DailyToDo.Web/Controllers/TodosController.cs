using Microsoft.AspNetCore.Mvc;
using DailyToDo.PersistandDB;

namespace DailyToDo.Web.Controllers;

public class TodosController(TodoStore store, ILogger<TodosController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await store.GetAllAsync(cancellationToken));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string title, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            logger.LogWarning("Rejected MVC todo creation because the title was empty");
            TempData["Error"] = "Add a task title first.";
            return RedirectToAction(nameof(Index));
        }

        await store.AddAsync(title, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(string id, CancellationToken cancellationToken)
    {
        await store.ToggleAsync(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}

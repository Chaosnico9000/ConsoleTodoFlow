using ConsoleTodoFlow.Data;
using ConsoleTodoFlow.Models;
using ConsoleTodoFlow.UI;
using Spectre.Console;

namespace ConsoleTodoFlow.Commands;

public class CliCommands(TodoRepository repository)
{
    private readonly TodoRepository _repository = repository;

    public async Task<int> AddAsync(string[] args)
    {
        if (args.Length < 2)
        {
            ConsoleUI.ShowError("Error: add requires a title.");
            return 1;
        }

        var title = args[1];
        string? project = null;
        var priority = Priority.Medium;
        DateTime? dueDate = null;
        string? tags = null;
        string? description = null;

        for (var i = 2; i < args.Length; i++)
        {
            if (args[i] == "--project" && i + 1 < args.Length)
            {
                project = args[i + 1];
                i++;
            }
            else if (args[i] == "--priority" && i + 1 < args.Length)
            {
                if (!Enum.TryParse<Priority>(args[i + 1], true, out priority))
                {
                    ConsoleUI.ShowError($"Invalid priority: {args[i + 1]}. Use: low, medium, high, or critical");
                    return 1;
                }
                i++;
            }
            else if (args[i] == "--due" && i + 1 < args.Length)
            {
                if (!DateTime.TryParse(args[i + 1], out var date))
                {
                    ConsoleUI.ShowError($"Invalid date format: {args[i + 1]}. Use: yyyy-MM-dd");
                    return 1;
                }
                dueDate = date.Date;
                i++;
            }
            else if (args[i] == "--tags" && i + 1 < args.Length)
            {
                tags = args[i + 1];
                i++;
            }
            else if (args[i] == "--description" && i + 1 < args.Length)
            {
                description = args[i + 1];
                i++;
            }
        }

        var item = new TodoItem
        {
            Title = title,
            Project = project,
            Priority = priority,
            DueDate = dueDate,
            Tags = tags,
            Description = description,
            CreatedAt = DateTime.Now,
            Done = false
        };

        var id = await _repository.AddAsync(item);

        ConsoleUI.ShowSuccess($"Task #{id} added: {item.Title}");
        if (!string.IsNullOrWhiteSpace(project))
        {
            AnsiConsole.MarkupLine($"  Project: [cyan]{project}[/]");
        }

        AnsiConsole.MarkupLine($"  Priority: {ConsoleUI.GetPriorityMarkup(priority)}");
        if (dueDate.HasValue)
            AnsiConsole.MarkupLine($"  Due: {ConsoleUI.FormatDueDate(dueDate, false)}");

        return 0;
    }

    public async Task<int> ListAsync(string[] args)
    {
        var showAll = args.Contains("--all", StringComparer.OrdinalIgnoreCase);
        string? project = null;
        Priority? priority = null;

        for (var i = 1; i < args.Length; i++)
        {
            if (args[i] == "--project" && i + 1 < args.Length)
            {
                project = args[i + 1];
                i++;
            }
            else if (args[i] == "--priority" && i + 1 < args.Length)
            {
                if (Enum.TryParse<Priority>(args[i + 1], true, out var p))
                {
                    priority = p;
                }
                i++;
            }
        }

        var tasks = await _repository.GetFilteredAsync(
            done: showAll ? null : false,
            project: project,
            priority: priority
        );

        if (tasks.Count == 0)
        {
            ConsoleUI.ShowWarning("No tasks found.");
            return 0;
        }

        var filterInfo = new List<string>();
        if (!showAll) filterInfo.Add("active only");
        if (project != null) filterInfo.Add($"project: {project}");
        if (priority.HasValue) filterInfo.Add($"priority: {priority}");

        if (filterInfo.Count > 0)
            AnsiConsole.MarkupLine($"[dim]Filters: {string.Join(", ", filterInfo)}[/]");

        ConsoleUI.DisplayTaskTable(tasks);
        return 0;
    }

    public async Task<int> DoneAsync(string[] args)
    {
        if (args.Length < 2 || !int.TryParse(args[1], out var id))
        {
            ConsoleUI.ShowError("Error: done requires a numeric <id>.");
            return 1;
        }

        var item = await _repository.GetByIdAsync(id);
        if (item is null)
        {
            ConsoleUI.ShowError("Task not found.");
            return 1;
        }

        if (item.Done)
        {
            ConsoleUI.ShowWarning("Task is already marked as done.");
            return 0;
        }

        item.Done = true;
        item.DoneAt = DateTime.Now;
        await _repository.UpdateAsync(item);

        ConsoleUI.ShowSuccess($"Task #{id} marked as done: {item.Title}");
        return 0;
    }

    public async Task<int> UndoneAsync(string[] args)
    {
        if (args.Length < 2 || !int.TryParse(args[1], out var id))
        {
            ConsoleUI.ShowError("Error: undone requires a numeric <id>.");
            return 1;
        }

        var item = await _repository.GetByIdAsync(id);
        if (item is null)
        {
            ConsoleUI.ShowError("Task not found.");
            return 1;
        }

        if (!item.Done)
        {
            ConsoleUI.ShowWarning("Task is not marked as done.");
            return 0;
        }

        item.Done = false;
        item.DoneAt = null;
        await _repository.UpdateAsync(item);

        ConsoleUI.ShowSuccess($"Task #{id} marked as not done: {item.Title}");
        return 0;
    }

    public async Task<int> RemoveAsync(string[] args)
    {
        if (args.Length < 2 || !int.TryParse(args[1], out var id))
        {
            ConsoleUI.ShowError("Error: remove requires a numeric <id>.");
            return 1;
        }

        var item = await _repository.GetByIdAsync(id);
        if (item is null)
        {
            ConsoleUI.ShowError("Task not found.");
            return 1;
        }

        await _repository.DeleteAsync(id);
        ConsoleUI.ShowSuccess($"Task #{id} removed: {item.Title}");
        return 0;
    }

    public async Task<int> EditAsync(string[] args)
    {
        if (args.Length < 2 || !int.TryParse(args[1], out var id))
        {
            ConsoleUI.ShowError("Error: edit requires a numeric <id>.");
            return 1;
        }

        var item = await _repository.GetByIdAsync(id);
        if (item is null)
        {
            ConsoleUI.ShowError("Task not found.");
            return 1;
        }

        var changes = new List<string>();

        for (var i = 2; i < args.Length; i++)
        {
            if (args[i] == "--title" && i + 1 < args.Length)
            {
                var oldTitle = item.Title;
                item.Title = args[i + 1];
                changes.Add($"title: '{oldTitle}' ? '{item.Title}'");
                i++;
            }
            else if (args[i] == "--project" && i + 1 < args.Length)
            {
                var oldProject = item.Project ?? "(none)";
                item.Project = args[i + 1];
                changes.Add($"project: {oldProject} ? {item.Project}");
                i++;
            }
            else if (args[i] == "--priority" && i + 1 < args.Length)
            {
                if (Enum.TryParse<Priority>(args[i + 1], true, out var priority))
                {
                    var oldPriority = item.Priority;
                    item.Priority = priority;
                    changes.Add($"priority: {oldPriority} ? {priority}");
                }
                else
                {
                    ConsoleUI.ShowError($"Invalid priority: {args[i + 1]}. Use: low, medium, high, or critical");
                    return 1;
                }
                i++;
            }
            else if (args[i] == "--due" && i + 1 < args.Length)
            {
                if (args[i + 1].Equals("none", StringComparison.OrdinalIgnoreCase))
                {
                    var oldDue = item.DueDate?.ToString("yyyy-MM-dd") ?? "(none)";
                    item.DueDate = null;
                    changes.Add($"due date: {oldDue} ? (none)");
                }
                else if (DateTime.TryParse(args[i + 1], out var date))
                {
                    var oldDue = item.DueDate?.ToString("yyyy-MM-dd") ?? "(none)";
                    item.DueDate = date.Date;
                    changes.Add($"due date: {oldDue} ? {date:yyyy-MM-dd}");
                }
                else
                {
                    ConsoleUI.ShowError($"Invalid date format: {args[i + 1]}. Use: yyyy-MM-dd or 'none'");
                    return 1;
                }
                i++;
            }
            else if (args[i] == "--tags" && i + 1 < args.Length)
            {
                var oldTags = item.Tags ?? "(none)";
                item.Tags = args[i + 1].Equals("none", StringComparison.OrdinalIgnoreCase) ? null : args[i + 1];
                changes.Add($"tags: {oldTags} ? {item.Tags ?? "(none)"}");
                i++;
            }
            else if (args[i] == "--description" && i + 1 < args.Length)
            {
                var oldDesc = item.Description ?? "(none)";
                item.Description = args[i + 1].Equals("none", StringComparison.OrdinalIgnoreCase) ? null : args[i + 1];
                changes.Add($"description: {oldDesc} ? {item.Description ?? "(none)"}");
                i++;
            }
        }

        if (changes.Count == 0)
        {
            ConsoleUI.ShowWarning("No changes specified. Use --title, --project, --priority, --due, --tags, or --description");
            return 1;
        }

        await _repository.UpdateAsync(item);

        ConsoleUI.ShowSuccess($"Task #{id} updated:");
        foreach (var change in changes)
        {
            AnsiConsole.MarkupLine($"  {change}");
        }

        return 0;
    }

    public async Task<int> SearchAsync(string[] args)
    {
        if (args.Length < 2)
        {
            ConsoleUI.ShowError("Error: search requires a search term.");
            return 1;
        }

        var searchTerm = args[1];
        var results = await _repository.SearchAsync(searchTerm);

        if (results.Count == 0)
        {
            ConsoleUI.ShowWarning($"No tasks found matching '{searchTerm}'.");
            return 0;
        }

        AnsiConsole.MarkupLine($"[cyan]Search Results for '{searchTerm}':[/]");
        AnsiConsole.WriteLine();
        ConsoleUI.DisplayTaskTable(results);
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine($"[dim]Found {results.Count} task(s)[/]");

        return 0;
    }

    public async Task<int> ClearAsync()
    {
        var deleted = await _repository.DeleteCompletedAsync();

        if (deleted == 0)
        {
            ConsoleUI.ShowWarning("No completed tasks to clear.");
            return 0;
        }

        ConsoleUI.ShowSuccess($"Cleared {deleted} completed task(s).");
        return 0;
    }

    public async Task<int> StatsAsync()
    {
        var (total, active, completed, overdue) = await _repository.GetStatsAsync();
        var allTasks = await _repository.GetAllAsync();
        var priorityStats = allTasks
            .Where(t => !t.Done)
            .GroupBy(t => t.Priority)
            .ToDictionary(g => g.Key, g => g.Count());

        var projectStats = await _repository.GetProjectStatsAsync();

        ConsoleUI.DisplayStats(total, active, completed, overdue,
            priorityStats, projectStats);

        return 0;
    }

    public async Task<int> ShowAsync(string[] args)
    {
        if (args.Length < 2 || !int.TryParse(args[1], out var id))
        {
            ConsoleUI.ShowError("Error: show requires a numeric <id>.");
            return 1;
        }

        var item = await _repository.GetByIdAsync(id);
        if (item is null)
        {
            ConsoleUI.ShowError("Task not found.");
            return 1;
        }

        ConsoleUI.DisplayTaskDetails(item);
        return 0;
    }
}

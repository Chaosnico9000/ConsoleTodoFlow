using ConsoleTodoFlow.Data;
using ConsoleTodoFlow.Models;
using ConsoleTodoFlow.UI;
using Spectre.Console;

namespace ConsoleTodoFlow.Commands;

public class InteractiveMode(TodoRepository repository)
{
    private readonly TodoRepository _repository = repository;

    public async Task<int> RunAsync()
    {
        while (true)
        {
            AnsiConsole.Clear();
            ConsoleUI.ShowHeader();
            var (_, active, completed, overdue) = await _repository.GetStatsAsync();
            ConsoleUI.ShowQuickStats(active, completed, overdue);

            var choice = ConsoleUI.ShowMainMenu();

            try
            {
                var result = choice switch
                {
                    "📋 List all active tasks" => await ListTasksAsync(false),
                    "📊 List all tasks (including completed)" => await ListTasksAsync(true),
                    "➕ Add a new task" => await AddTaskAsync(),
                    "✅ Mark task as done" => await MarkTaskDoneAsync(),
                    "✏️ Edit a task" => await EditTaskAsync(),
                    "🔍 Search tasks" => await SearchTasksAsync(),
                    "🗑️ Remove a task" => await RemoveTaskAsync(),
                    "📈 View statistics" => await ShowStatisticsAsync(),
                    "🧹 Clear completed tasks" => await ClearCompletedAsync(),
                    "🏷️ Filter by project" => await FilterByProjectAsync(),
                    "🚪 Exit" => 0,
                    _ => 1
                };

                if (result == 0 && choice == "🚪 Exit")
                {
                    ConsoleUI.ShowSuccess("Goodbye! 👋");
                    return 0;
                }
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError($"An error occurred: {ex.Message}");
                ConsoleUI.PressAnyKey();
            }
        }
    }

    private async Task<int> ListTasksAsync(bool showAll)
    {
        AnsiConsole.Clear();
        ConsoleUI.ShowHeader();
        AnsiConsole.MarkupLine(showAll ? "[cyan bold]All Tasks[/]" : "[cyan bold]Active Tasks[/]");
        AnsiConsole.WriteLine();

        var tasks = await _repository.GetFilteredAsync(done: showAll ? null : false);
        ConsoleUI.DisplayTaskTable(tasks);

        ConsoleUI.PressAnyKey();
        return 1;
    }

    private async Task<int> AddTaskAsync()
    {
        AnsiConsole.Clear();
        ConsoleUI.ShowHeader();
        AnsiConsole.MarkupLine("[cyan bold]Add New Task[/]");
        AnsiConsole.WriteLine();

        var title = ConsoleUI.AskString("Task title:");
        var project = ConsoleUI.AskString("Project (optional):", allowEmpty: true);
        var priority = ConsoleUI.AskPriority();
        var dueDate = ConsoleUI.AskDueDate();

        var addDescription = AnsiConsole.Confirm("Add a description?", defaultValue: false);
        string? description = null;
        if (addDescription)
        {
            description = ConsoleUI.AskString("Description:", allowEmpty: true);
        }

        var addTags = AnsiConsole.Confirm("Add tags?", defaultValue: false);
        string? tags = null;
        if (addTags)
        {
            tags = ConsoleUI.AskString("Tags (comma-separated):", allowEmpty: true);
        }

        var item = new TodoItem
        {
            Title = title,
            Project = string.IsNullOrWhiteSpace(project) ? null : project,
            Priority = priority,
            DueDate = dueDate,
            Description = string.IsNullOrWhiteSpace(description) ? null : description,
            Tags = string.IsNullOrWhiteSpace(tags) ? null : tags,
            CreatedAt = DateTime.Now,
            Done = false
        };

        var id = await _repository.AddAsync(item);

        AnsiConsole.WriteLine();
        ConsoleUI.ShowSuccess($"Task #{id} added successfully!");
        ConsoleUI.PressAnyKey();
        return 1;
    }

    private async Task<int> MarkTaskDoneAsync()
    {
        var tasks = await _repository.GetFilteredAsync(done: false);

        if (tasks.Count == 0)
        {
            ConsoleUI.ShowWarning("No active tasks to mark as done.");
            ConsoleUI.PressAnyKey();
            return 1;
        }

        AnsiConsole.Clear();
        ConsoleUI.ShowHeader();
        AnsiConsole.MarkupLine("[cyan bold]Mark Task as Done[/]");
        AnsiConsole.WriteLine();

        var taskId = ConsoleUI.SelectTaskFromList(tasks, "Select task to mark as done:");
        var task = await _repository.GetByIdAsync(taskId);

        if (task != null)
        {
            task.Done = true;
            task.DoneAt = DateTime.Now;
            await _repository.UpdateAsync(task);

            ConsoleUI.ShowSuccess($"Task #{taskId} marked as done!");
        }

        ConsoleUI.PressAnyKey();
        return 1;
    }

    private async Task<int> EditTaskAsync()
    {
        var tasks = await _repository.GetFilteredAsync(done: false);

        if (tasks.Count == 0)
        {
            ConsoleUI.ShowWarning("No active tasks to edit.");
            ConsoleUI.PressAnyKey();
            return 1;
        }

        AnsiConsole.Clear();
        ConsoleUI.ShowHeader();
        AnsiConsole.MarkupLine("[cyan bold]Edit Task[/]");
        AnsiConsole.WriteLine();

        var taskId = ConsoleUI.SelectTaskFromList(tasks, "Select task to edit:");
        var task = await _repository.GetByIdAsync(taskId);

        if (task == null)
        {
            ConsoleUI.ShowError("Task not found.");
            ConsoleUI.PressAnyKey();
            return 1;
        }

        AnsiConsole.WriteLine();
        ConsoleUI.DisplayTaskDetails(task);
        AnsiConsole.WriteLine();

        if (AnsiConsole.Confirm("Edit title?"))
            task.Title = ConsoleUI.AskString("New title:", task.Title);

        if (AnsiConsole.Confirm("Edit project?"))
            task.Project = ConsoleUI.AskString("Project:", task.Project, allowEmpty: true);

        if (AnsiConsole.Confirm("Edit priority?"))
            task.Priority = ConsoleUI.AskPriority(task.Priority);

        if (AnsiConsole.Confirm("Edit due date?"))
            task.DueDate = ConsoleUI.AskDueDate(task.DueDate);

        if (AnsiConsole.Confirm("Edit description?"))
            task.Description = ConsoleUI.AskString("Description:", task.Description, allowEmpty: true);

        if (AnsiConsole.Confirm("Edit tags?"))
            task.Tags = ConsoleUI.AskString("Tags:", task.Tags, allowEmpty: true);

        await _repository.UpdateAsync(task);

        ConsoleUI.ShowSuccess($"Task #{taskId} updated successfully!");
        ConsoleUI.PressAnyKey();
        return 1;
    }

    private async Task<int> SearchTasksAsync()
    {
        AnsiConsole.Clear();
        ConsoleUI.ShowHeader();
        AnsiConsole.MarkupLine("[cyan bold]Search Tasks[/]");
        AnsiConsole.WriteLine();

        var searchTerm = ConsoleUI.AskString("Enter search term:");
        var results = await _repository.SearchAsync(searchTerm);

        AnsiConsole.WriteLine();
        if (results.Count == 0)
        {
            ConsoleUI.ShowWarning($"No tasks found matching '{searchTerm}'.");
        }
        else
        {
            AnsiConsole.MarkupLine($"[cyan]Found {results.Count} task(s) matching '{searchTerm}':[/]");
            AnsiConsole.WriteLine();
            ConsoleUI.DisplayTaskTable(results);
        }

        ConsoleUI.PressAnyKey();
        return 1;
    }

    private async Task<int> RemoveTaskAsync()
    {
        var tasks = await _repository.GetAllAsync();

        if (tasks.Count == 0)
        {
            ConsoleUI.ShowWarning("No tasks to remove.");
            ConsoleUI.PressAnyKey();
            return 1;
        }

        AnsiConsole.Clear();
        ConsoleUI.ShowHeader();
        AnsiConsole.MarkupLine("[cyan bold]Remove Task[/]");
        AnsiConsole.WriteLine();

        var taskId = ConsoleUI.SelectTaskFromList(tasks, "Select task to remove:");
        var task = await _repository.GetByIdAsync(taskId);

        if (task == null)
        {
            ConsoleUI.ShowError("Task not found.");
            ConsoleUI.PressAnyKey();
            return 1;
        }

        AnsiConsole.WriteLine();
        ConsoleUI.DisplayTaskDetails(task);
        AnsiConsole.WriteLine();

        if (ConsoleUI.Confirm($"Are you sure you want to remove this task?"))
        {
            await _repository.DeleteAsync(taskId);
            ConsoleUI.ShowSuccess($"Task #{taskId} removed successfully!");
        }
        else
        {
            ConsoleUI.ShowInfo("Cancelled.");
        }

        ConsoleUI.PressAnyKey();
        return 1;
    }

    private async Task<int> ShowStatisticsAsync()
    {
        AnsiConsole.Clear();
        ConsoleUI.ShowHeader();

        var (total, active, completed, overdue) = await _repository.GetStatsAsync();
        var allTasks = await _repository.GetAllAsync();
        var priorityStats = allTasks
            .Where(t => !t.Done)
            .GroupBy(t => t.Priority)
            .ToDictionary(g => g.Key, g => g.Count());

        var projectStats = await _repository.GetProjectStatsAsync();

        ConsoleUI.DisplayStats(total, active, completed, overdue,
            priorityStats, projectStats);

        ConsoleUI.PressAnyKey();
        return 1;
    }

    private async Task<int> ClearCompletedAsync()
    {
        var completedTasks = await _repository.GetFilteredAsync(done: true);

        if (completedTasks.Count == 0)
        {
            ConsoleUI.ShowWarning("No completed tasks to clear.");
            ConsoleUI.PressAnyKey();
            return 1;
        }

        AnsiConsole.Clear();
        ConsoleUI.ShowHeader();
        AnsiConsole.MarkupLine("[cyan bold]Clear Completed Tasks[/]");
        AnsiConsole.WriteLine();

        AnsiConsole.MarkupLine($"Found {completedTasks.Count} completed task(s):");
        AnsiConsole.WriteLine();
        ConsoleUI.DisplayTaskTable(completedTasks);
        AnsiConsole.WriteLine();

        if (ConsoleUI.Confirm($"Remove all {completedTasks.Count} completed task(s)?"))
        {
            var deleted = await _repository.DeleteCompletedAsync();
            ConsoleUI.ShowSuccess($"Cleared {deleted} completed task(s)!");
        }
        else
        {
            ConsoleUI.ShowInfo("Cancelled.");
        }

        ConsoleUI.PressAnyKey();
        return 1;
    }

    private async Task<int> FilterByProjectAsync()
    {
        var projectStats = await _repository.GetProjectStatsAsync();

        if (projectStats.Count == 0)
        {
            ConsoleUI.ShowWarning("No projects found.");
            ConsoleUI.PressAnyKey();
            return 1;
        }

        AnsiConsole.Clear();
        ConsoleUI.ShowHeader();
        AnsiConsole.MarkupLine("[cyan bold]Filter by Project[/]");
        AnsiConsole.WriteLine();

        var project = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Select a project:")
                .AddChoices(projectStats.Keys));

        var tasks = await _repository.GetFilteredAsync(project: project);

        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine($"[cyan]Tasks in project '{project}':[/]");
        AnsiConsole.WriteLine();
        ConsoleUI.DisplayTaskTable(tasks);

        ConsoleUI.PressAnyKey();
        return 1;
    }
}

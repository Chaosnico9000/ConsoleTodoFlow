using ConsoleTodoFlow.Models;
using Spectre.Console;

namespace ConsoleTodoFlow.UI;

public static class ConsoleUI
{
    public static void ShowHeader()
    {
        var rule = new Rule("[cyan]ConsoleTodoFlow[/]")
        {
            Justification = Justify.Center
        };
        AnsiConsole.Write(rule);
        AnsiConsole.WriteLine();
    }

    public static void ShowQuickStats(int active, int completed, int overdue)
    {
        var grid = new Grid();
        grid.AddColumn();
        grid.AddColumn();
        grid.AddColumn();

        grid.AddRow(
            $"[yellow]Active:[/] {active}",
            $"[green]Completed:[/] {completed}",
            overdue > 0 ? $"[red]Overdue:[/] {overdue}" : ""
        );

        AnsiConsole.Write(grid);
        AnsiConsole.WriteLine();
    }

    public static string ShowMainMenu()
    {
        return AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[cyan]What would you like to do?[/]")
                .PageSize(12)
                .AddChoices(
                    "📋 List all active tasks",
                    "📊 List all tasks (including completed)",
                    "➕ Add a new task",
                    "✅ Mark task as done",
                    "✏️ Edit a task",
                    "🔍 Search tasks",
                    "🗑️ Remove a task",
                    "📈 View statistics",
                    "🧹 Clear completed tasks",
                    "🏷️ Filter by project",
                    "🚪 Exit"
                ));
    }

    public static void DisplayTaskTable(List<TodoItem> tasks)
    {
        if (tasks.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No tasks found.[/]");
            return;
        }

        var table = new Table();
        table.Border(TableBorder.Rounded);
        table.AddColumn("[grey]ID[/]");
        table.AddColumn("[grey]Status[/]");
        table.AddColumn("[grey]Priority[/]");
        table.AddColumn("[grey]Title[/]");
        table.AddColumn("[grey]Project[/]");
        table.AddColumn("[grey]Due Date[/]");

        foreach (var task in tasks)
        {
            var status = task.Done ? "[green]✓[/]" : "[grey]○[/]";
            var priorityDisplay = GetPriorityMarkup(task.Priority);
            var title = task.Done ? $"[dim]{task.Title}[/]" : task.Title;
            var project = task.Project ?? "[dim]-[/]";
            var dueDate = FormatDueDate(task.DueDate, task.Done);

            table.AddRow(
                task.Id.ToString(),
                status,
                priorityDisplay,
                title,
                $"[cyan]{project}[/]",
                dueDate
            );
        }

        AnsiConsole.Write(table);
    }

    public static void DisplayTaskDetails(TodoItem task)
    {
        var panel = new Panel(new Markup(
            $"""
            [bold]Title:[/] {task.Title}
            [bold]Priority:[/] {GetPriorityMarkup(task.Priority)}
            [bold]Project:[/] {(task.Project != null ? $"[cyan]{task.Project}[/]" : "[dim]None[/]")}
            [bold]Status:[/] {(task.Done ? "[green]✓ Done[/]" : "[yellow]○ Active[/]")}
            [bold]Created:[/] {task.CreatedAt:yyyy-MM-dd HH:mm}
            [bold]Due Date:[/] {FormatDueDate(task.DueDate, task.Done)}
            {(task.Done ? $"[bold]Completed:[/] {task.DoneAt:yyyy-MM-dd HH:mm}" : "")}
            {(task.Tags != null ? $"[bold]Tags:[/] [blue]{task.Tags}[/]" : "")}
            {(task.Description != null ? $"\n[bold]Description:[/]\n{task.Description}" : "")}
            """))
        {
            Header = new PanelHeader($"Task #{task.Id}"),
            Border = BoxBorder.Rounded
        };

        AnsiConsole.Write(panel);
    }

    public static void DisplayStats(int total, int active, int completed, int overdue,
        Dictionary<Priority, int> priorityStats, Dictionary<string, int> projectStats)
    {
        var table = new Table();
        table.Border(TableBorder.Rounded);
        table.Title("[cyan bold]Task Statistics[/]");
        table.AddColumn("[bold]Metric[/]");
        table.AddColumn("[bold]Value[/]");

        table.AddRow("Total Tasks", total.ToString());
        table.AddRow("[yellow]Active Tasks[/]", active.ToString());
        table.AddRow("[green]Completed Tasks[/]", completed.ToString());

        if (total > 0)
        {
            var completionRate = (completed * 100.0) / total;
            table.AddRow("Completion Rate", $"{completionRate:F1}%");
        }

        if (overdue > 0)
        {
            table.AddRow("[red]Overdue Tasks[/]", overdue.ToString());
        }

        AnsiConsole.Write(table);
        AnsiConsole.WriteLine();

        if (priorityStats.Count > 0 && priorityStats.Any(x => x.Value > 0))
        {
            var priorityTable = new Table();
            priorityTable.Border(TableBorder.Rounded);
            priorityTable.Title("[cyan]Active Tasks by Priority[/]");
            priorityTable.AddColumn("[bold]Priority[/]");
            priorityTable.AddColumn("[bold]Count[/]");

            foreach (var (priority, count) in priorityStats.OrderByDescending(x => x.Key))
            {
                if (count > 0)
                {
                    priorityTable.AddRow(GetPriorityMarkup(priority), count.ToString());
                }
            }

            AnsiConsole.Write(priorityTable);
            AnsiConsole.WriteLine();
        }

        if (projectStats.Count > 0)
        {
            var projectTable = new Table();
            projectTable.Border(TableBorder.Rounded);
            projectTable.Title("[cyan]Top Projects[/]");
            projectTable.AddColumn("[bold]Project[/]");
            projectTable.AddColumn("[bold]Tasks[/]");

            foreach (var (project, count) in projectStats.Take(10))
            {
                projectTable.AddRow($"[cyan]{project}[/]", count.ToString());
            }

            AnsiConsole.Write(projectTable);
        }
    }

    public static string GetPriorityMarkup(Priority priority)
    {
        return priority switch
        {
            Priority.Critical => "[red bold]🔥[/] Critical",
            Priority.High => "[red]🔴[/] High",
            Priority.Medium => "[yellow]🟡[/] Medium",
            Priority.Low => "[green]🟢[/] Low",
            _ => "[grey]⚪[/]"
        };
    }

    public static string FormatDueDate(DateTime? dueDate, bool isDone)
    {
        if (!dueDate.HasValue)
            return "[dim]-[/]";

        if (isDone)
            return $"[dim]{dueDate.Value:yyyy-MM-dd}[/]";

        var daysUntil = (dueDate.Value.Date - DateTime.Now.Date).Days;

        return daysUntil switch
        {
            < 0 => $"[red]{dueDate.Value:yyyy-MM-dd} (overdue)[/]",
            0 => $"[yellow]{dueDate.Value:yyyy-MM-dd} (today!)[/]",
            <= 3 => $"[yellow]{dueDate.Value:yyyy-MM-dd} (in {daysUntil} days)[/]",
            _ => $"{dueDate.Value:yyyy-MM-dd}"
        };
    }

    public static void ShowSuccess(string message)
    {
        AnsiConsole.MarkupLine($"[green]✓ {message}[/]");
    }

    public static void ShowError(string message)
    {
        AnsiConsole.MarkupLine($"[red]✗ {message}[/]");
    }

    public static void ShowWarning(string message)
    {
        AnsiConsole.MarkupLine($"[yellow]⚠ {message}[/]");
    }

    public static void ShowInfo(string message)
    {
        AnsiConsole.MarkupLine($"[blue]ℹ {message}[/]");
    }

    public static void PressAnyKey()
    {
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[dim]Press any key to continue...[/]");
        Console.ReadKey(true);
    }

    public static bool Confirm(string message)
    {
        return AnsiConsole.Confirm(message);
    }

    public static string AskString(string prompt, string? defaultValue = null, bool allowEmpty = false)
    {
        var textPrompt = new TextPrompt<string>(prompt);

        if (defaultValue != null)
            textPrompt.DefaultValue(defaultValue);

        if (allowEmpty)
            textPrompt.AllowEmpty();

        return AnsiConsole.Prompt(textPrompt);
    }

    public static Priority AskPriority(Priority defaultPriority = Priority.Medium)
    {
        if (!Enum.IsDefined(defaultPriority))
        {
            throw new System.ComponentModel.InvalidEnumArgumentException(nameof(defaultPriority), (int)defaultPriority, typeof(Priority));
        }

        return AnsiConsole.Prompt(
            new SelectionPrompt<Priority>()
                .Title("Select priority:")
                .AddChoices(Priority.Low, Priority.Medium, Priority.High, Priority.Critical)
                .UseConverter(p => GetPriorityMarkup(p)));
    }

    public static DateTime? AskDueDate(DateTime? defaultDate = null)
    {
        var hasDate = AnsiConsole.Confirm("Set a due date?", defaultValue: defaultDate.HasValue);

        if (!hasDate)
            return null;

        var dateInput = AnsiConsole.Prompt(
            new TextPrompt<string>("Enter due date (yyyy-MM-dd):")
                .DefaultValue(defaultDate?.ToString("yyyy-MM-dd") ?? DateTime.Now.AddDays(7).ToString("yyyy-MM-dd"))
                .Validate(input =>
                {
                    if (DateTime.TryParse(input, out _))
                        return ValidationResult.Success();
                    return ValidationResult.Error("[red]Invalid date format[/]");
                }));

        return DateTime.Parse(dateInput).Date;
    }

    public static int SelectTaskFromList(List<TodoItem> tasks, string title = "Select a task:")
    {
        var choices = tasks.Select(t =>
            new
            {
                Task = t,
                Display = $"#{t.Id}: {(t.Done ? "[dim]" : "")}{t.Title}{(t.Done ? "[/]" : "")} {GetPriorityMarkup(t.Priority)}"
            })
            .ToDictionary(x => x.Display, x => x.Task.Id);

        var selected = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title(title)
                .PageSize(10)
                .AddChoices(choices.Keys));

        return choices[selected];
    }
}

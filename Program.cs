using ConsoleTodoFlow.Commands;
using ConsoleTodoFlow.Data;
using ConsoleTodoFlow.UI;
using Spectre.Console;

namespace ConsoleTodoFlow;

internal class Program
{
    private const string DbFileName = "todo-flow.db";

    static async Task<int> Main(string[] args)
    {
        var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ConsoleTodoFlow", DbFileName);

        Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

        try
        {
            using var repository = new TodoRepository(dbPath);

            if (args.Length == 0)
            {
                var interactive = new InteractiveMode(repository);
                return await interactive.RunAsync();
            }

            var commands = new CliCommands(repository);
            var command = args[0].ToLowerInvariant();

            return command switch
            {
                "add" => await commands.AddAsync(args),
                "list" or "ls" => await commands.ListAsync(args),
                "done" => await commands.DoneAsync(args),
                "undone" => await commands.UndoneAsync(args),
                "remove" or "rm" => await commands.RemoveAsync(args),
                "edit" => await commands.EditAsync(args),
                "search" or "find" => await commands.SearchAsync(args),
                "clear" => await commands.ClearAsync(),
                "stats" => await commands.StatsAsync(),
                "show" => await commands.ShowAsync(args),
                "help" or "--help" or "-h" => ShowHelp(),
                "version" or "--version" => ShowVersion(),
                _ => ShowHelp()
            };
        }
        catch (Exception ex)
        {
            ConsoleUI.ShowError($"An error occurred: {ex.Message}");
            if (args.Contains("--verbose"))
            {
                AnsiConsole.WriteException(ex);
            }
            return 1;
        }
    }

    private static int ShowHelp()
    {
        var rule = new Rule("[cyan bold]ConsoleTodoFlow - Lightweight CLI Task Manager[/]");
        AnsiConsole.Write(rule);
        AnsiConsole.WriteLine();

        var grid = new Grid();
        grid.AddColumn(new GridColumn().PadRight(4));
        grid.AddColumn();

        grid.AddRow("[cyan bold]Commands:[/]", "");
        grid.AddEmptyRow();

        grid.AddRow("[yellow]add[/] <title> [options]", "Add a new task");
        grid.AddRow("", "[dim]--project <name>          Assign to project[/]");
        grid.AddRow("", "[dim]--priority <level>        Set priority (low|medium|high|critical)[/]");
        grid.AddRow("", "[dim]--due <date>              Set due date (yyyy-MM-dd)[/]");
        grid.AddRow("", "[dim]--tags <tags>             Add comma-separated tags[/]");
        grid.AddRow("", "[dim]--description <text>      Add description[/]");
        grid.AddEmptyRow();

        grid.AddRow("[yellow]list|ls[/] [options]", "List tasks");
        grid.AddRow("", "[dim]--all                     Show completed tasks[/]");
        grid.AddRow("", "[dim]--project <name>          Filter by project[/]");
        grid.AddRow("", "[dim]--priority <level>        Filter by priority[/]");
        grid.AddRow("", "[dim]--tags <tags>             Filter by tags[/]");
        grid.AddEmptyRow();

        grid.AddRow("[yellow]show[/] <id>", "Show detailed task information");
        grid.AddRow("[yellow]done[/] <id>", "Mark a task as done");
        grid.AddRow("[yellow]undone[/] <id>", "Mark a task as not done");
        grid.AddEmptyRow();

        grid.AddRow("[yellow]edit[/] <id> [options]", "Edit an existing task");
        grid.AddRow("", "[dim]--title <text>            Update title[/]");
        grid.AddRow("", "[dim]--project <name>          Update project[/]");
        grid.AddRow("", "[dim]--priority <level>        Update priority[/]");
        grid.AddRow("", "[dim]--due <date>|none         Update or clear due date[/]");
        grid.AddRow("", "[dim]--tags <tags>|none        Update or clear tags[/]");
        grid.AddRow("", "[dim]--description <text>|none Update or clear description[/]");
        grid.AddEmptyRow();

        grid.AddRow("[yellow]search|find[/] <term>", "Search tasks by keyword");
        grid.AddRow("[yellow]remove|rm[/] <id>", "Remove a task");
        grid.AddRow("[yellow]clear[/]", "Remove all completed tasks");
        grid.AddRow("[yellow]stats[/]", "Show task statistics");
        grid.AddEmptyRow();

        grid.AddRow("[cyan bold]Interactive Mode:[/]", "");
        grid.AddRow("", "Run without arguments to enter interactive menu mode");
        grid.AddEmptyRow();

        AnsiConsole.Write(grid);

        var examplesPanel = new Panel(
            """
            [cyan]# Enter interactive mode[/]
            ConsoleTodoFlow
            
            [cyan]# Add a high-priority task[/]
            ConsoleTodoFlow add "Write documentation" --project IR9 --priority high --due 2025-12-31
            
            [cyan]# List tasks in a project[/]
            ConsoleTodoFlow list --project IR9
            
            [cyan]# Search tasks[/]
            ConsoleTodoFlow search "documentation"
            
            [cyan]# Show task details[/]
            ConsoleTodoFlow show 5
            
            [cyan]# Edit task priority[/]
            ConsoleTodoFlow edit 3 --priority critical --due 2025-12-20
            
            [cyan]# Mark task as done[/]
            ConsoleTodoFlow done 3
            
            [cyan]# View statistics[/]
            ConsoleTodoFlow stats
            """)
        {
            Header = new PanelHeader("[yellow bold]Examples[/]"),
            Border = BoxBorder.Rounded
        };

        AnsiConsole.Write(examplesPanel);
        return 1;
    }

    private static int ShowVersion()
    {
        var version = typeof(Program).Assembly.GetName().Version;
        AnsiConsole.MarkupLine($"[cyan bold]ConsoleTodoFlow[/] v{version?.ToString(3) ?? "1.0.0"}");
        AnsiConsole.MarkupLine("[dim]A lightweight CLI task manager built with .NET 10[/]");
        return 0;
    }
}

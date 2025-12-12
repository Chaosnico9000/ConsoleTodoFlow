# ConsoleTodoFlow

A lightweight, feature-rich CLI task manager built with .NET 10 and Spectre.Console. Manage your tasks efficiently from the command line with both CLI commands and an interactive menu mode.

## Features

- ✅ **Dual Mode Operation**: Use quick CLI commands or interactive menu mode
- 📋 **Task Management**: Create, edit, complete, and delete tasks
- 🏷️ **Organization**: Projects, priorities, tags, and due dates
- 🔍 **Search & Filter**: Find tasks by keyword, project, priority, or tags
- 📊 **Statistics**: View task completion rates and project overview
- 💾 **SQLite Storage**: Lightweight local database (stored in AppData)
- 🎨 **Rich UI**: Beautiful console output with colors and tables

## Installation

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or later

### Build from Source

```bash
git clone https://github.com/yourusername/ConsoleTodoFlow.git
cd ConsoleTodoFlow
dotnet build -c Release
```

### Run

```bash
# Interactive mode
dotnet run

# CLI mode
dotnet run -- add "My first task"
```

## Usage

### Interactive Mode

Run without arguments to enter interactive menu mode:

```bash
ConsoleTodoFlow
```

Navigate through an intuitive menu to:
- Add new tasks
- View and filter tasks
- Mark tasks as complete
- Edit existing tasks
- View statistics
- And more...

### CLI Mode

Use direct commands for quick task management:

#### Add a Task

```bash
ConsoleTodoFlow add "Task title" [options]
```

**Options:**
- `--project <name>`: Assign to a project
- `--priority <level>`: Set priority (low|medium|high|critical)
- `--due <date>`: Set due date (yyyy-MM-dd format)
- `--tags <tags>`: Add comma-separated tags
- `--description <text>`: Add a description

**Example:**
```bash
ConsoleTodoFlow add "Write documentation" --project IR9 --priority high --due 2025-12-31 --tags "docs,important"
```

#### List Tasks

```bash
ConsoleTodoFlow list [options]
# or
ConsoleTodoFlow ls [options]
```

**Options:**
- `--all`: Show completed tasks
- `--project <name>`: Filter by project
- `--priority <level>`: Filter by priority
- `--tags <tags>`: Filter by tags

**Examples:**
```bash
# List active tasks
ConsoleTodoFlow list

# List all tasks in a specific project
ConsoleTodoFlow list --project IR9 --all

# Filter by priority
ConsoleTodoFlow list --priority high
```

#### Show Task Details

```bash
ConsoleTodoFlow show <id>
```

**Example:**
```bash
ConsoleTodoFlow show 5
```

#### Mark Task as Done

```bash
ConsoleTodoFlow done <id>
```

**Example:**
```bash
ConsoleTodoFlow done 3
```

#### Mark Task as Not Done

```bash
ConsoleTodoFlow undone <id>
```

#### Edit a Task

```bash
ConsoleTodoFlow edit <id> [options]
```

**Options:**
- `--title <text>`: Update title
- `--project <name>`: Update project
- `--priority <level>`: Update priority
- `--due <date>|none`: Update or clear due date
- `--tags <tags>|none`: Update or clear tags
- `--description <text>|none`: Update or clear description

**Example:**
```bash
ConsoleTodoFlow edit 3 --priority critical --due 2025-12-20
```

#### Search Tasks

```bash
ConsoleTodoFlow search <term>
# or
ConsoleTodoFlow find <term>
```

**Example:**
```bash
ConsoleTodoFlow search "documentation"
```

#### Remove a Task

```bash
ConsoleTodoFlow remove <id>
# or
ConsoleTodoFlow rm <id>
```

#### Clear Completed Tasks

```bash
ConsoleTodoFlow clear
```

Removes all tasks marked as done.

#### View Statistics

```bash
ConsoleTodoFlow stats
```

Displays:
- Total, active, and completed task counts
- Overdue tasks
- Priority breakdown
- Tasks per project

#### Help & Version

```bash
ConsoleTodoFlow help
ConsoleTodoFlow version
```

## Data Storage

Tasks are stored in a SQLite database located at:
```
%LOCALAPPDATA%\ConsoleTodoFlow\todo-flow.db
```

On Windows: `C:\Users\<YourUsername>\AppData\Local\ConsoleTodoFlow\todo-flow.db`

## Project Structure

```
ConsoleTodoFlow/
├── Commands/
│   ├── CliCommands.cs      # CLI command implementations
│   └── InteractiveMode.cs  # Interactive menu mode
├── Data/
│   └── TodoRepository.cs   # SQLite database operations
├── Models/
│   └── TodoItem.cs         # Task data model & Priority enum
├── UI/
│   └── ConsoleUI.cs        # Console rendering utilities
└── Program.cs              # Application entry point
```

## Dependencies

- [Microsoft.Data.Sqlite](https://www.nuget.org/packages/Microsoft.Data.Sqlite/) - SQLite database provider
- [Spectre.Console](https://spectreconsole.net/) - Rich console UI library

## Development

### Building

```bash
dotnet build
```

### Running Tests

```bash
dotnet test
```

### Publishing

Create a self-contained executable:

```bash
# Windows
dotnet publish -c Release -r win-x64 --self-contained

# Linux
dotnet publish -c Release -r linux-x64 --self-contained

# macOS
dotnet publish -c Release -r osx-x64 --self-contained
```

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Author

Built with ❤️ using .NET 10 and Spectre.Console

## Roadmap

- [ ] Task recurrence/repeat functionality
- [ ] Export tasks to JSON/CSV
- [ ] Task dependencies and subtasks
- [ ] Custom color themes
- [ ] Task notes and attachments
- [ ] Cloud sync support

## Acknowledgments

- [Spectre.Console](https://spectreconsole.net/) for the amazing console UI framework
- The .NET community for continuous inspiration

---

**Happy task managing! 🚀**

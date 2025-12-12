# Changelog

All notable changes to ConsoleTodoFlow will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Planned Features
- ?? Task recurrence/repeat functionality
- ?? Export tasks to JSON/CSV/Markdown formats
- ?? Import tasks from external files
- ?? Task dependencies and subtasks
- ?? Custom color themes and UI customization
- ?? Task notes and attachments
- ?? Cloud sync support (OneDrive, Dropbox)
- ?? Task reminders and notifications
- ?? Advanced reporting and charts
- ?? Multi-language support
- ?? Task encryption for sensitive information
- ??? Tag autocomplete and suggestions
- ?? Companion web interface
- ?? Calendar view integration
- ?? Undo/Redo functionality
- ?? Quick task templates
- ?? File attachments support

## [1.0.1] - 2025-01-XX

### ?? Bug Fixes
- **Fixed Emoji Rendering Issues**: Resolved all broken emoji characters (???) in console output
  - Menu items now display proper Unicode emojis (??, ?, ?, ??, ??, ???, etc.)
  - Priority indicators fixed (?? Critical, ?? High, ?? Medium, ?? Low)
  - Status messages now show correct symbols (?, ?, ?, ?)
  - Task status displays proper completion markers (? for done, ? for pending)
- **Enhanced NULL Value Handling**: Comprehensive fixes for database NULL value errors
  - Added ultra-defensive ReadTodoItem with per-field error handling
  - Fixed "NULL at ordinal 1" errors with robust data reading
  - Added database diagnostics on startup
  - Implemented automatic NULL value repair
  - Enhanced all repository methods with try-catch protection
- **Improved Error Recovery**: Application now gracefully handles corrupted data
  - Skip corrupted items instead of crashing
  - Log detailed error information for debugging
  - Continue operation even with database issues

### ?? Improvements
- **Better Error Messages**: More informative error output with context
- **Database Diagnostics**: Added automatic database health check on startup
- **Code Quality**: Enhanced defensive programming throughout codebase
- **Performance**: Optimized error handling to minimize overhead

### ?? Documentation
- Updated README with more detailed examples
- Enhanced CHANGELOG with comprehensive feature list
- Added troubleshooting section for common issues

## [1.0.0] - 2025-01-XX

### Initial Release

?? First stable release of ConsoleTodoFlow - A lightweight CLI task manager built with .NET 10

### ? Added

#### Core Task Management
- ? **Add Tasks**: Create tasks with title, project, priority, due date, tags, and description
- ?? **Edit Tasks**: Modify any task property including title, project, priority, dates, tags, and description
- ? **Mark as Done/Undone**: Toggle task completion status with timestamps
- ??? **Delete Tasks**: Remove individual tasks or bulk clear completed tasks
- ??? **Show Task Details**: View comprehensive task information in formatted panels

#### Organization & Filtering
- ??? **Project Organization**: Group tasks by projects with project-based filtering
- ? **Priority Levels**: Four priority levels (Low, Medium, High, Critical) with visual indicators
- ??? **Tag Support**: Add comma-separated tags to tasks for flexible categorization
- ?? **Due Date Tracking**: Set due dates with intelligent overdue warnings and visual indicators
- ?? **Advanced Filtering**: Filter tasks by status, project, priority, and tags

#### User Interface
- ??? **Dual Mode Operation**:
  - **CLI Mode**: Quick command-line operations for power users
  - **Interactive Mode**: Guided menu system with emoji indicators for easy navigation
- ?? **Rich Console UI**: Beautiful output with colors, tables, and formatted panels using Spectre.Console
- ?? **Visual Task Tables**: Well-formatted task lists with status icons and color coding
- ?? **Priority Indicators**: Visual emoji-based priority display:
  - ?? Critical (Red, bold)
  - ?? High (Red)
  - ?? Medium (Yellow)
  - ?? Low (Green)
- ? **Due Date Formatting**: Smart date display showing "today", "overdue", and days remaining
- ? **Status Symbols**: Clear visual indicators for task completion

#### Search & Discovery
- ?? **Full-Text Search**: Search tasks by title, project, description, or tags
- ?? **Smart Listing**: List all tasks or filter by active/completed status
- ?? **Task Statistics**: Comprehensive stats including:
  - Total, active, and completed task counts
  - Completion rate percentage
  - Overdue task count
  - Priority breakdown
  - Top projects overview with task counts

#### Data Management
- ?? **SQLite Database**: Lightweight local storage in user's AppData folder
- ?? **Automatic Schema Migration**: Seamlessly upgrades older database schemas
- ??? **NULL Value Protection**: Robust handling of NULL values with automatic data repair
- ??? **Database Indexes**: Optimized queries with indexes on Done, Project, Priority, and DueDate
- ?? **Auto-Repair**: Automatically fixes corrupted or NULL data on startup
- ?? **Database Diagnostics**: Health check on every startup showing NULL values count

#### Command-Line Interface
All commands support intuitive operation:
- ?? **add**: Create new tasks with multiple options
- ?? **list/ls**: Display tasks with filtering options
- ??? **show**: View detailed task information
- ? **done**: Mark tasks as completed
- ?? **undone**: Mark tasks as incomplete
- ?? **edit**: Modify existing tasks
- ?? **search/find**: Search tasks by keywords
- ??? **remove/rm**: Delete tasks
- ?? **clear**: Remove all completed tasks
- ?? **stats**: Display task statistics
- ? **help**: Show usage information
- ?? **version**: Display version information

#### Interactive Menu Options
Beautiful emoji-based menu with clear visual indicators:
- ?? List all active tasks
- ?? List all tasks (including completed)
- ? Add a new task
- ? Mark task as done
- ?? Edit a task
- ?? Search tasks
- ??? Remove a task
- ?? View statistics
- ?? Clear completed tasks
- ??? Filter by project
- ?? Exit

### ?? Technical Features

#### Architecture
- Built with **.NET 10** and **C# 14.0**
- Clean separation of concerns with organized namespaces:
  - `Commands`: CLI and interactive mode implementations
  - `Data`: Database repository layer with comprehensive error handling
  - `Models`: Domain models and enums
  - `UI`: Console rendering utilities with Unicode support
- Async/await pattern throughout for better performance
- IDisposable pattern for proper resource management
- Defensive programming with multiple layers of error handling

#### Dependencies
- **Microsoft.Data.Sqlite 10.0.1**: SQLite database provider
- **Spectre.Console 0.54.0**: Rich console UI framework with full Unicode support

#### Error Handling
- Comprehensive exception handling throughout application
- Graceful degradation on database errors
- Verbose mode for detailed error diagnostics
- User-friendly error messages with colored output and emoji indicators
- Per-field error recovery in data reading
- Automatic database repair on corruption detection
- Continue-on-error philosophy for corrupted items

#### Data Integrity
- NOT NULL constraints on required fields
- Default values for all non-nullable columns
- Automatic NULL value detection and repair
- Safe type conversion with fallback values
- Transaction-safe operations
- Database health diagnostics on startup

### ?? Security
- SQL injection prevention through parameterized queries
- Local data storage in user's protected AppData folder
- No external network communication
- No telemetry or data collection
- All user data stays on local machine

### ?? Documentation
- Comprehensive README.md with usage examples
- MIT License included
- Contributing guidelines (CONTRIBUTING.md)
- This detailed changelog with emoji indicators
- In-app help system with examples
- Complete API coverage in code
- Inline code documentation

### ?? Performance
- Indexed database queries for fast filtering
- Efficient sorting with multi-column ORDER BY
- Minimal memory footprint
- Fast startup time (< 1 second)
- Optimized table rendering
- Efficient Unicode character rendering

### ?? Quality
- Clean, readable code with consistent style
- Comprehensive NULL safety
- Defensive programming practices
- Error recovery mechanisms
- Database migration support
- Per-field error handling
- Automatic data repair

### ?? Internationalization
- Full Unicode support for all languages
- Emoji indicators work across platforms
- UTF-8 encoding throughout
- Spectre.Console provides cross-platform rendering

---

## Version History Notes

### Versioning Scheme
- **Major (X.0.0)**: Breaking changes, major feature additions
- **Minor (1.X.0)**: New features, non-breaking changes
- **Patch (1.0.X)**: Bug fixes, minor improvements

### Release Cycle
- Stable releases follow testing on main branch
- Feature development on feature branches
- Bug fixes can be released as patches
- Regular updates for improvements and fixes

### Upgrade Path
- **1.0.0 ? 1.0.1**: Automatic, no action required
  - Database migrations handled automatically
  - Emoji fixes applied immediately
  - Enhanced error handling activates on startup

---

## How to Upgrade

### From 1.0.0 to 1.0.1
1. Simply replace the executable
2. Run the application - database will auto-upgrade
3. Enjoy fixed emoji rendering and improved stability

### From Future Versions
Database migrations will be handled automatically. Simply replace the executable and run.

### Breaking Changes
Any breaking changes will be clearly documented in the version notes above with migration guides.

---

## Known Issues

### Fixed in 1.0.1
- ? Emoji characters displayed as ??? on some terminals (FIXED)
- ? NULL value errors when reading database (FIXED)
- ? Application crash on corrupted data (FIXED)

### Current Issues
None known. Please report any issues on GitHub!

---

## Feedback & Issues

Found a bug or have a feature request? Please open an issue on GitHub!

- ?? **Bug Reports**: Include error messages, steps to reproduce, and system info
- ?? **Feature Requests**: Describe the use case and expected behavior
- ?? **Documentation**: Help us improve the docs and examples
- ?? **Translations**: Contribute translations for other languages
- ?? **UI/UX**: Suggest improvements for the user interface

### How to Report Issues
1. Check if the issue already exists
2. Provide clear steps to reproduce
3. Include your OS and .NET version
4. Attach relevant error messages or screenshots
5. Describe expected vs. actual behavior

---

## Contributors

Thank you to everyone who contributes to making ConsoleTodoFlow better!

### How to Contribute
See [CONTRIBUTING.md](CONTRIBUTING.md) for guidelines on:
- Code contributions
- Bug reports
- Feature requests
- Documentation improvements
- Testing and feedback

---

**Thank you for using ConsoleTodoFlow!** ??

*Happy task managing!* ?

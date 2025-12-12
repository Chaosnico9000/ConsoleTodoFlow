using ConsoleTodoFlow.Models;
using Microsoft.Data.Sqlite;

namespace ConsoleTodoFlow.Data;

public sealed class TodoRepository : IDisposable
{
    private readonly SqliteConnection _connection;

    public TodoRepository(string dbPath)
    {
        _connection = new SqliteConnection($"Data Source={dbPath}");
        _connection.Open();
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        try
        {
            var command = _connection.CreateCommand();

            // Check if table exists
            command.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='TodoItems'";
            var tableExists = command.ExecuteScalar() != null;

            if (!tableExists)
            {
                // Create new table with complete schema
                command.CommandText = """
                    CREATE TABLE TodoItems (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Title TEXT NOT NULL DEFAULT '',
                        Project TEXT,
                        Priority INTEGER NOT NULL DEFAULT 1,
                        Done INTEGER NOT NULL DEFAULT 0,
                        CreatedAt TEXT NOT NULL,
                        DoneAt TEXT,
                        DueDate TEXT,
                        Tags TEXT,
                        Description TEXT
                    );
                    
                    CREATE INDEX idx_done ON TodoItems(Done);
                    CREATE INDEX idx_project ON TodoItems(Project);
                    CREATE INDEX idx_priority ON TodoItems(Priority);
                    CREATE INDEX idx_duedate ON TodoItems(DueDate);
                    """;
                command.ExecuteNonQuery();
            }
            else
            {
                // Diagnose the database structure
                DiagnoseDatabase();
                
                // Ensure all columns exist (migration from old schema)
                EnsureColumnsExist();
                
                // Fix any NULL values in the database
                FixNullValues();
            }
        }
        catch (Exception ex)
        {
            // If database is corrupted, log the error but don't crash
            Console.WriteLine($"Database initialization warning: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }

    private void DiagnoseDatabase()
    {
        try
        {
            Console.WriteLine("=== Database Diagnosis ===");
            
            var command = _connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM TodoItems";
            var count = command.ExecuteScalar();
            Console.WriteLine($"Total rows in TodoItems: {count}");
            
            // Check for NULL values in each column
            command.CommandText = "SELECT COUNT(*) FROM TodoItems WHERE Title IS NULL";
            var nullTitles = command.ExecuteScalar();
            Console.WriteLine($"Rows with NULL Title: {nullTitles}");
            
            command.CommandText = "SELECT COUNT(*) FROM TodoItems WHERE CreatedAt IS NULL";
            var nullCreatedAt = command.ExecuteScalar();
            Console.WriteLine($"Rows with NULL CreatedAt: {nullCreatedAt}");
            
            command.CommandText = "SELECT COUNT(*) FROM TodoItems WHERE Priority IS NULL";
            var nullPriority = command.ExecuteScalar();
            Console.WriteLine($"Rows with NULL Priority: {nullPriority}");
            
            command.CommandText = "SELECT COUNT(*) FROM TodoItems WHERE Done IS NULL";
            var nullDone = command.ExecuteScalar();
            Console.WriteLine($"Rows with NULL Done: {nullDone}");
            
            Console.WriteLine("=== End Diagnosis ===");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during database diagnosis: {ex.Message}");
        }
    }

    private void FixNullValues()
    {
        try
        {
            // Fix NULL titles
            var command = _connection.CreateCommand();
            command.CommandText = "UPDATE TodoItems SET Title = 'Untitled Task' WHERE Title IS NULL";
            command.ExecuteNonQuery();
            
            // Fix NULL CreatedAt dates
            command = _connection.CreateCommand();
            command.CommandText = "UPDATE TodoItems SET CreatedAt = $now WHERE CreatedAt IS NULL";
            command.Parameters.AddWithValue("$now", DateTime.Now.ToString("o"));
            command.ExecuteNonQuery();
            
            // Fix NULL Priority values
            command = _connection.CreateCommand();
            command.CommandText = "UPDATE TodoItems SET Priority = 1 WHERE Priority IS NULL";
            command.ExecuteNonQuery();
            
            // Fix NULL Done values
            command = _connection.CreateCommand();
            command.CommandText = "UPDATE TodoItems SET Done = 0 WHERE Done IS NULL";
            command.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning: Could not fix NULL values: {ex.Message}");
        }
    }

    private void EnsureColumnsExist()
    {
        try
        {
            var command = _connection.CreateCommand();

            // Get existing columns
            command.CommandText = "PRAGMA table_info(TodoItems)";
            var existingColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    try
                    {
                        var columnNameOrdinal = 1;
                        if (!reader.IsDBNull(columnNameOrdinal))
                        {
                            var columnName = reader.GetString(columnNameOrdinal);
                            if (!string.IsNullOrWhiteSpace(columnName))
                            {
                                existingColumns.Add(columnName);
                            }
                        }
                    }
                    catch
                    {
                        // Skip this column if there's an error reading it
                        continue;
                    }
                }
            }

            // Add missing columns
            var columnsToAdd = new Dictionary<string, string>
            {
                ["Tags"] = "ALTER TABLE TodoItems ADD COLUMN Tags TEXT",
                ["Description"] = "ALTER TABLE TodoItems ADD COLUMN Description TEXT"
            };

            foreach (var (columnName, alterSql) in columnsToAdd)
            {
                if (!existingColumns.Contains(columnName))
                {
                    try
                    {
                        command = _connection.CreateCommand();
                        command.CommandText = alterSql;
                        command.ExecuteNonQuery();
                    }
                    catch
                    {
                        // Column might already exist or other error - continue
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning: Could not verify/add columns: {ex.Message}");
        }
    }

    public async Task<int> AddAsync(TodoItem item)
    {
        var command = _connection.CreateCommand();
        command.CommandText = """
            INSERT INTO TodoItems (Title, Project, Priority, Done, CreatedAt, DoneAt, DueDate, Tags, Description)
            VALUES ($title, $project, $priority, $done, $createdAt, $doneAt, $dueDate, $tags, $description);
            SELECT last_insert_rowid();
            """;

        command.Parameters.AddWithValue("$title", item.Title);
        command.Parameters.AddWithValue("$project", item.Project ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("$priority", (int)item.Priority);
        command.Parameters.AddWithValue("$done", item.Done ? 1 : 0);
        command.Parameters.AddWithValue("$createdAt", item.CreatedAt.ToString("o"));
        command.Parameters.AddWithValue("$doneAt", item.DoneAt?.ToString("o") ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("$dueDate", item.DueDate?.ToString("o") ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("$tags", item.Tags ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("$description", item.Description ?? (object)DBNull.Value);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task<List<TodoItem>> GetAllAsync()
    {
        try
        {
            var command = _connection.CreateCommand();
            command.CommandText = "SELECT * FROM TodoItems ORDER BY Done ASC, Priority DESC, DueDate ASC, Id ASC";

            var items = new List<TodoItem>();
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                try
                {
                    items.Add(ReadTodoItem(reader));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error reading task item: {ex.Message}");
                    Console.WriteLine($"Stack trace: {ex.StackTrace}");
                    // Skip this item and continue
                    continue;
                }
            }
            return items;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetAllAsync: {ex.Message}");
            return new List<TodoItem>();
        }
    }

    public async Task<TodoItem?> GetByIdAsync(int id)
    {
        try
        {
            var command = _connection.CreateCommand();
            command.CommandText = "SELECT * FROM TodoItems WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return ReadTodoItem(reader);
            }
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetByIdAsync: {ex.Message}");
            return null;
        }
    }

    public async Task<List<TodoItem>> SearchAsync(string searchTerm)
    {
        try
        {
            var command = _connection.CreateCommand();
            command.CommandText = """
                SELECT * FROM TodoItems 
                WHERE Title LIKE $term OR Project LIKE $term OR Description LIKE $term OR Tags LIKE $term
                ORDER BY Done ASC, Priority DESC, DueDate ASC
                """;
            command.Parameters.AddWithValue("$term", $"%{searchTerm}%");

            var items = new List<TodoItem>();
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                try
                {
                    items.Add(ReadTodoItem(reader));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error reading task in search: {ex.Message}");
                    continue;
                }
            }
            return items;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in SearchAsync: {ex.Message}");
            return new List<TodoItem>();
        }
    }

    public async Task<List<TodoItem>> GetFilteredAsync(bool? done = null, string? project = null, Priority? priority = null)
    {
        try
        {
            var command = _connection.CreateCommand();
            var conditions = new List<string>();

            if (done.HasValue)
            {
                conditions.Add("Done = $done");
                command.Parameters.AddWithValue("$done", done.Value ? 1 : 0);
            }

            if (!string.IsNullOrWhiteSpace(project))
            {
                conditions.Add("Project = $project COLLATE NOCASE");
                command.Parameters.AddWithValue("$project", project);
            }

            if (priority.HasValue)
            {
                conditions.Add("Priority = $priority");
                command.Parameters.AddWithValue("$priority", (int)priority.Value);
            }

            var whereClause = conditions.Count > 0 ? $"WHERE {string.Join(" AND ", conditions)}" : "";
            command.CommandText = $"SELECT * FROM TodoItems {whereClause} ORDER BY Done ASC, Priority DESC, DueDate ASC, Id ASC";

            var items = new List<TodoItem>();
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                try
                {
                    items.Add(ReadTodoItem(reader));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error reading filtered task: {ex.Message}");
                    continue;
                }
            }
            return items;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetFilteredAsync: {ex.Message}");
            return new List<TodoItem>();
        }
    }

    public async Task<bool> UpdateAsync(TodoItem item)
    {
        var command = _connection.CreateCommand();
        command.CommandText = """
            UPDATE TodoItems 
            SET Title = $title, 
                Project = $project, 
                Priority = $priority, 
                Done = $done, 
                DoneAt = $doneAt, 
                DueDate = $dueDate,
                Tags = $tags,
                Description = $description
            WHERE Id = $id
            """;

        command.Parameters.AddWithValue("$id", item.Id);
        command.Parameters.AddWithValue("$title", item.Title);
        command.Parameters.AddWithValue("$project", item.Project ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("$priority", (int)item.Priority);
        command.Parameters.AddWithValue("$done", item.Done ? 1 : 0);
        command.Parameters.AddWithValue("$doneAt", item.DoneAt?.ToString("o") ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("$dueDate", item.DueDate?.ToString("o") ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("$tags", item.Tags ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("$description", item.Description ?? (object)DBNull.Value);

        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var command = _connection.CreateCommand();
        command.CommandText = "DELETE FROM TodoItems WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);

        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<int> DeleteCompletedAsync()
    {
        var command = _connection.CreateCommand();
        command.CommandText = "DELETE FROM TodoItems WHERE Done = 1";
        return await command.ExecuteNonQueryAsync();
    }

    public async Task<Dictionary<string, int>> GetProjectStatsAsync()
    {
        var command = _connection.CreateCommand();
        command.CommandText = "SELECT Project, COUNT(*) as Count FROM TodoItems WHERE Project IS NOT NULL AND Project != '' GROUP BY Project ORDER BY Count DESC";

        var stats = new Dictionary<string, int>();
        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            if (!reader.IsDBNull(0))
            {
                var projectName = reader.GetString(0);
                var count = reader.GetInt32(1);
                stats[projectName] = count;
            }
        }
        return stats;
    }

    public async Task<(int total, int active, int completed, int overdue)> GetStatsAsync()
    {
        try
        {
            var command = _connection.CreateCommand();
            command.CommandText = """
                SELECT 
                    COUNT(*) as Total,
                    SUM(CASE WHEN Done = 0 THEN 1 ELSE 0 END) as Active,
                    SUM(CASE WHEN Done = 1 THEN 1 ELSE 0 END) as Completed,
                    SUM(CASE WHEN Done = 0 AND DueDate < $now THEN 1 ELSE 0 END) as Overdue
                FROM TodoItems
                """;
            command.Parameters.AddWithValue("$now", DateTime.Now.Date.ToString("o"));

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                try
                {
                    var total = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                    var active = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                    var completed = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
                    var overdue = reader.IsDBNull(3) ? 0 : reader.GetInt32(3);
                    
                    return (total, active, completed, overdue);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error reading stats values: {ex.Message}");
                    return (0, 0, 0, 0);
                }
            }
            return (0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetStatsAsync: {ex.Message}");
            return (0, 0, 0, 0);
        }
    }

    private static TodoItem ReadTodoItem(SqliteDataReader reader)
    {
        try
        {
            var item = new TodoItem();
            
            // Read Id
            try
            {
                item.Id = GetInt32OrDefault(reader, "Id", 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading Id: {ex.Message}");
                item.Id = 0;
            }
            
            // Read Title
            try
            {
                item.Title = GetStringOrNull(reader, "Title") ?? "Untitled Task";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading Title: {ex.Message}");
                item.Title = "Untitled Task";
            }
            
            // Read Project
            try
            {
                item.Project = GetStringOrNull(reader, "Project");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading Project: {ex.Message}");
                item.Project = null;
            }
            
            // Read Priority
            try
            {
                item.Priority = (Priority)GetInt32OrDefault(reader, "Priority", 1);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading Priority: {ex.Message}");
                item.Priority = Priority.Medium;
            }
            
            // Read Done
            try
            {
                item.Done = GetInt32OrDefault(reader, "Done", 0) == 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading Done: {ex.Message}");
                item.Done = false;
            }
            
            // Read CreatedAt
            try
            {
                item.CreatedAt = GetDateTimeOrDefault(reader, "CreatedAt");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading CreatedAt: {ex.Message}");
                item.CreatedAt = DateTime.Now;
            }
            
            // Read DoneAt
            try
            {
                item.DoneAt = GetDateTimeOrNull(reader, "DoneAt");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading DoneAt: {ex.Message}");
                item.DoneAt = null;
            }
            
            // Read DueDate
            try
            {
                item.DueDate = GetDateTimeOrNull(reader, "DueDate");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading DueDate: {ex.Message}");
                item.DueDate = null;
            }
            
            // Read Tags
            try
            {
                item.Tags = GetStringOrNull(reader, "Tags");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading Tags: {ex.Message}");
                item.Tags = null;
            }
            
            // Read Description
            try
            {
                item.Description = GetStringOrNull(reader, "Description");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading Description: {ex.Message}");
                item.Description = null;
            }
            
            return item;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Critical error in ReadTodoItem: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            
            // Return a minimal valid item
            return new TodoItem
            {
                Id = 0,
                Title = "Error Reading Task",
                CreatedAt = DateTime.Now,
                Priority = Priority.Medium,
                Done = false
            };
        }
    }

    private static int GetInt32OrDefault(SqliteDataReader reader, string columnName, int defaultValue)
    {
        try
        {
            var ordinal = reader.GetOrdinal(columnName);
            if (reader.IsDBNull(ordinal))
                return defaultValue;
            
            return reader.GetInt32(ordinal);
        }
        catch
        {
            return defaultValue;
        }
    }

    private static string? GetStringOrNull(SqliteDataReader reader, string columnName)
    {
        try
        {
            var ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
        }
        catch
        {
            return null;
        }
    }

    private static DateTime GetDateTimeOrDefault(SqliteDataReader reader, string columnName)
    {
        try
        {
            var ordinal = reader.GetOrdinal(columnName);
            if (reader.IsDBNull(ordinal))
                return DateTime.Now;
            
            var value = reader.GetString(ordinal);
            return DateTime.Parse(value);
        }
        catch
        {
            return DateTime.Now;
        }
    }

    private static DateTime? GetDateTimeOrNull(SqliteDataReader reader, string columnName)
    {
        try
        {
            var ordinal = reader.GetOrdinal(columnName);
            if (reader.IsDBNull(ordinal))
                return null;
            
            var value = reader.GetString(ordinal);
            return DateTime.Parse(value);
        }
        catch
        {
            return null;
        }
    }

    public void Dispose()
    {
        _connection?.Dispose();
    }
}

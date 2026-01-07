using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace mg3.vibe.Tools
{
    public class TodoItem
    {
        public string? Id { get; set; }
        public string? Content { get; set; }
        public string Status { get; set; } = "pending";
        public string Priority { get; set; } = "medium";
    }

    public class TodoTool : IVibeTool
    {
        private const string TodoFilePath = ".vibe/todos.json";
        
        public string Name => "todo";
        public string Description => "Manage a simple task list. Use action='read' to view, action='write' with complete list to update.";
        public string Permission { get; set; } = "always";
        public bool RequiresApproval => false;

        public async Task<string> ExecuteAsync(string[] args)
        {
            if (args == null || args.Length == 0)
            {
                throw new ArgumentException("Action is required (read or write)");
            }

            var action = args[0].ToLower();
            
            switch (action)
            {
                case "read":
                    return await ReadTodos();
                
                case "write":
                    if (args.Length < 2)
                    {
                        throw new ArgumentException("Todos list is required for write action");
                    }
                    var todosJson = args[1];
                    return await WriteTodos(todosJson);
                
                default:
                    throw new ArgumentException("Invalid action. Use 'read' or 'write'");
            }
        }

        private async Task<string> ReadTodos()
        {
            try
            {
                if (!File.Exists(TodoFilePath))
                {
                    return JsonSerializer.Serialize(new List<TodoItem>());
                }

                var json = await File.ReadAllTextAsync(TodoFilePath);
                return json;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to read todos: {ex.Message}");
            }
        }

        private async Task<string> WriteTodos(string todosJson)
        {
            try
            {
                // Ensure directory exists
                var directory = Path.GetDirectoryName(TodoFilePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                await File.WriteAllTextAsync(TodoFilePath, todosJson);
                return "Todos updated successfully";
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to write todos: {ex.Message}");
            }
        }
    }
}
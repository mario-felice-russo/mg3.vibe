using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Tomlyn;
using System.IO;

namespace mg3.vibe.Tools
{
    public class ToolManager
    {
        private readonly Dictionary<string, IVibeTool> _tools;
        private readonly Dictionary<string, string> _toolPermissions;
        private readonly PromptManager _promptManager;
        
        public ToolManager()
        {
            _tools = new Dictionary<string, IVibeTool>();
            _toolPermissions = new Dictionary<string, string>();
            _promptManager = new PromptManager();
            
            RegisterDefaultTools();
            LoadPermissionsFromConfig();
        }
        
        private void RegisterDefaultTools()
        {
            RegisterTool(new ReadFileTool());
            RegisterTool(new WriteFileTool());
            RegisterTool(new SearchReplaceTool());
            RegisterTool(new BashTool());
            RegisterTool(new GrepTool());
            RegisterTool(new TodoTool());
        }
        
        public void RegisterTool(IVibeTool tool)
        {
            _tools[tool.Name] = tool;
        }
        
        public IVibeTool GetTool(string name)
        {
            _tools.TryGetValue(name, out var tool);
            return tool;
        }
        
        public IEnumerable<IVibeTool> GetAllTools()
        {
            return _tools.Values;
        }
        
        private void LoadPermissionsFromConfig()
        {
            try
            {
                var configPath = Path.Combine(AppContext.BaseDirectory, "config.toml");
                if (File.Exists(configPath))
                {
                    var configContent = File.ReadAllText(configPath);
                    
                    // Simple parsing for permissions (for now)
                    var lines = configContent.Split(new[] {'\n'}, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var line in lines)
                    {
                        if (line.Trim().StartsWith("read_file") && line.Contains("permission"))
                        {
                            var parts = line.Split('=');
                            if (parts.Length > 1)
                            {
                                var permission = parts[1].Trim().Trim('"', '\'', ' ');
                                _toolPermissions["read_file"] = permission;
                            }
                        }
                        else if (line.Trim().StartsWith("write_file") && line.Contains("permission"))
                        {
                            var parts = line.Split('=');
                            if (parts.Length > 1)
                            {
                                var permission = parts[1].Trim().Trim('"', '\'', ' ');
                                _toolPermissions["write_file"] = permission;
                            }
                        }
                        else if (line.Trim().StartsWith("search_replace") && line.Contains("permission"))
                        {
                            var parts = line.Split('=');
                            if (parts.Length > 1)
                            {
                                var permission = parts[1].Trim().Trim('"', '\'', ' ');
                                _toolPermissions["search_replace"] = permission;
                            }
                        }
                        else if (line.Trim().StartsWith("bash") && line.Contains("permission"))
                        {
                            var parts = line.Split('=');
                            if (parts.Length > 1)
                            {
                                var permission = parts[1].Trim().Trim('"', '\'', ' ');
                                _toolPermissions["bash"] = permission;
                            }
                        }
                        else if (line.Trim().StartsWith("grep") && line.Contains("permission"))
                        {
                            var parts = line.Split('=');
                            if (parts.Length > 1)
                            {
                                var permission = parts[1].Trim().Trim('"', '\'', ' ');
                                _toolPermissions["grep"] = permission;
                            }
                        }
                        else if (line.Trim().StartsWith("todo") && line.Contains("permission"))
                        {
                            var parts = line.Split('=');
                            if (parts.Length > 1)
                            {
                                var permission = parts[1].Trim().Trim('"', '\'', ' ');
                                _toolPermissions["todo"] = permission;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not load tool permissions: {ex.Message}");
            }
        }
        
        public void ApplyPermissions()
        {
            foreach (var tool in _tools.Values)
            {
                if (_toolPermissions.TryGetValue(tool.Name, out var permission))
                {
                    tool.Permission = permission;
                }
            }
        }
        
        public async Task<string> ExecuteToolAsync(string toolName, string[] args)
        {
            var tool = GetTool(toolName);
            if (tool == null)
            {
                return $"Error: Tool '{toolName}' not found.";
            }
            
            if (tool.RequiresApproval)
            {
                // In a real implementation, this would prompt the user for approval
                Console.WriteLine($"[WARNING] Tool '{toolName}' requires approval. Auto-approving for testing.");
            }
            
            return await tool.ExecuteAsync(args);
        }
        
        public PromptManager GetPromptManager()
        {
            return _promptManager;
        }
        
        public async Task<string> GetSystemPromptAsync()
        {
            // Load system prompt ID from config
            string systemPromptId = "cli"; // default
            try
            {
                var configPath = Path.Combine(AppContext.BaseDirectory, ".vibe", "config.toml");
                if (File.Exists(configPath))
                {
                    var configContent = File.ReadAllText(configPath);
                    var lines = configContent.Split(new[] {'\n'}, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var line in lines)
                    {
                        if (line.Trim().StartsWith("system_prompt_id"))
                        {
                            var parts = line.Split('=');
                            if (parts.Length > 1)
                            {
                                systemPromptId = parts[1].Trim().Trim('"', '\'', ' ');
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not load system prompt ID: {ex.Message}");
            }
            
            // Get the prompt using PromptManager
            var promptContent = await _promptManager.GetPromptAsync(systemPromptId);
            if (promptContent != null)
            {
                return MarkdownParser.ParseMarkdown(promptContent);
            }
            
            return "Default system prompt: Mistral Vibe CLI interface ready.";
        }
    }
}
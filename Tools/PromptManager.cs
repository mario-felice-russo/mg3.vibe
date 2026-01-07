using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace mg3.vibe.Tools
{
    public class PromptManager
    {
        private readonly string _promptsDirectory;
        private readonly Dictionary<string, string> _promptsCache;
        
        public PromptManager(string promptsDirectory = null)
        {
            _promptsCache = new Dictionary<string, string>();
            
            // Use configured directory or default
            // Try to find the prompts directory relative to the current working directory
            string baseDir = AppContext.BaseDirectory;
            
            // Look for .vibe directory in parent directories
            string vibeDir = FindVibeDirectory(baseDir);
            if (vibeDir != null)
            {
                _promptsDirectory = Path.Combine(vibeDir, "prompts");
            }
            else
            {
                // Fallback to default location
                _promptsDirectory = promptsDirectory ?? Path.Combine(baseDir, ".vibe", "prompts");
            }
            
            // Ensure directory exists
            if (!Directory.Exists(_promptsDirectory))
            {
                Directory.CreateDirectory(_promptsDirectory);
            }
        }
        
        private string FindVibeDirectory(string startPath)
        {
            var currentPath = startPath;
            while (!string.IsNullOrEmpty(currentPath) && currentPath.Length >= 3) // Minimum path length
            {
                var vibePath = Path.Combine(currentPath, ".vibe");
                if (Directory.Exists(vibePath))
                {
                    return vibePath;
                }
                
                // Move up one directory
                var parent = Directory.GetParent(currentPath);
                if (parent == null)
                {
                    break;
                }
                currentPath = parent.FullName;
            }
            return null;
        }
        
        public string? GetPrompt(string promptId)
        {
            // Check cache first
            if (_promptsCache.TryGetValue(promptId, out var cachedPrompt))
            {
                return cachedPrompt;
            }
            
            // Try to load from file
            var promptPath = GetPromptPath(promptId);
            if (File.Exists(promptPath))
            {
                try
                {
                    var promptContent = File.ReadAllText(promptPath);
                    _promptsCache[promptId] = promptContent;
                    return promptContent;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Warning: Could not load prompt '{promptId}': {ex.Message}");
                    return null;
                }
            }
            
            Console.WriteLine($"Warning: Prompt '{promptId}' not found in {_promptsDirectory}");
            return null;
        }
        
        public async Task<string?> GetPromptAsync(string promptId)
        {
            return await Task.Run(() => GetPrompt(promptId));
        }
        
        public IEnumerable<string> ListAvailablePrompts()
        {
            if (!Directory.Exists(_promptsDirectory))
            {
                yield break;
            }
            
            var files = Directory.GetFiles(_promptsDirectory, "*.md");
            foreach (var file in files)
            {
                var fileName = Path.GetFileNameWithoutExtension(file);
                yield return fileName;
            }
        }
        
        public bool CreateCustomPrompt(string promptId, string content)
        {
            if (string.IsNullOrWhiteSpace(promptId) || string.IsNullOrWhiteSpace(content))
            {
                return false;
            }
            
            try
            {
                var promptPath = GetPromptPath(promptId);
                File.WriteAllText(promptPath, content);
                _promptsCache[promptId] = content;
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: Could not create prompt '{promptId}': {ex.Message}");
                return false;
            }
        }
        
        public bool DeleteCustomPrompt(string promptId)
        {
            if (string.IsNullOrWhiteSpace(promptId))
            {
                return false;
            }
            
            try
            {
                var promptPath = GetPromptPath(promptId);
                if (File.Exists(promptPath))
                {
                    File.Delete(promptPath);
                    _promptsCache.Remove(promptId);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: Could not delete prompt '{promptId}': {ex.Message}");
                return false;
            }
        }
        
        private string GetPromptPath(string promptId)
        {
            return Path.Combine(_promptsDirectory, $"{promptId}.md");
        }
        
        public string GetPromptsDirectory()
        {
            return _promptsDirectory;
        }
    }
}
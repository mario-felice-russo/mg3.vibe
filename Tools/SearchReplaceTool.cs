using System;
using System.IO;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace mg3.vibe.Tools
{
    public class SearchReplaceTool : IVibeTool
    {
        public string Name => "search_replace";
        public string Description => "Pattern-based file modifications";
        public string Permission { get; set; } = "ask";
        
        public bool RequiresApproval => Permission == "ask";
        
        public async Task<string> ExecuteAsync(string[] args)
        {
            if (args.Length < 3)
            {
                return "Error: File path, search pattern, and replacement are required.";
            }
            
            string filePath = args[0];
            string searchPattern = args[1];
            string replacement = args[2];
            
            try
            {
                // Check if file exists
                if (!File.Exists(filePath))
                {
                    return $"Error: File not found: {filePath}";
                }
                
                // Read file content
                string content = await File.ReadAllTextAsync(filePath);
                
                // Perform search and replace
                string modifiedContent = Regex.Replace(content, searchPattern, replacement);
                
                // Write back to file
                await File.WriteAllTextAsync(filePath, modifiedContent);
                
                return $"Successfully replaced {Regex.Matches(content, searchPattern).Count} occurrences in: {filePath}";
            }
            catch (Exception ex)
            {
                return $"Error performing search/replace: {ex.Message}";
            }
        }
    }
}
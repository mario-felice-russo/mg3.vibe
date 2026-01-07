using System;
using System.IO;
using System.Threading.Tasks;

namespace mg3.vibe.Tools
{
    public class WriteFileTool : IVibeTool
    {
        public string Name => "write_file";
        public string Description => "Create or overwrite files safely";
        public string Permission { get; set; } = "ask";
        
        public bool RequiresApproval => Permission == "ask";
        
        public async Task<string> ExecuteAsync(string[] args)
        {
            if (args.Length < 2)
            {
                return "Error: File path and content are required.";
            }
            
            string filePath = args[0];
            string content = args[1];
            bool overwrite = args.Length > 2 && bool.TryParse(args[2], out bool parsedOverwrite) && parsedOverwrite;
            
            try
            {
                // Check if file exists and overwrite is false
                if (File.Exists(filePath) && !overwrite)
                {
                    return $"Error: File already exists: {filePath}. Use overwrite=true to replace.";
                }
                
                // Ensure directory exists
                string directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                
                // Write file
                await File.WriteAllTextAsync(filePath, content);
                
                return $"Successfully wrote file: {filePath}";
            }
            catch (Exception ex)
            {
                return $"Error writing file: {ex.Message}";
            }
        }
    }
}
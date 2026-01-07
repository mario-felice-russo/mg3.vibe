using System;
using System.IO;
using System.Threading.Tasks;

namespace mg3.vibe.Tools
{
    public class ReadFileTool : IVibeTool
    {
        public string Name => "read_file";
        public string Description => "Read file contents with line range support";
        public string Permission { get; set; } = "always";
        
        public bool RequiresApproval => Permission == "ask";
        
        public async Task<string> ExecuteAsync(string[] args)
        {
            if (args.Length < 1)
            {
                return "Error: File path is required.";
            }
            
            string filePath = args[0];
            int offset = 0;
            int? limit = null;
            
            // Parse optional parameters
            if (args.Length > 1 && int.TryParse(args[1], out int parsedOffset))
            {
                offset = parsedOffset;
            }
            
            if (args.Length > 2 && int.TryParse(args[2], out int parsedLimit))
            {
                limit = parsedLimit;
            }
            
            try
            {
                // Check if file exists
                if (!File.Exists(filePath))
                {
                    return $"Error: File not found: {filePath}";
                }
                
                // Read all lines
                string[] allLines = await File.ReadAllLinesAsync(filePath);
                
                // Apply offset
                if (offset >= allLines.Length)
                {
                    return "Warning: Offset exceeds file length.";
                }
                
                // Apply limit
                int endIndex = limit.HasValue ? Math.Min(offset + limit.Value, allLines.Length) : allLines.Length;
                string[] resultLines = new string[endIndex - offset];
                Array.Copy(allLines, offset, resultLines, 0, resultLines.Length);
                
                return string.Join("\n", resultLines);
            }
            catch (Exception ex)
            {
                return $"Error reading file: {ex.Message}";
            }
        }
    }
}
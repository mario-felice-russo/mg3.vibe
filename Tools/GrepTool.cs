using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace mg3.vibe.Tools
{
    public class GrepTool : IVibeTool
    {
        public string Name => "grep";
        public string Description => "Recursively search files for a regex pattern using ripgrep (rg) or grep.";
        public string Permission { get; set; } = "always";
        public bool RequiresApproval => false;

        public async Task<string> ExecuteAsync(string[] args)
        {
            if (args == null || args.Length < 2)
            {
                throw new ArgumentException("Pattern and path are required");
            }

            var pattern = args[0];
            var path = args[1];
            var maxMatches = args.Length > 2 ? args[2] : null;
            var useDefaultIgnore = args.Length > 3 ? bool.Parse(args[3]) : true;

            // Try to use ripgrep first, fall back to findstr on Windows
            var grepCommand = "findstr";
            var grepArgs = $"/s /i \"{pattern}\" \"{path}\"";

            if (maxMatches != null)
            {
                grepArgs += $" --max-count {maxMatches}";
            }

            if (!useDefaultIgnore)
            {
                grepArgs += " --no-ignore";
            }

            using (var process = new Process())
            {
                process.StartInfo.FileName = grepCommand;
                process.StartInfo.Arguments = grepArgs;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.CreateNoWindow = true;

                try
                {
                    process.Start();
                    await process.WaitForExitAsync();

                    var output = await process.StandardOutput.ReadToEndAsync();
                    var error = await process.StandardError.ReadToEndAsync();

                    if (process.ExitCode != 0)
                    {
                        // If findstr fails, try with regular find
                        if (grepCommand == "findstr")
                        {
                            grepCommand = "find";
                            grepArgs = $"/i \"{pattern}\" \"{path}\"";

                            process.StartInfo.FileName = grepCommand;
                            process.StartInfo.Arguments = grepArgs;
                            process.Start();
                            await process.WaitForExitAsync();
                            output = await process.StandardOutput.ReadToEndAsync();
                            error = await process.StandardError.ReadToEndAsync();
                        }
                    }

                    if (process.ExitCode != 0)
                    {
                        throw new Exception($"Search failed: {error}");
                    }

                    return output;
                }
                catch (Exception ex)
                {
                    throw new Exception($"Search failed: {ex.Message}");
                }
            }
        }
    }
}
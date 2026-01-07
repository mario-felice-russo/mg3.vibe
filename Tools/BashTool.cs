using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace mg3.vibe.Tools
{
    public class BashTool : IVibeTool
    {
        public string Name => "bash";
        public string Description => "Run a one-off shell command and capture its output.";
        public string Permission { get; set; } = "ask";
        public bool RequiresApproval => true;

        public async Task<string> ExecuteAsync(string[] args)
        {
            if (args == null || args.Length == 0)
            {
                throw new ArgumentException("Command cannot be empty");
            }

            var command = args[0];
            var timeout = args.Length > 1 ? int.Parse(args[1]) : (int?)null;

            using (var process = new Process())
            {
                process.StartInfo.FileName = "cmd.exe";
                process.StartInfo.Arguments = $"/c {command}";
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.CreateNoWindow = true;

                process.Start();

                if (timeout.HasValue)
                {
                    await process.WaitForExitAsync(new System.Threading.CancellationTokenSource(timeout.Value).Token);
                }
                else
                {
                    await process.WaitForExitAsync();
                }

                var output = await process.StandardOutput.ReadToEndAsync();
                var error = await process.StandardError.ReadToEndAsync();

                if (process.ExitCode != 0)
                {
                    throw new Exception($"Command failed with exit code {process.ExitCode}: {error}");
                }

                return output;
            }
        }
    }
}
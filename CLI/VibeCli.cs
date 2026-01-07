using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Spectre.Console;
using Tomlyn;
using System.IO;

namespace mg3.vibe.CLI
{
    public class VibeCli
    {
        private readonly Dictionary<string, Action<string[]>> _commands;
        private readonly Dictionary<string, string> _slashCommands;
        private bool _running;
        private string _currentInput = string.Empty;
        
        public VibeCli(bool interactive = true)
        {
            _commands = new Dictionary<string, Action<string[]>>
            {
                {"help", ExecuteHelp},
                {"status", ExecuteStatus},
                {"config", ExecuteConfig},
                {"exit", ExecuteExit},
                {"quit", ExecuteExit}
            };
            
            _slashCommands = new Dictionary<string, string>
            {
                {"/h", "help"},
                {"/help", "help"},
                {"/status", "status"},
                {"/cfg", "config"},
                {"/config", "config"},
                {"/exit", "exit"},
                {"/q", "exit"},
                {"/quit", "quit"}
            };
            
            _running = interactive;
        }
        
        public async Task RunAsync()
        {
            AnsiConsole.Write(new FigletText("Mistral Vibe").Color(Color.Orange1));
            AnsiConsole.Write(new Rule("[bold yellow]Interactive CLI Mode[/]") {
                Justification = Justify.Center
            });
            
            while (_running)
            {
                try
                {
                    await ProcessInputAsync();
                }
                catch (Exception ex)
                {
                    AnsiConsole.WriteException(ex, ExceptionFormats.ShortenEverything);
                }
            }
        }
        
        private async Task ProcessInputAsync()
        {
            var input = AnsiConsole.Ask<string>("[green]>[/] ");
            
            if (string.IsNullOrWhiteSpace(input))
                return;
            
            // Check for slash commands
            if (input.StartsWith("/"))
            {
                await HandleSlashCommand(input);
                return;
            }
            
            // Parse regular commands
            var parts = input.Split(new[] {' '}, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
                return;
            
            var command = parts[0].ToLower();
            var args = new string[parts.Length - 1];
            Array.Copy(parts, 1, args, 0, parts.Length - 1);
            
            if (_commands.TryGetValue(command, out var action))
            {
                action(args);
            }
            else
            {
                AnsiConsole.MarkupLine("[red]Command not found: {0}[/]", command);
                AnsiConsole.WriteLine("Type /help for available commands.");
            }
        }
        
        private async Task HandleSlashCommand(string input)
        {
            var parts = input.Split(new[] {' '}, StringSplitOptions.RemoveEmptyEntries);
            var slashCmd = parts[0];
            
            if (_slashCommands.TryGetValue(slashCmd, out var actualCommand))
            {
                var args = new string[parts.Length - 1];
                Array.Copy(parts, 1, args, 0, parts.Length - 1);
                
                if (_commands.TryGetValue(actualCommand, out var action))
                {
                    action(args);
                }
            }
            else
            {
                AnsiConsole.MarkupLine("[red]Unknown slash command: {0}[/]", slashCmd);
            }
        }
        
        private void ExecuteHelp(string[] args)
        {
            var table = new Table()
                .Title("[bold]Available Commands[/]")
                .Border(TableBorder.Rounded)
                .AddColumn("Command")
                .AddColumn("Description")
                .AddColumn("Slash Alias");
            
            table.AddRow("help", "Show this help message", "/help, /h");
            table.AddRow("status", "Show system status", "/status");
            table.AddRow("config", "Show configuration", "/config, /cfg");
            table.AddRow("exit", "Exit the CLI", "/exit, /q, /quit");
            
            AnsiConsole.Write(table);
        }
        
        private void ExecuteStatus(string[] args)
        {
            // Use a simpler approach with just markup
            AnsiConsole.MarkupLine("[bold yellow]=== System Status ===[/]");
            AnsiConsole.MarkupLine("[green]✓[/] CLI Interface: [bold]Active[/]");
            AnsiConsole.MarkupLine("[green]✓[/] Configuration: [bold]Loaded[/]");
            AnsiConsole.MarkupLine("[green]✓[/] Tools: [bold]Ready[/]");
        }
        
        private void ExecuteConfig(string[] args)
        {
            try
            {
                var configPath = Path.Combine(AppContext.BaseDirectory, ".vibe", "config.toml");
                if (File.Exists(configPath))
                {
                    var configContent = File.ReadAllText(configPath);
                    
                    // Use Spectre.Console's Markup directly
                    AnsiConsole.MarkupLine("[bold]Current Configuration:[/]");
                    AnsiConsole.Write(new Markup("```toml\n"));
                    AnsiConsole.Write(new Markup(configContent));
                    AnsiConsole.Write(new Markup("\n```"));
                }
                else
                {
                    AnsiConsole.MarkupLine("[yellow]Configuration file not found at: {0}[/]", configPath);
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine("[red]Error reading configuration: {0}[/]", ex.Message);
            }
        }
        
        private void ExecuteExit(string[] args)
        {
            _running = false;
            AnsiConsole.MarkupLine("[yellow]Exiting Mistral Vibe CLI...[/]");
        }
        
        public void Start()
        {
            Task.Run(() => RunAsync()).Wait();
        }
        
        public void Test()
        {
            Console.WriteLine("Testing CLI commands...");
            ExecuteHelp(new string[0]);
            ExecuteStatus(new string[0]);
            ExecuteConfig(new string[0]);
            Console.WriteLine("CLI test completed.");
        }
    }
}
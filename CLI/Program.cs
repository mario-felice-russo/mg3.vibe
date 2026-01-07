using System;
using System.Threading.Tasks;
using mg3.vibe.CLI;

namespace mg3.vibe.CLI
{
    class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                Console.WriteLine("Starting Mistral Vibe CLI...");
                
                var cli = new VibeCli();
                await cli.RunAsync();
                
                Console.WriteLine("Mistral Vibe CLI terminated.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Environment.Exit(1);
            }
        }
    }
}
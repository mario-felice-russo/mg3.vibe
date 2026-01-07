using System;
using mg3.vibe.CLI;

namespace mg3.vibe.CLI.Test
{
    class TestProgram
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Starting Mistral Vibe CLI Test...");
            
            var cli = new VibeCli(false); // Non-interactive mode
            cli.Test();
            
            Console.WriteLine("Test completed successfully!");
        }
    }
}
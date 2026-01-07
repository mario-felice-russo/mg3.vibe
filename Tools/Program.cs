using System;
using System.Threading.Tasks;

namespace mg3.vibe.Tools
{
    class Program
    {
        static async Task Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "TestPromptManager.TestPromptSystem")
            {
                await TestPromptManager.TestPromptSystem();
                return;
            }
            
            // Default test
            await TestTools.TestAllTools();
        }
    }
}
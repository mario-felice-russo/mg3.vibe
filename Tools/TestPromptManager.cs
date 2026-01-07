using System;
using System.Threading.Tasks;

namespace mg3.vibe.Tools
{
    public class TestPromptManager
    {
        public static async Task TestPromptSystem()
        {
            Console.WriteLine("=== Testing Prompt Manager ===");
            
            var promptManager = new PromptManager();
            
            // Test 1: List available prompts
            Console.WriteLine("\nAvailable prompts:");
            var prompts = promptManager.ListAvailablePrompts();
            foreach (var prompt in prompts)
            {
                Console.WriteLine($"  - {prompt}");
            }
            
            // Test 2: Load default prompt
            Console.WriteLine("\nLoading 'cli' prompt:");
            var cliPrompt = await promptManager.GetPromptAsync("cli");
            if (cliPrompt != null)
            {
                Console.WriteLine("✓ CLI prompt loaded successfully");
                Console.WriteLine($"Length: {cliPrompt.Length} characters");
            }
            else
            {
                Console.WriteLine("✗ CLI prompt not found");
            }
            
            // Test 3: Load custom prompt
            Console.WriteLine("\nLoading 'custom' prompt:");
            var customPrompt = await promptManager.GetPromptAsync("custom");
            if (customPrompt != null)
            {
                Console.WriteLine("✓ Custom prompt loaded successfully");
                Console.WriteLine($"Length: {customPrompt.Length} characters");
            }
            else
            {
                Console.WriteLine("✗ Custom prompt not found");
            }
            
            // Test 4: Test markdown parsing
            Console.WriteLine("\nTesting markdown parsing:");
            var testMarkdown = "# Test Header\n\nThis is **bold** and this is *italic*.\n\n- List item 1\n- List item 2";
            var parsed = MarkdownParser.ParseMarkdown(testMarkdown);
            Console.WriteLine("Original:");
            Console.WriteLine(testMarkdown);
            Console.WriteLine("\nParsed:");
            Console.WriteLine(parsed);
            
            // Test 5: Test ToolManager integration
            Console.WriteLine("\nTesting ToolManager integration:");
            var toolManager = new ToolManager();
            var systemPrompt = await toolManager.GetSystemPromptAsync();
            Console.WriteLine("System prompt loaded:");
            Console.WriteLine(systemPrompt.Substring(0, Math.Min(200, systemPrompt.Length)) + "...");
            
            Console.WriteLine("\n=== Prompt Manager Test Complete ===");
        }
    }
}
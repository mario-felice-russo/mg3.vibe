using System;
using System.Threading.Tasks;

namespace mg3.vibe.Tools
{
    class TestTools
    {
        public static async Task TestAllTools()
        {
            Console.WriteLine("Testing Mistral Vibe Tools...\n");
            
            var toolManager = new ToolManager();
            toolManager.ApplyPermissions();
            
            // Test 1: List all tools
            Console.WriteLine("=== Available Tools ===");
            foreach (var tool in toolManager.GetAllTools())
            {
                Console.WriteLine($"{tool.Name}: {tool.Description} (Permission: {tool.Permission})");
            }
            Console.WriteLine();
            
            // Test 2: Test read_file tool
            Console.WriteLine("=== Testing read_file tool ===");
            var readResult = await toolManager.ExecuteToolAsync("read_file", new[] {"config.toml"});
            Console.WriteLine(readResult);
            Console.WriteLine();
            
            // Test 2b: Test bash tool
            Console.WriteLine("=== Testing bash tool ===");
            var bashResult = await toolManager.ExecuteToolAsync("bash", new[] {"echo 'Hello from bash'"});
            Console.WriteLine(bashResult);
            Console.WriteLine();
            
            // Test 2c: Test grep tool
            Console.WriteLine("=== Testing grep tool ===");
            var grepResult = await toolManager.ExecuteToolAsync("grep", new[] {"Mistral", "config.toml", "5", "true"});
            Console.WriteLine(grepResult);
            Console.WriteLine();
            
            // Test 2d: Test todo tool (read)
            Console.WriteLine("=== Testing todo tool (read) ===");
            var todoReadResult = await toolManager.ExecuteToolAsync("todo", new[] {"read"});
            Console.WriteLine(todoReadResult);
            Console.WriteLine();
            
            // Test 3: Test write_file tool
            Console.WriteLine("=== Testing write_file tool ===");
            var testFile = "test_file.txt";
            var writeResult = await toolManager.ExecuteToolAsync("write_file", new[] {testFile, "Hello, Mistral Vibe!"});
            Console.WriteLine(writeResult);
            Console.WriteLine();
            
            // Test 4: Test search_replace tool
            Console.WriteLine("=== Testing search_replace tool ===");
            var replaceResult = await toolManager.ExecuteToolAsync("search_replace", new[] {testFile, "Hello", "Ciao"});
            Console.WriteLine(replaceResult);
            Console.WriteLine();
            
            // Test 5: Verify the replacement
            Console.WriteLine("=== Verifying replacement ===");
            var verifyResult = await toolManager.ExecuteToolAsync("read_file", new[] {testFile});
            Console.WriteLine(verifyResult);
            Console.WriteLine();
            
            // Cleanup
            if (File.Exists(testFile))
            {
                File.Delete(testFile);
                Console.WriteLine("Cleanup: Test file deleted.");
            }
            
            Console.WriteLine("\nAll tests completed!");
        }
    }
}
using System;
using System.Text;
using System.Text.RegularExpressions;

namespace mg3.vibe.Tools
{
    public static class MarkdownParser
    {
        public static string ParseMarkdown(string markdownContent)
        {
            if (string.IsNullOrWhiteSpace(markdownContent))
            {
                return markdownContent;
            }
            
            var result = new StringBuilder(markdownContent);
            
            // Parse headers
            result.Replace("# ", "\n=== ");
            result.Replace("## ", "\n== ");
            result.Replace("### ", "\n= ");
            
            // Parse bold
            result.Replace("**", "");
            result.Replace("__", "");
            
            // Parse italic
            result.Replace("*", "");
            result.Replace("_", "");
            
            // Parse code blocks
            result.Replace("```", "\n[CODE]\n");
            
            // Parse lists
            result.Replace("- ", "  • ");
            result.Replace("* ", "  • ");
            
            // Parse links (simple)
            var linkPattern = @"\[([^\]]+)\]\(([^\)]+)\)";
            var linkMatch = Regex.Match(markdownContent, linkPattern);
            if (linkMatch.Success)
            {
                result.Replace(linkMatch.Value, 
                              linkMatch.Groups[1].Value + " (" + 
                              linkMatch.Groups[2].Value + ")");
            }
            
            // Clean up multiple newlines
            result.Replace("\n\n\n", "\n\n");
            
            return result.ToString().Trim();
        }
        
        public static string ParseMarkdownSimple(string markdownContent)
        {
            if (string.IsNullOrWhiteSpace(markdownContent))
            {
                return markdownContent;
            }
            
            // Simple parsing - just remove markdown syntax
            var result = markdownContent
                .Replace("#", "")
                .Replace("*", "")
                .Replace("_", "")
                .Replace("`", "")
                .Replace("-", "")
                .Replace("[", "")
                .Replace("]", "")
                .Replace("(", "")
                .Replace(")", "");
            
            return result.Trim();
        }
    }
}
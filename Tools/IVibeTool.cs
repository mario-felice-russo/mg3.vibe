using System.Threading.Tasks;

namespace mg3.vibe.Tools
{
    public interface IVibeTool
    {
        string Name { get; }
        string Description { get; }
        string Permission { get; set; }
        
        Task<string> ExecuteAsync(string[] args);
        bool RequiresApproval { get; }
    }
}
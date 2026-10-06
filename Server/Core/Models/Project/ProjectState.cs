namespace Core.Models;

public class ProjectState
{
    public Guid ProjectId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Images { get; set; } = [];
    public string Url { get; set; } = string.Empty;
    public string Service { get; set; } = string.Empty;
    
    public HashSet<string> Tools { get; set; } = new(StringComparer.Ordinal);
    public int? ToolsMessageId { get; set; }

    
    public int Progress { get; set; }

    public ProjectStep Step { get; set; }
    public ProjectEditStep EditStep { get; set; }

    public ProjectType Type { get; set; }
}
namespace Core.Models;

public class Projects
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Images { get; set; } = [];
    public string Url { get; set; } = string.Empty;
    public string Service { get; set; } = string.Empty;

    public List<string> Tools { get; set; } = [];

    
    public int progress { get; set; } = 0;
    
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    
}
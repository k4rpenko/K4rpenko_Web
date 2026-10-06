namespace Core.Models;

public class PostState
{
    public Guid? PostId { get; set; }
    
    public string? Title { get; set; }
    public string? Content { get; set; }
    public string Url { get; set; }
    public string? Image { get; set; }
    public string? SocialNetwork { get; set; }

    public PostStep Step { get; set; }
    public PostEditStep EditStep { get; set; }
    
    public PostType Type { get; set; }
    
}
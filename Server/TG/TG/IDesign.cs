using Core.Models;

namespace TG.logic;

public interface IDesign
{
    Task<string> ShowPost(Post post);
    Task<string> ShowProject(Projects project);
    Task<string> ShowImagesProject(string image);
    
}
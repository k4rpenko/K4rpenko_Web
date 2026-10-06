using Core.Models;
using DALPostgresSQL;
using Microsoft.EntityFrameworkCore;

namespace Applications;

public class PostService : IPostService
{
    private readonly AppDbContext _context;
    
    public PostService(AppDbContext context)
    {
        _context = context;
    }


    public async Task<bool> Delete(string id)
    {
        if (string.IsNullOrEmpty(id)) return false;

        var data = await _context.Post.FirstOrDefaultAsync(x => x.Id.ToString() == id);

        if (data == null) return false;

        _context.Post.Remove(data);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> Active(string id)
    {
        if (string.IsNullOrEmpty(id)) return false;

        var data = await _context.Post.FirstOrDefaultAsync(x => x.Id.ToString() == id);

        if (data == null) return false;

        data.IsActive = !data.IsActive;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> Add(Post data)
    {
        if (data == null) return false;
        
        await _context.Post.AddAsync(data);
        await _context.SaveChangesAsync();
        
        return true;
    }

    public async Task<bool> Update(Post data)
    {
        var post = await _context.Post.FirstOrDefaultAsync(x => x.Id ==  data.Id);

        if (post == null)
            return false;

        post.Title = data.Title;
        post.Content = data.Content;
        post.Platform = data.Platform;
        post.Url = data.Url;
        post.Image = data.Image;
        post.IsActive = data.IsActive;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<Post>> Get()
    {
        return await _context.Post.ToListAsync();
    }

    public async Task<Post> GetById(string id)
    {
        if (id == null) return null;

        return await _context.Post.FirstOrDefaultAsync(x => x.Id.ToString() == id);
    }

    public async Task<bool> Change(Post data)
    {
        if (data == null) return false;
        
        await _context.Post.AddAsync(data);
        await _context.SaveChangesAsync();
        
        return true;
    }
}
using Core.Models;
using DALPostgresSQL;
using Microsoft.EntityFrameworkCore;

namespace Applications;

public class ProjectService : IProjectsService
{
    private readonly AppDbContext _context;
    
    public ProjectService(AppDbContext context)
    {
        _context = context;
    }


    public async Task<bool> Delete(string id)
    {
        if (string.IsNullOrEmpty(id)) return false;

        var data = await _context.Projects.FirstOrDefaultAsync(x => x.Id.ToString() == id);

        if (data == null) return false;

        _context.Projects.Remove(data);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> Active(string id)
    {
        if (string.IsNullOrEmpty(id)) return false;

        var data = await _context.Projects.FirstOrDefaultAsync(x => x.Id.ToString() == id);

        if (data == null) return false;

        data.IsActive = !data.IsActive;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> Add(Projects data)
    {
        if (data == null) return false;
        
        await _context.Projects.AddAsync(data);
        await _context.SaveChangesAsync();
        
        return true;
    }

    public async Task<bool> Update(Projects data)
    {
        var project = await _context.Projects.FindAsync(data.Id);

        if (project == null)
            return false;

        project.Name = data.Name;
        project.Description = data.Description;
        project.progress = data.progress;
        project.Images = data.Images;
        project.Url = data.Url;
        project.Tools = data.Tools;
        project.Service = data.Service;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<Projects>> Get()
    {
        return await _context.Projects.ToListAsync();
    }
    
    public async Task<Projects> GetById(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;

        return await _context.Projects.FirstOrDefaultAsync(x => x.Id.ToString() == id);
    }

    
    public async Task<bool> Change(Projects data)
    {
        if (data == null) return false;
        
        await _context.Projects.AddAsync(data);
        await _context.SaveChangesAsync();
        
        return true;
    }
}
using Core.Models;
using Microsoft.AspNetCore.Mvc;
using Telegram.Bot;

namespace Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class Home : Controller
{
    private readonly ILogger<Home> _logger;
    private readonly IPostService _postService;
    private readonly IProjectsService _projectsService;

    public Home(ILogger<Home> logger, IPostService postService,  IProjectsService projectsService)
    {
        _logger = logger;
        _postService = postService;
        _projectsService = projectsService;
    }

    [HttpGet("post")]
    public async Task<IActionResult> GetPost()
    {
        try
        {
            var posts = await _postService.Get();
            
            return Ok(new { posts = posts });
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500);
        }
    }
    
    [HttpGet("project")]
    public async Task<IActionResult> GetProject()
    {
        try
        {
            var project = await _projectsService.Get();
            
            return Ok(new { projects = project });
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500);
        }
    }
    
    [HttpGet("project/{id}")]
    public async Task<IActionResult> GetProjectById(string id)
    {
        try
        {
            var project = await _projectsService.GetById(id);

            if (project == null) return NotFound();

            return Ok(new { project = project });
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return StatusCode(500);
        }
    }

}
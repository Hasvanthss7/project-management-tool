using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Api.Data;
using ProjectManagement.Api.DTOs;
using ProjectManagement.Api.Models;
using Microsoft.AspNetCore.Authorization;

namespace ProjectManagement.Api.Controllers
{
    
  [ApiController]
  [Route("api/[controller]")]
  public class ProjectController : ControllerBase
  {
    private readonly AppDbContext _context;
    public ProjectController(AppDbContext context)
    {
      _context = context;
    }
[HttpPost]
public async Task<IActionResult> CreateProject(CreateProjectDto dto)
{
    var userExists = await _context.Users.AnyAsync(u => u.Id == dto.CreatedBy);

    if (!userExists)
        return BadRequest("Creator user does not exist");

    var project = new Project
    {
        Name = dto.Name,
        Description = dto.Description,
        CreatedBy = dto.CreatedBy
    };

    _context.Projects.Add(project);
    await _context.SaveChangesAsync();

    return Ok(new ProjectDto
    {
        Id = project.Id,
        Name = project.Name,
        Description = project.Description,
        CreatedBy = project.CreatedBy
    });
}
 [HttpGet]
public async Task<IActionResult> GetProjects()
{
    var projects = await _context.Projects
        .Select(p => new ProjectDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            CreatedBy = p.CreatedBy
        })
        .ToListAsync();

    return Ok(projects);
}
[HttpGet("{id}")]
public async Task<IActionResult> GetProject(int id)
{
    var project = await _context.Projects
        .Where(p => p.Id == id)
        .Select(p => new ProjectDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            CreatedBy = p.CreatedBy
        })
        .FirstOrDefaultAsync();

    if (project == null)
        return NotFound();

    return Ok(project);
}
    [HttpPut("{id}")]
public async Task<IActionResult> UpdateProject(int id, UpdateProjectDto dto)
{
    var project = await _context.Projects.FindAsync(id);

    if (project == null)
        return NotFound();

    project.Name = dto.Name;
    project.Description = dto.Description;
    project.CreatedBy = dto.CreatedBy;

    await _context.SaveChangesAsync();

    return Ok(new ProjectDto
    {
        Id = project.Id,
        Name = project.Name,
        Description = project.Description,
        CreatedBy = project.CreatedBy
    });
}
[HttpDelete("{id}")]
public async Task<IActionResult> DeleteProject(int id)
{
    var project = await _context.Projects.FindAsync(id);

    if (project == null)
        return NotFound();

    _context.Projects.Remove(project);
    await _context.SaveChangesAsync();

    return Ok(new
    {
        Message = "Project deleted successfully",
        ProjectId = id
    });
}
  }
}
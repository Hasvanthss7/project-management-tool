using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Api.Data;
using ProjectManagement.Api.Models;

namespace ProjectManagement.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class ProjectMembersController : ControllerBase
  {
    private readonly AppDbContext _context;
    public ProjectMembersController(AppDbContext context)
    {
      _context = context;
    }
    [HttpPost]
    public async Task<IActionResult> AddMember(ProjectMember member)
    {
      var projectExists = await _context.Projects.AnyAsync(p => p.Id == member.ProjectId);
      var userExists = await _context.Users.AnyAsync(u => u.Id == member.UserId);

      if(!projectExists || !userExists)
      return BadRequest("Invalid Project or User");

      var alreadyMember = await _context.ProjectMembers.AnyAsync(pm => pm.ProjectId == member.ProjectId && pm.UserId == member.UserId);

      if(alreadyMember)
      return BadRequest("User already in Project");

      _context.ProjectMembers.Add(member);
      await _context.SaveChangesAsync();

      return Ok(member);
    }
    [HttpGet("project/{projectId}")]
    public async Task<IActionResult> GetProjectMembers(int projectId)
    {
      var members = await _context.ProjectMembers.Where(pm => pm.ProjectId == projectId).ToListAsync();
      
      return Ok(members);
    } 
    [HttpDelete]
public async Task<IActionResult> RemoveMember(int projectId, int userId)
{
    var member = await _context.ProjectMembers
        .FirstOrDefaultAsync(pm => pm.ProjectId == projectId && pm.UserId == userId);

    if (member == null)
        return NotFound("Member not found in project");

    _context.ProjectMembers.Remove(member);
    await _context.SaveChangesAsync();

    return Ok("Member removed");
}
  }
}
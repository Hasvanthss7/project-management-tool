using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Api.Data;
using ProjectManagement.Api.Models;
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Api.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ProjectManagement.Api.Controllers
{
  [ApiController]
  [Route("Api/[Controller]")]
 public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public UsersController(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    
  [HttpPost]
public async Task<IActionResult> CreateUser(CreateUserDto dto)
{
    var user = new User
    {
        Name = dto.Name,
        Email = dto.Email,
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
    };

    _context.Users.Add(user);
    await _context.SaveChangesAsync();

    return Ok(new UserDto
    {
        Id = user.Id,
        Name = user.Name,
        Email = user.Email
    });
}
    [HttpGet]
    public async Task<IActionResult> GetUsers()
{
    var users = await _context.Users.Select(u => new UserDto
    {
      Id = u.Id,
      Name = u.Name,
      Email = u.Email
    }).ToListAsync();

    return Ok(users);
}
[HttpGet("{id}")]
public async Task<IActionResult> GetUser(int id)
    {
      var user = await _context.Users.Where(u => u.Id == id).Select(u => new UserDto
      {
        Id = u.Id,
        Name = u.Name,
        Email = u.Email

      }).FirstOrDefaultAsync();

      if(user == null)
      return NotFound();  
      
      return Ok(user);
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
      var user = await _context.Users.FindAsync(id);
      if(user == null)
      return NotFound();
      
      _context.Users.Remove(user);
      await _context.SaveChangesAsync();
      return Ok("User deleted");
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, UpdateUserDto dto)
    {

      var user = await _context.Users.FindAsync(id);

      if(user == null)
      return NotFound();

      user.Name = dto.Name;
      user.Email = dto.Email;

      await _context.SaveChangesAsync();

      return Ok(new UserDto
      {
        Id = user.Id,
        Name = user.Name,
        Email = user.Email
      });
    }
[HttpPost("login")]
public async Task<IActionResult> Login(LoginDto dto)
{
    var user = await _context.Users
        .FirstOrDefaultAsync(u => u.Email == dto.Email);

    if (user == null)
        return BadRequest("Invalid credentials");

    var validPassword = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);

    if (!validPassword)
        return BadRequest("Invalid credentials");

    var jwtSettings = _configuration.GetSection("Jwt");
    var key = Encoding.ASCII.GetBytes(jwtSettings["Key"]!);

    var tokenHandler = new JwtSecurityTokenHandler();

    var tokenDescriptor = new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity(new[]
        {
            new Claim("userId", user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email)
        }),
        Expires = DateTime.UtcNow.AddHours(1),
        Issuer = jwtSettings["Issuer"],
        Audience = jwtSettings["Audience"],
        SigningCredentials = new SigningCredentials(
            new SymmetricSecurityKey(key),
            SecurityAlgorithms.HmacSha256Signature)
    };

    var token = tokenHandler.CreateToken(tokenDescriptor);

    return Ok(new
    {
        Token = tokenHandler.WriteToken(token)
    });
}
  }
}
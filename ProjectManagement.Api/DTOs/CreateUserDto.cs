using Microsoft.AspNetCore.SignalR;
using System.ComponentModel.DataAnnotations;
namespace ProjectManagement.Api.DTOs
{
  public class CreateUserDto
  {
   [Required]
   [MinLength(3)]
    public string Name { get; set; } = null!;
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;
    [Required]
    [MinLength(6)]
    public string Password { get; set; } = null!;
  }
}
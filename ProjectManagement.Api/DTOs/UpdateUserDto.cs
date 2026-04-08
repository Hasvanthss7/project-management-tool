using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Api.DTOs
{
  public class UpdateUserDto
  {
    [Required]
    [MinLength(3)]
    public string Name { get; set; } = null!;
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;
  }
}
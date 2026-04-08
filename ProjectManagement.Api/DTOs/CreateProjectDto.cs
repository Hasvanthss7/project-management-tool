using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Api.DTOs
{
  public class CreateProjectDto
  {
    [Required]
    [MinLength(3)]
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    [Required]
    public int CreatedBy { get; set;}
  }
}
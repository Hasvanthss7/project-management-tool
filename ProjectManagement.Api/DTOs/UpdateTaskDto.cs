using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Api.DTOs
{
  public class UpdateTaskDto
  {
    [Required]
    [MinLength(3)]
    public string Title { get; set; } = null!;
    
    public string? Description { get; set; }

    [Required]
    public string Priority { get; set; } = null!;
  }
}
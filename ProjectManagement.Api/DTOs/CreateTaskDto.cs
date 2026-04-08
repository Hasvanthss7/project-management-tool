using System.ComponentModel.DataAnnotations;
  
namespace ProjectManagement.Api.DTOs
{
  public class CreateTaskDto
  {
    [Required]
    [MinLength(3)]
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    [Required]
    public int ProjectId { get; set; }

    public int? AssignedTo { get; set; }

    public string Priority { get; set; } = "medium";
  }
}
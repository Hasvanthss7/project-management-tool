namespace ProjectManagement.Api.DTOs
{
  public class TaskDto
  {
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set;}
    public string Status { get; set; } = null!;
    public string Priority { get; set; } = null!;
    public int ProjectId { get; set; }
    public int? AssignedTo { get; set; }
  }
}
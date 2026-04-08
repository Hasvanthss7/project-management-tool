namespace ProjectManagement.Api.Models
{
  public class TaskItem
  {
    public int Id {get; set; }
    public string Title {get; set; } = null!;
    public string? Description {get; set; }
    public string Status {get; set; } = "todo";
    public string Priority {get; set; } = "medium";
    public DateTime? DueDate {get; set; }
    public int ProjectId {get; set; }
    public int? AssignedTo {get; set; }
    public DateTime CreatedAt {get; set; }
  }
}
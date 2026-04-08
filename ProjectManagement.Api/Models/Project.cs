namespace ProjectManagement.Api.Models
{
  public class Project
  {
    public int Id {get; set; }
    public string Name {get; set; } = null!;
    public string? Description {get; set;}
    public int CreatedBy {get; set; }
    public DateTime CreatedAt {get; set;}
  }
}
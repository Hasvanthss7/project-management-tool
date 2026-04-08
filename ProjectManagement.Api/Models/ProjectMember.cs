namespace ProjectManagement.Api.Models
{
  public class ProjectMember
  {
    public int Id {get; set; }
    public int ProjectId {get; set; }
    public int UserId {get; set; }
    public DateTime JoinedAt {get; set; }
  }
}
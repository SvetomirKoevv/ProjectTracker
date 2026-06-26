namespace ProjectTracker.Core.Models;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } 
    public string Description { get; set; }
    public DateTime CreatedAtDate { get; set; }
    public int CreatorId { get; set; }
    public int TeamId { get; set; }

    public Team Team { get; set; }
    public User Creator { get; set; }
    public List<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}

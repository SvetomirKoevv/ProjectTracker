using ProjectTracker.Core;

namespace ProjectTracker.Api.Infrastructure.RequestDtos.TaskItem
{
    public class TaskCreate
    {
        public int ProjectId { get; set; }
        public string Title { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime DueDate { get; set; }
        public PriorityLevel Priority { get; set; }
        public List<int> AssigneeIds { get; set; }
    }
}

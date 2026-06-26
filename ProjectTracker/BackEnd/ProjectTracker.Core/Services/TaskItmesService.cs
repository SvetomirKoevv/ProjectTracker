using Microsoft.EntityFrameworkCore;
using ProjectTracker.Core.Models;
using ProjectTracker.Core.Persistance;

namespace ProjectTracker.Core.Services;

public class TaskItmesService
{
    private readonly AppDbContext _dbContext;
    private readonly UsersService usersService;

    public TaskItmesService(AppDbContext dbContext, UsersService usersService)
    {
        _dbContext = dbContext;
        this.usersService = usersService;
    }

    public async Task<List<TaskItem>> GetAllTasksForProjectAsync(int projectId)
    {
        return await _dbContext.Tasks
            .Where(t => t.ProjectId == projectId)
            .ToListAsync();
    }

    public async Task<TaskItem> GetTaskByIdAsync(int projectId, int id)
    {
        return await _dbContext.Tasks
                .Include(x => x.Assignees)
                .FirstOrDefaultAsync(t => t.Id == id && t.ProjectId == projectId);
    }

    public async Task CreateTaskAsync(TaskItem taskItem, List<int> ids)
    {
        var assignees = await _dbContext.Users
        .Where(u => ids.Contains(u.Id))
        .ToListAsync();

        taskItem.Assignees = assignees;

        _dbContext.Tasks.Add(taskItem);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateTaskAsync(TaskItem taskItem)
    {
        taskItem.Assignees.Clear();
        _dbContext.Tasks.Update(taskItem);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<TaskItem> DeleteTaskAsync(int projectId, int id)
    {
        var taskItem = await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.ProjectId == projectId);
        if (taskItem != null)
        {
            _dbContext.Tasks.Remove(taskItem);
            await _dbContext.SaveChangesAsync();
        }   
        return taskItem;
    }
    public async Task SetTaskAssigneesAsync(TaskItem task, List<int> userIds)
    {
        List<User> selectedUsers = await usersService.GetUsersByIdsAsync(userIds);

        task.Assignees.Clear();
        task.Assignees.AddRange(selectedUsers);
        await _dbContext.SaveChangesAsync();
    }
}

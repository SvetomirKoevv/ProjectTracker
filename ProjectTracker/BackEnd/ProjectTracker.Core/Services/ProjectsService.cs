using Microsoft.EntityFrameworkCore;
using ProjectTracker.Core.Models;
using ProjectTracker.Core.Persistance;

namespace ProjectTracker.Core.Services;

public class ProjectsService
{
    private readonly AppDbContext _dbContext;

    public ProjectsService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Project>> GetAllProjectsAsync()
    {
        return await _dbContext.Projects.ToListAsync();
    }

    public async Task<List<Project>> GetAllProjectsForUserAsync(int userId)
    {
        return await _dbContext.Projects.Where(p => p.CreatorId == userId).ToListAsync();
    }

    public async Task<Project> GetProjectByIdAsync(int id)
    {
        return await _dbContext.Projects.Include(x => x.Tasks).Include(x => x.Team).ThenInclude(x => x.Users).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task CreateProjectAsync(Project project)
    {
        _dbContext.Projects.Add(project);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateProjectAsync(Project project)
    {
        _dbContext.Projects.Update(project);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<Project> DeleteProjectAsync(int id)
    {
        var project = await _dbContext.Projects.FindAsync(id);
        if (project != null)
        {
            _dbContext.Projects.Remove(project);
            await _dbContext.SaveChangesAsync();
        }   
        return project;
    }

}

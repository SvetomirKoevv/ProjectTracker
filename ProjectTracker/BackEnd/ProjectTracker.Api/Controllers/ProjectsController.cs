using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectTracker.Core.Models;
using ProjectTracker.Core.Services;
using System.Security.Claims;

namespace ProjectTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly ProjectsService _service;

    public ProjectsController(ProjectsService service)
    {
        _service = service;
    }

    // GET: api/projects
    [HttpGet]
    public async Task<IActionResult> GetProjects()
    {
        var userId = int.Parse(User.FindFirst("userId")!.Value);
        var data = await _service.GetAllProjectsForUserAsync(userId);
        return Ok(data);
    }

    // GET: api/projects/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProject(int id)
    {
        var project = await _service.GetProjectByIdAsync(id);

        if (project == null)
            return NotFound();

        return Ok(project);
    }

    // POST: api/projects
    [HttpPost]
    public async Task<ActionResult<Project>> CreateProject(Project project)
    {
        var userId = int.Parse(User.FindFirst("userId")!.Value);

        project.CreatorId = userId;
        project.CreatedAtDate = DateTime.UtcNow;
        await _service.CreateProjectAsync(project);

        return CreatedAtAction(nameof(GetProject), new { id = project.Id }, project);

    }

    // PUT: api/projects/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProject(int id, Project project)
    {
        if (id != project.Id)
            return BadRequest();

        await _service.UpdateProjectAsync(project); 
        return NoContent();
    }

    // DELETE: api/projects/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(int id)
    {
        Project project = await _service.DeleteProjectAsync(id);
        if (project == null)
            return Ok(project);

        return NoContent();
    }

}

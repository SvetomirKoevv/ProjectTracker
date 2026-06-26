using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectTracker.Core.Models;
using ProjectTracker.Core.Services;
using System.Security.Claims;

namespace ProjectTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamsController : ControllerBase
    {
        private readonly TeamsService _service;

        public TeamsController(TeamsService service)
        {
            _service = service;
        }

        private int CurrentUserId =>
            int.Parse(User.FindFirst("userId")!.Value);

        [HttpGet]
        public async Task<IActionResult> GetTeams()
        {
            return Ok(await _service.GetAllTeamsAsync(CurrentUserId));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTeam(int id)
        {
            var team = await _service.GetTeamByIdAsync(id);
            if (team == null) return NotFound();
            return Ok(team);
        }

        [HttpGet("{id}/non-members")]
        public async Task<IActionResult> GetNonMembers(int id)
        {
            var users = await _service.GetNonMembersAsync(id);
            if (users == null) return NotFound();
            return Ok(users);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTeam(Team team)
        {
            team.LeaderId = CurrentUserId; // creator automatically becomes leader
            await _service.CreateTeamAsync(team);
            return CreatedAtAction(nameof(GetTeam), new { id = team.Id }, team);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTeam(int id)
        {
            var team = await _service.GetTeamByIdAsync(id);
            if (team == null) return NotFound();

            if (team.LeaderId != CurrentUserId)
                return Forbid();

            await _service.DeleteTeamAsync(id);
            return NoContent();
        }

        [HttpPost("{id}/members/{userId}")]
        public async Task<IActionResult> AddMember(int id, int userId)
        {
            var team = await _service.GetTeamByIdAsync(id);
            if (team == null) return NotFound();

            if (team.LeaderId != CurrentUserId)
                return Forbid();

            var updated = await _service.AddMemberAsync(id, userId);
            return Ok(updated);
        }

        [HttpDelete("{id}/members/{userId}")]
        public async Task<IActionResult> RemoveMember(int id, int userId)
        {
            var team = await _service.GetTeamByIdAsync(id);
            if (team == null) return NotFound();

            if (team.LeaderId != CurrentUserId)
                return Forbid();

            await _service.RemoveMemberAsync(id, userId);
            return NoContent();
        }
    }
}

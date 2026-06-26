using Microsoft.EntityFrameworkCore;
using ProjectTracker.Core.Models;
using ProjectTracker.Core.Persistance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectTracker.Core.Services
{
    public class TeamsService
    {
        private readonly AppDbContext _dbContext;

        public TeamsService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Team>> GetAllTeamsAsync(int id)
        {
            return await _dbContext.Teams.Where(t => t.LeaderId == id).Include(t => t.Users).ToListAsync();
        }

        public async Task<Team> GetTeamByIdAsync(int id)
        {
            return await _dbContext.Teams
                .Include(t => t.Users)
                .Include(t => t.Leader)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task CreateTeamAsync(Team team)
        {
            _dbContext.Teams.Add(team);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<Team> DeleteTeamAsync(int id)
        {
            var team = await _dbContext.Teams.FindAsync(id);
            if (team == null) return null;

            _dbContext.Teams.Remove(team);
            await _dbContext.SaveChangesAsync();
            return team;
        }

        public async Task<Team> AddMemberAsync(int teamId, int userId)
        {
            var team = await _dbContext.Teams
                .Include(t => t.Users)
                .FirstOrDefaultAsync(t => t.Id == teamId);

            if (team == null) return null;

            var user = await _dbContext.Users.FindAsync(userId);
            if (user == null) return null;

            if (!team.Users.Any(u => u.Id == userId))
            {
                team.Users.Add(user);
                await _dbContext.SaveChangesAsync();
            }

            return team;
        }

        public async Task<List<User>> GetNonMembersAsync(int id)
        {
            var team = await _dbContext.Teams
                .Include(t => t.Users)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (team == null)
            {
                return null;
            }

            var memberIds = team.Users.Select(u => u.Id).ToList();
            memberIds.Add(team.LeaderId);

            var nonMembers = await _dbContext.Users
                .Where(u => !memberIds.Contains(u.Id))
                .ToListAsync();

            return nonMembers;
        }

        public async Task RemoveMemberAsync(int teamId, int userId)
        {
            var team = await _dbContext.Teams
                .Include(t => t.Users)
                .FirstOrDefaultAsync(t => t.Id == teamId);

            if (team == null) return;

            var user = team.Users.FirstOrDefault(u => u.Id == userId);
            if (user != null)
            {
                team.Users.Remove(user);
                await _dbContext.SaveChangesAsync();

            }
        }
    }
}


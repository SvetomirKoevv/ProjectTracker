using Microsoft.EntityFrameworkCore;
using ProjectTracker.Core.Models;
using ProjectTracker.Core.Persistance;

namespace ProjectTracker.Core.Services;

public class UsersService
{
    protected readonly AppDbContext _context;

    public UsersService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<User>> GetAllAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task<User> GetByIdAsync(long id)
    {
        var item = await _context.Users.FirstOrDefaultAsync(i => i.Id == id);

        return item;
    }

    public async Task<List<User>> GetUsersByIdsAsync(List<int> userIds)
    {
        return await _context.Users
            .Where(u => userIds.Contains(u.Id))
            .ToListAsync();
    }

    public virtual async Task CreateAsync(User item)
    {
        _context.Users.Add(item);
        await _context.SaveChangesAsync();
    }

    public virtual async Task UpdateAsync(User item)
    {
        var exists = await _context.Users.AnyAsync(i => i.Id == item.Id);

        _context.Attach(item);

        var entry = _context.Entry(item);

        entry.State = EntityState.Modified;

        entry.Property("PasswordHash").IsModified = false;

        await _context.SaveChangesAsync();
    }

    public async Task<User> DeleteAsync(long id)
    {
        var item = await GetByIdAsync(id);

        _context.Users.Remove(item);
        await _context.SaveChangesAsync();

        return item;
    }
}

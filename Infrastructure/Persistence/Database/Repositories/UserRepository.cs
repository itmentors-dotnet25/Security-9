using Application.Shared.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence.Database.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Database.Repositories;

public class UserRepository(SecurityDbContext context) : IUserRepository
{
    public async Task<User?> GetByUsernameAsync(string username) =>
        await context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Username == username);

    public async Task<User?> GetByEmailAsync(string email) =>
        await context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == email);

    public async Task<User?> GetByExternalIdAsync(string externalId) =>
        await context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.ExternalId == externalId);

    public async Task<User?> GetByIdAsync(int id) =>
        await context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id);

    public async Task<IEnumerable<User>> GetAllAsync() =>
        await context.Users
            .Include(u => u.Role)
            .ToListAsync();

    public async Task AddAsync(User user)
    {
        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(User user)
    {
        context.Users.Update(user);
        await context.SaveChangesAsync();
    }
}

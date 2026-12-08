using Microsoft.EntityFrameworkCore;
using PåPinden.Components.Data;
using PåPinden.Interfaces;

namespace PåPinden.Services;

public class UserDirectoryService : IUserDirectoryService
{
    private readonly IDbContextFactory<PaaPindenDbContext> contextFactory;

    public UserDirectoryService(IDbContextFactory<PaaPindenDbContext> contextFactory)
    {
        this.contextFactory = contextFactory;
    }

    public async Task<ApplicationUser?> FindByIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Id == userId, cancellationToken);
    }

    public async Task<string> GetDisplayNameAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await FindByIdAsync(userId, cancellationToken);
        return string.IsNullOrWhiteSpace(user?.Name) ? "User" : user.Name;
    }

    public async Task<List<ApplicationUser>> SearchAsync(
        string query,
        string? excludeUserId = null,
        int limit = 8,
        CancellationToken cancellationToken = default)
    {
        var normalizedQuery = query.Trim().ToUpperInvariant();
        if (normalizedQuery.Length == 0)
        {
            return [];
        }

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await db.Users
            .AsNoTracking()
            .Where(user => user.Id != excludeUserId && user.Name.ToUpper().Contains(normalizedQuery))
            .OrderBy(user => user.Name)
            .Take(Math.Clamp(limit, 1, 20))
            .ToListAsync(cancellationToken);
    }
}

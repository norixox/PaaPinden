using Microsoft.EntityFrameworkCore;
using PåPinden.Components.Data;
using PåPinden.Components.Models;
using PåPinden.Interfaces;

namespace PåPinden.Services;

public class FollowService : IFollowService
{
    private readonly IDbContextFactory<PaaPindenDbContext> contextFactory;

    public FollowService(IDbContextFactory<PaaPindenDbContext> contextFactory)
    {
        this.contextFactory = contextFactory;
    }

    public async Task FollowUserAsync(string followerId, string followingId)
    {
        if (followerId == followingId)
        {
            return;
        }

        await using var db = await contextFactory.CreateDbContextAsync();
        var existingFollow = await db.Follows
            .FirstOrDefaultAsync(follow => follow.FollowerId == followerId && follow.FollowingId == followingId);

        if (existingFollow is not null)
        {
            return;
        }

        db.Follows.Add(new Follow
        {
            FollowerId = followerId,
            FollowingId = followingId,
            Status = FollowType.Accepted,
            Date = DateTime.Now
        });
        await db.SaveChangesAsync();
    }

    public async Task UnfollowUserAsync(string followerId, string followingId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var follow = await db.Follows
            .FirstOrDefaultAsync(item => item.FollowerId == followerId && item.FollowingId == followingId);

        if (follow is null)
        {
            return;
        }

        db.Follows.Remove(follow);
        await db.SaveChangesAsync();
    }

    public async Task AcceptFollowRequestAsync(string followerId, string followingId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var follow = await db.Follows
            .FirstOrDefaultAsync(item => item.FollowerId == followerId && item.FollowingId == followingId);

        if (follow is null)
        {
            return;
        }

        follow.Status = FollowType.Accepted;
        await db.SaveChangesAsync();
    }

    public async Task<bool> IsFollowingAsync(string followerId, string followingId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Follows.AnyAsync(follow => follow.FollowerId == followerId && follow.FollowingId == followingId);
    }

    public async Task<List<ApplicationUser>> GetFollowersAsync(string userId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Follows
            .AsNoTracking()
            .Where(follow => follow.FollowingId == userId && follow.Status == FollowType.Accepted)
            .Select(follow => follow.Follower!)
            .ToListAsync();
    }

    public async Task<List<ApplicationUser>> GetFollowingAsync(string userId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Follows
            .AsNoTracking()
            .Where(follow => follow.FollowerId == userId && follow.Status == FollowType.Accepted)
            .Select(follow => follow.Following!)
            .ToListAsync();
    }
}

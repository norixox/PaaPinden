using Microsoft.EntityFrameworkCore;
using PåPinden.Components.Data;
using PåPinden.Components.Models;
using PåPinden.Interfaces;

namespace PåPinden.Services;

public class ReactionService : IReactionService
{
    private readonly IDbContextFactory<PaaPindenDbContext> contextFactory;

    public ReactionService(IDbContextFactory<PaaPindenDbContext> contextFactory)
    {
        this.contextFactory = contextFactory;
    }

    public async Task LikePostAsync(string userId, Guid postId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var existingLike = await db.Reactions
            .FirstOrDefaultAsync(reaction => reaction.UserId == userId
                && reaction.PostId == postId
                && reaction.Type == ReactionType.Like);

        if (existingLike is null)
        {
            db.Reactions.Add(new Reaction
            {
                UserId = userId,
                PostId = postId,
                Type = ReactionType.Like,
                Date = DateTime.Now
            });
        }
        else
        {
            db.Reactions.Remove(existingLike);
        }

        await db.SaveChangesAsync();
    }

    public async Task AddCommentAsync(string userId, Guid postId, string text)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        db.Reactions.Add(new Reaction
        {
            UserId = userId,
            PostId = postId,
            Type = ReactionType.Comment,
            Text = text,
            Date = DateTime.Now
        });
        await db.SaveChangesAsync();
    }

    public async Task SharePostAsync(string userId, Guid postId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        db.Reactions.Add(new Reaction
        {
            UserId = userId,
            PostId = postId,
            Type = ReactionType.Share,
            Date = DateTime.Now
        });
        await db.SaveChangesAsync();
    }

    public async Task SavePostAsync(string userId, Guid postId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var hasSave = await db.Reactions.AnyAsync(reaction => reaction.UserId == userId
            && reaction.PostId == postId
            && reaction.Type == ReactionType.Save);

        if (!hasSave)
        {
            db.Reactions.Add(new Reaction
            {
                UserId = userId,
                PostId = postId,
                Type = ReactionType.Save,
                Date = DateTime.Now
            });
            await db.SaveChangesAsync();
        }
    }

    public async Task UnsavePostAsync(string userId, Guid postId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var saves = await db.Reactions
            .Where(reaction => reaction.UserId == userId
                && reaction.PostId == postId
                && reaction.Type == ReactionType.Save)
            .ToListAsync();

        if (saves.Count > 0)
        {
            db.Reactions.RemoveRange(saves);
            await db.SaveChangesAsync();
        }
    }

    public async Task<bool> HasSavedAsync(string userId, Guid postId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Reactions.AnyAsync(reaction => reaction.UserId == userId
            && reaction.PostId == postId
            && reaction.Type == ReactionType.Save);
    }

    public async Task<List<Post>> GetSavedPostsAsync(string userId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Reactions
            .AsNoTracking()
            .Where(reaction => reaction.UserId == userId && reaction.Type == ReactionType.Save)
            .Include(reaction => reaction.Post)
            .ThenInclude(post => post!.Owner)
            .OrderByDescending(reaction => reaction.Date)
            .Select(reaction => reaction.Post!)
            .ToListAsync();
    }

    public async Task<List<Reaction>> GetNotificationsAsync(string userId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Reactions
            .AsNoTracking()
            .Include(reaction => reaction.Post)
            .Include(reaction => reaction.User)
            .Where(reaction => reaction.Post != null
                && reaction.Post.Owner != null
                && reaction.Post.Owner.Id == userId
                && reaction.UserId != userId)
            .OrderByDescending(reaction => reaction.Date)
            .Take(20)
            .ToListAsync();
    }

    public async Task<int> GetLikeCountAsync(Guid postId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Reactions.CountAsync(reaction => reaction.PostId == postId
            && reaction.Type == ReactionType.Like);
    }

    public async Task<bool> HasLikedAsync(string userId, Guid postId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Reactions.AnyAsync(reaction => reaction.UserId == userId
            && reaction.PostId == postId
            && reaction.Type == ReactionType.Like);
    }

    public async Task<List<Reaction>> GetCommentsAsync(Guid postId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Reactions
            .AsNoTracking()
            .Include(reaction => reaction.User)
            .Where(reaction => reaction.PostId == postId && reaction.Type == ReactionType.Comment)
            .OrderBy(reaction => reaction.Date)
            .ToListAsync();
    }
}

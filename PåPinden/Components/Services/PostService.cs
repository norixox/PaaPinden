using Ganss.Xss;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PåPinden.Components.Data;
using PåPinden.Components.Models;
using PåPinden.Interfaces;

namespace PåPinden.Services;

public class PostService : IPostService
{
    private readonly IDbContextFactory<PaaPindenDbContext> contextFactory;

    public PostService(IDbContextFactory<PaaPindenDbContext> contextFactory)
    {
        this.contextFactory = contextFactory;
    }

    public async Task<List<Post>> GetFollowingFeedAsync(string userId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var followingIds = await db.Follows
            .Where(follow => follow.FollowerId == userId && follow.Status == FollowType.Accepted)
            .Select(follow => follow.FollowingId)
            .ToListAsync();

        return await db.Posts
            .Include(post => post.Owner)
            .Where(post => followingIds.Contains(post.OwnerId) || post.OwnerId == userId)
            .OrderByDescending(post => post.Date)
            .ToListAsync();
    }

    public async Task<List<Post>> GetForYouAsync()
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Posts
            .Include(post => post.Owner)
            .OrderByDescending(post => post.Date)
            .ToListAsync();
    }

    public async Task<List<Post>> GetUserPostsAsync(string userId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Posts
            .Include(post => post.Owner)
            .Where(post => post.OwnerId == userId)
            .OrderByDescending(post => post.Date)
            .ToListAsync();
    }

    public async Task<Post> CreatePostAsync(string userId, string caption, string description, string photoUrl, string yarn, string needleSize, string difficulty)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var sanitizer = new HtmlSanitizer();
        var post = new Post
        {
            PostId = Guid.NewGuid(),
            OwnerId = userId,
            Caption = sanitizer.Sanitize(caption.Trim()),
            Description = sanitizer.Sanitize(description.Trim()),
            PhotoUrl = sanitizer.Sanitize(photoUrl.Trim()),
            Yarn = yarn.Trim(),
            NeedleSize = needleSize.Trim(),
            Difficulty = difficulty,
        };

        db.Posts.Add(post);
        await db.SaveChangesAsync();
        return post;
    }

    public async Task DeletePostAsync(Guid postId, string userId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var post = await db.Posts.FirstOrDefaultAsync(post => post.PostId == postId && post.OwnerId == userId);
        if (post is null)
        {
            return;
        }

        db.Posts.Remove(post);
        await db.SaveChangesAsync();
    }

    public async Task<Post?> GetPostByIdAsync(Guid postId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Posts
            .Include(post => post.Owner)
            .FirstOrDefaultAsync(post => post.PostId == postId);
    }

    public async Task UpdateAsync(Post post, string userId)
    {

        await using var db = await contextFactory.CreateDbContextAsync();
        var existing = await db.Posts.FirstOrDefaultAsync(p => p.PostId == post.PostId && p.OwnerId == userId);
        if (existing is null)
        {
            return;
        }

        var sanitizer = new HtmlSanitizer();
        existing.Caption = sanitizer.Sanitize((post.Caption ?? "").Trim());
        existing.Description = sanitizer.Sanitize((post.Description ?? "").Trim());
        existing.PhotoUrl = sanitizer.Sanitize((post.PhotoUrl ?? "").Trim());
        existing.Yarn = (post.Yarn ?? "").Trim();
        existing.NeedleSize = (post.NeedleSize ?? "").Trim();
        existing.Difficulty = post.Difficulty ?? "";

        await db.SaveChangesAsync();
    }
    
}


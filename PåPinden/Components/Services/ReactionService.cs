using Microsoft.EntityFrameworkCore;
using PåPinden.Components.Data;
using PåPinden.Components.Models;
using PåPinden.Interfaces;

namespace PåPinden.Services
{
    public class ReactionService : IReactionService
    {
        private readonly PaaPindenDbContext _db;

        public ReactionService(PaaPindenDbContext db)
        {
            _db = db;
        }

        public async Task LikePostAsync(string userId, Guid postId)
        {
            var existingLike = await _db.Reactions
                .FirstOrDefaultAsync(r => r.UserId == userId && r.PostId == postId && r.Type == ReactionType.Like);

            if (existingLike == null)
            {
                var like = new Reaction
                {
                    UserId = userId,
                    PostId = postId,
                    Type = ReactionType.Like,
                    Date = DateTime.Now
                };
                _db.Reactions.Add(like);
            }
            else
            {
                _db.Reactions.Remove(existingLike);
            }

            await _db.SaveChangesAsync();
        }

        public async Task AddCommentAsync(string userId, Guid postId, string text)
        {
            var comment = new Reaction
            {
                UserId = userId,
                PostId = postId,
                Type = ReactionType.Comment,
                Text = text,
                Date = DateTime.Now
            };

            _db.Reactions.Add(comment);
            await _db.SaveChangesAsync();
        }

        public async Task SharePostAsync(string userId, Guid postId)
        {
            var share = new Reaction
            {
                UserId = userId,
                PostId = postId,
                Type = ReactionType.Share,
                Date = DateTime.Now
            };

            _db.Reactions.Add(share);
            await _db.SaveChangesAsync();
        }

        public async Task SavePostAsync(string userId, Guid postId)
        {
            var existingSave = await _db.Reactions
                .FirstOrDefaultAsync(r => r.UserId == userId && r.PostId == postId && r.Type == ReactionType.Save);

            if (existingSave == null)
            {
                var save = new Reaction
                {
                    UserId = userId,
                    PostId = postId,
                    Type = ReactionType.Save,
                    Date = DateTime.Now
                };
                _db.Reactions.Add(save);
                await _db.SaveChangesAsync();
            }
        }

        public async Task UnsavePostAsync(string userId, Guid postId)
        {
            var existingSave = await _db.Reactions
                .FirstOrDefaultAsync(r => r.UserId == userId && r.PostId == postId && r.Type == ReactionType.Save);

            if (existingSave != null)
            {
                _db.Reactions.Remove(existingSave);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<bool> HasSavedAsync(string userId, Guid postId)
        {
            return await _db.Reactions
                .AnyAsync(r => r.UserId == userId && r.PostId == postId && r.Type == ReactionType.Save);
        }

        public async Task<List<Post>> GetSavedPostsAsync(string userId)
        {
            return await _db.Reactions
                .Where(r => r.UserId == userId && r.Type == ReactionType.Save)
                .Include(r => r.Post)
                .ThenInclude(p => p.Owner)
                .OrderByDescending(r => r.Date)
                .Select(r => r.Post!)
                .ToListAsync();
        }

        public async Task<List<Reaction>> GetNotificationsAsync(string userId)
        {
            return await _db.Reactions
                .Include(r => r.Post)
                .Include(r => r.User)
                .Where(r => r.Post.Owner!.Id == userId && r.UserId != userId)
                .OrderByDescending(r => r.Date)
                .Take(20)
                .ToListAsync();
        }

        public async Task<int> GetLikeCountAsync(Guid postId)
        {
            return await _db.Reactions
                .CountAsync(r => r.PostId == postId && r.Type == ReactionType.Like);
        }

        public async Task<bool> HasLikedAsync(string userId, Guid postId)
        {
            return await _db.Reactions
                .AnyAsync(r => r.UserId == userId && r.PostId == postId && r.Type == ReactionType.Like);
        }

        public async Task<List<Reaction>> GetCommentsAsync(Guid postId)
        {
            return await _db.Reactions
                .Include(r => r.User)
                .Where(r => r.PostId == postId && r.Type == ReactionType.Comment)
                .OrderBy(r => r.Date)
                .ToListAsync();
        }
    }
}
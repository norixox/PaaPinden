using Microsoft.EntityFrameworkCore;
using PåPinden.Components.Data;
using PåPinden.Components.Models;
using PåPinden.Interfaces;
using Ganss.Xss;

namespace PåPinden.Services
{
    public class PostService : IPostService
    {
        private readonly PaaPindenDbContext _db;

        public PostService(PaaPindenDbContext db)
        {
            _db = db;
        }

        public async Task<List<Post>> GetFollowingFeedAsync(string userId)
        {
           //FInd dem som brugeren følger(accepteret)
           var  followingIds = await _db.Follows
                .Where(f => f.FollowerId == userId && f.Status == FollowType.Accepted)
                .Select(f => f.FollowingId)
                .ToListAsync();

            //Hent deres opslag og også ens egne 
            return await _db.Posts
                .Include(p => p.Owner)
                .Where(p => followingIds.Contains(p.OwnerId) || p.OwnerId == userId)
                .OrderByDescending(p => p.Date)
                .ToListAsync();
        }

        public async Task<List<Post>> GetForYouAsync()
        {
            return await _db.Posts
                .Include(p => p.Owner)
                .OrderByDescending(p => p.Date)
                .ToListAsync();
        }

        public async Task<List<Post>> GetUserPostsAsync(string userId)
        {
            return await _db.Posts
                .Include(p => p.Owner)
                .Where(p => p.Owner!.Id == userId)
                .OrderByDescending(p => p.Date)
                .ToListAsync();
        }

        public async Task<Post> CreatePostAsync(string userId, string caption, string description, string photoUrl)
        {
            var sanitizer = new HtmlSanitizer();
            var post = new Post
            {
                PostId = Guid.NewGuid(),
                OwnerId = userId,
                Caption = sanitizer.Sanitize(caption.Trim()),
                Description = sanitizer.Sanitize(description.Trim()),
                PhotoUrl = sanitizer.Sanitize(photoUrl.Trim()),
            };

            _db.Posts.Add(post);
            await _db.SaveChangesAsync();

            return post;
        }
            
        public async Task DeletePostAsync(Guid postId, string userId)
        {
            var post = await _db.Posts.FirstOrDefaultAsync(p => p.PostId == postId && p.OwnerId == userId);

            if (post != null)
            {
                _db.Posts.Remove(post);
                await _db.SaveChangesAsync();
            }
        }
 
        public async Task<Post?> GetPostByIdAsync(Guid postId)
        {
            return await _db.Posts
                .Include(p => p.Owner)
                .FirstOrDefaultAsync(p => p.PostId == postId);
        }
    }
}
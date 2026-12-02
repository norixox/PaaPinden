using Microsoft.EntityFrameworkCore;
using PåPinden.Components.Data;
using PåPinden.Components.Models;
using PåPinden.Interfaces;

namespace PåPinden.Services
{
    public class PostService : IPostService
    {
        private readonly PaaPindenDbContext _db;

        public PostService(PaaPindenDbContext db)
        {
            _db = db;
        }

        public async Task<List<Post>> GetFeedAsync()
        {
            return await _db.Posts
                .Include(p => p.Owner) 
                .OrderByDescending(p => p.Date)
                .ToListAsync();
        }

        //henter en bestemt brugers opslag til profil
        public async Task<List<Post>> GetUserPostsAsync(string userId)
        {
            return await _db.Posts
                .Include(p => p.Owner)
                .Where(p => p.Owner!.Id == userId)
                .OrderByDescending(p => p.Date)
                .ToListAsync();
        }

        // 3. Opret et nyt opslag
        public async Task<Post> CreatePostAsync(string userId, string description, string photoUrl)
        {
            var post = new Post
            {
                PostId = Guid.NewGuid(),
                OwnerId = userId,
                Description = description,
                PhotoUrl = photoUrl,
               // Date = DateOnly.FromDateTime(DateTime.Now)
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
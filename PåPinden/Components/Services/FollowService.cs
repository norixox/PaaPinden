using Microsoft.EntityFrameworkCore;
using PåPinden.Components.Data;
using PåPinden.Components.Models;
using PåPinden.Interfaces;

namespace PåPinden.Services
{
    public class FollowService : IFollowService
    {
        private readonly PaaPindenDbContext _db;

        public FollowService(PaaPindenDbContext db)
        {
            _db = db;
        }

        public async Task FollowUserAsync(string followerId, string followingId)
        {
            if (followerId == followingId) return; 

      
            var existingFollow = await _db.Follows
                .FirstOrDefaultAsync(f => f.FollowerId == followerId && f.FollowingId == followingId);

            if (existingFollow == null)
            {
                var follow = new Follow
                {
                    FollowerId = followerId,
                    FollowingId = followingId,
               
                    Status = FollowType.Pending,
                    Date = DateTime.Now
                };
                _db.Follows.Add(follow);
                await _db.SaveChangesAsync();
            }
        }

       
        public async Task UnfollowUserAsync(string followerId, string followingId)
        {
            var follow = await _db.Follows
                .FirstOrDefaultAsync(f => f.FollowerId == followerId && f.FollowingId == followingId);

            if (follow != null)
            {
                _db.Follows.Remove(follow);
                await _db.SaveChangesAsync();
            }
        }

        // 3. Accepter en følge-anmodning (til private profiler)
        public async Task AcceptFollowRequestAsync(string followerId, string followingId)
        {
            var follow = await _db.Follows
                .FirstOrDefaultAsync(f => f.FollowerId == followerId && f.FollowingId == followingId);

            if (follow != null)
            {
                follow.Status = FollowType.Accepted;
                await _db.SaveChangesAsync();
            }
        }


        public async Task<bool> IsFollowingAsync(string followerId, string followingId)
        {
            return await _db.Follows
                .AnyAsync(f => f.FollowerId == followerId && f.FollowingId == followingId);
        }

        public async Task<List<ApplicationUser>> GetFollowersAsync(string userId)
        {
            return await _db.Follows
                .Where(f => f.FollowingId == userId && f.Status == FollowType.Accepted)
                .Select(f => f.Follower!)
                .ToListAsync();
        }

        public async Task<List<ApplicationUser>> GetFollowingAsync(string userId)
        {
            return await _db.Follows
                .Where(f => f.FollowerId == userId && f.Status == FollowType.Accepted)
                .Select(f => f.Following!)
                .ToListAsync();
        }
    }
}
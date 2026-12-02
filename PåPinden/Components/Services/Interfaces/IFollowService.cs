using PåPinden.Components.Data;

namespace PåPinden.Interfaces
{
    public interface IFollowService
    {
        Task FollowUserAsync(string followerId, string followingId);
        Task UnfollowUserAsync(string followerId, string followingId);
        Task AcceptFollowRequestAsync(string followerId, string followingId);
        Task<bool> IsFollowingAsync(string followerId, string followingId);
        Task<List<ApplicationUser>> GetFollowersAsync(string userId);
        Task<List<ApplicationUser>> GetFollowingAsync(string userId);
    }
}

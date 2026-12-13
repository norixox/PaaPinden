using PåPinden.Components.Models;

namespace PåPinden.Interfaces
{
    public interface IPostService
    {
        Task<List<Post>> GetFollowingFeedAsync(string userId);
        Task<List<Post>> GetForYouAsync();
        Task<List<Post>> GetUserPostsAsync(string userId);
        Task<Post> CreatePostAsync(string userId, string caption, string description, string photoUrl, string yarn, string needleSize, string difficulty);
        Task DeletePostAsync(Guid postId, string userId);
        Task<Post?> GetPostByIdAsync(Guid postId);
        Task UpdateAsync(Post post, string userId);
    }
}

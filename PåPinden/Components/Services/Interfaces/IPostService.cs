using PåPinden.Components.Models;

namespace PåPinden.Interfaces
{
    public interface IPostService
    {
        Task<List<Post>> GetFeedAsync();
        Task<List<Post>> GetUserPostsAsync(string userId);
        Task<Post> CreatePostAsync(string userId, string caption, string description, string photoUrl);
        Task DeletePostAsync(Guid postId, string userId);
        Task<Post?> GetPostByIdAsync(Guid postId);
    }
}

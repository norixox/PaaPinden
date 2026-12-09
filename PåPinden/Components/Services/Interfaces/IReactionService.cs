using PåPinden.Components.Models;

namespace PåPinden.Interfaces
{
    public interface IReactionService
    {
        Task LikePostAsync(string userId, Guid postId);
        Task AddCommentAsync(string userId, Guid postId, string text);
        Task SharePostAsync(string userId, Guid postId);
        Task SavePostAsync(string userId, Guid postId);
        Task<List<Reaction>> GetNotificationsAsync(string userId);
        Task<int> GetLikeCountAsync(Guid postId);

        Task<bool> HasLikedAsync(string userId, Guid postId);
        Task<List<Reaction>> GetCommentsAsync(Guid postId);
    }
}
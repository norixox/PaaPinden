using PåPinden.Components.Data;

namespace PåPinden.Interfaces;

public interface IUserDirectoryService
{
    Task<ApplicationUser?> FindByIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<string> GetDisplayNameAsync(string userId, CancellationToken cancellationToken = default);
    Task<List<ApplicationUser>> SearchAsync(string query, string? excludeUserId = null, int limit = 8, CancellationToken cancellationToken = default);
}

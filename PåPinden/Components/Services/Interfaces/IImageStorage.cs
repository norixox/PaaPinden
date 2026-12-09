using Microsoft.AspNetCore.Components.Forms;

namespace PåPinden.Interfaces
{
    public interface IImageStorage
    {
        Task<string> SaveAsync(IBrowserFile file);
    }
}
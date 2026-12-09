using Microsoft.AspNetCore.Components.Forms;
using PåPinden.Interfaces;

namespace PåPinden.Services
{
    // Gemmer uploadede billeder i wwwroot/uploads
    public class ImageStorage : IImageStorage
    {
        private const long MaxBytes = 5 * 1024 * 1024;
        private readonly IWebHostEnvironment _env;

        public ImageStorage(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> SaveAsync(IBrowserFile file)
        {
            var extension = file.ContentType switch
            {
                "image/jpeg" => ".jpg",
                "image/png" => ".png",
                "image/gif" => ".gif",
                "image/webp" => ".webp",
                _ => throw new InvalidOperationException("Only JPG, PNG, GIF and WEBP images are allowed.")
            };

            if (file.Size > MaxBytes)
                throw new InvalidOperationException("The image can be at most 5 MB.");

            var folder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(folder);

            // nyt filnavn, så brugerens filnavn aldrig bruges på serveren
            var fileName = $"{Guid.NewGuid():N}{extension}";

            await using var target = File.Create(Path.Combine(folder, fileName));
            await using var source = file.OpenReadStream(MaxBytes);
            await source.CopyToAsync(target);

            return $"/uploads/{fileName}";
        }
    }
}
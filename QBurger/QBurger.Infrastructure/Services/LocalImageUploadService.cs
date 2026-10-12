using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using QBurger.Core.Interfaces;

namespace QBurger.Infrastructure.Services
{
    public class LocalImageUploadService : IImageUploadService
    {
        private readonly IWebHostEnvironment _env;

        public LocalImageUploadService(IWebHostEnvironment env)
        {
            _env = env;
        }

        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private static readonly string[] AllowedContentTypes = { "image/jpeg", "image/png", "image/webp" };

        // Only folder names this service knows about — stops a caller from being able
        // to steer the write path outside wwwroot/uploads.
        private static readonly string[] AllowedFolders = { "products", "extras", "offers", "branches" };

        public async Task<string> UploadImageAsync(IFormFile file, string folder)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("No file provided.");

            if (!AllowedFolders.Contains(folder))
                throw new ArgumentException($"Unknown upload folder '{folder}'.");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                throw new ArgumentException("Only JPG, PNG, or WEBP images are allowed.");

            if (!AllowedContentTypes.Contains(file.ContentType?.ToLowerInvariant()))
                throw new ArgumentException("Only JPG, PNG, or WEBP images are allowed.");

            if (file.Length > 5 * 1024 * 1024) // 5MB cap
                throw new ArgumentException("Image must be smaller than 5MB.");

            // The extension and the declared content type are both client-supplied, so
            // confirm the bytes really are an image before writing it under wwwroot
            // where UseStaticFiles will hand it back out.
            await using (var probe = file.OpenReadStream())
            {
                if (!await IsRecognisedImageAsync(probe))
                    throw new ArgumentException("That file is not a valid JPG, PNG, or WEBP image.");
            }

            var uploadsRoot = Path.Combine(_env.WebRootPath, "uploads", folder);
            Directory.CreateDirectory(uploadsRoot);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(uploadsRoot, fileName);

            await using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/{folder}/{fileName}";
        }

        private static async Task<bool> IsRecognisedImageAsync(Stream stream)
        {
            var header = new byte[12];
            var read = await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false);
            if (read < header.Length)
                return false;

            // JPEG: FF D8 FF
            if (header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
                return true;

            // PNG: 89 50 4E 47 0D 0A 1A 0A
            if (header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
                header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A)
                return true;

            // WEBP: "RIFF" .... "WEBP"
            if (header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
                header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50)
                return true;

            return false;
        }
    }
}
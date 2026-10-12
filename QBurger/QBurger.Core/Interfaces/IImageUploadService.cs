using Microsoft.AspNetCore.Http;

namespace QBurger.Core.Interfaces
{
    public interface IImageUploadService
    {
        // Returns the URL the browser can use to load the uploaded image.
        Task<string> UploadImageAsync(IFormFile file, string folder);
    }
}
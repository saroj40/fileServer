using Microsoft.AspNetCore.Http;

namespace FileServer.Api.Services
{
    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(IFormFile file, string category);
        Task<(Stream stream, string contentType, string fileName)> GetFileAsync(string category, string fileName);

        IEnumerable<string> GetCategories();
        IEnumerable<string> GetFilesByCategory(string category);
        void DeleteFile(string category, string fileName);
        bool FileExists(string category, string fileName);
        bool ValidateFileExtension(string extension, string category);
    }
}


using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.IO;

namespace FileServer.Api.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly string _basePath;
        private readonly ILogger<FileStorageService> _logger;

        public FileStorageService(IWebHostEnvironment env, ILogger<FileStorageService> logger)
        {
            _basePath = Path.Combine(env.ContentRootPath, "Uploads");
            _logger = logger;

            if (!Directory.Exists(_basePath))
            {
                Directory.CreateDirectory(_basePath);
            }
        }

        public async Task<string> SaveFileAsync(IFormFile file, string category)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty");

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            string categoryPath = Path.Combine(_basePath, category);

            if (!Directory.Exists(categoryPath))
            {
                Directory.CreateDirectory(categoryPath);
            }

            // Generate unique filename to avoid overwrites
            string fileName = $"{Guid.NewGuid()}{extension}";
            string filePath = Path.Combine(categoryPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            _logger.LogInformation($"File saved: {fileName} in category: {category}");
            return Path.Combine(category, fileName);
        }

        public Task<(Stream stream, string contentType, string fileName)> GetFileAsync(string category, string fileName)
        {
            string filePath = Path.Combine(_basePath, category, fileName);

            if (!File.Exists(filePath))
                throw new FileNotFoundException("File not found");

            // Open stream (caller is responsible for disposal)
            Stream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, true);
            string contentType = GetContentType(Path.GetExtension(fileName).ToLowerInvariant());

            return Task.FromResult((stream, contentType, fileName));
        }


        public IEnumerable<string> GetCategories()
        {
            if (!Directory.Exists(_basePath)) return Enumerable.Empty<string>();
            return Directory.GetDirectories(_basePath).Select(Path.GetFileName)!;
        }

        public IEnumerable<string> GetFilesByCategory(string category)
        {
            string categoryPath = Path.Combine(_basePath, category);
            if (!Directory.Exists(categoryPath))
                return Enumerable.Empty<string>();

            return Directory.GetFiles(categoryPath).Select(Path.GetFileName)!;
        }

        public void DeleteFile(string category, string fileName)
        {
            string filePath = Path.Combine(_basePath, category, fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                _logger.LogInformation($"File deleted: {fileName} from category: {category}");
            }
            else
            {
                throw new FileNotFoundException("File not found");
            }
        }

        public bool FileExists(string category, string fileName)
        {
            return File.Exists(Path.Combine(_basePath, category, fileName));
        }

        public bool ValidateFileExtension(string extension, string category)
        {
            extension = extension.ToLowerInvariant();
            return category switch
            {
                "Images" => new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg" }.Contains(extension),
                "Audio" => new[] { ".mp3", ".wav", ".aac", ".ogg" }.Contains(extension),
                "Video" => new[] { ".mp4", ".mkv", ".avi", ".mov" }.Contains(extension),
                "Excel" => new[] { ".xlsx", ".xls", ".csv" }.Contains(extension),
                "Docs" => new[] { ".docx", ".doc", ".txt", ".odt" }.Contains(extension),
                "Pdf" => extension == ".pdf",
                "Others" => true, // Allow anything for Others
                _ => false
            };
        }

        private string GetContentType(string extension)
        {
            return extension switch
            {
                ".pdf" => "application/pdf",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".doc" => "application/msword",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".xls" => "application/vnd.ms-excel",
                ".csv" => "text/csv",
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                ".svg" => "image/svg+xml",
                ".mp3" => "audio/mpeg",
                ".wav" => "audio/wav",
                ".mp4" => "video/mp4",
                _ => "application/octet-stream"
            };
        }

    }
}

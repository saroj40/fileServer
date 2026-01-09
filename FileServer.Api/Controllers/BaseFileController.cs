using FileServer.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileServer.Api.Controllers
{
    public abstract class BaseFileController : ControllerBase
    {
        protected readonly IFileStorageService FileService;
        protected readonly ILogger<BaseFileController> Logger;
        protected abstract string Category { get; }

        protected BaseFileController(IFileStorageService fileService, ILogger<BaseFileController> logger)
        {
            FileService = fileService;
            Logger = logger;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest($"No {Category.ToLower()} file uploaded");

                string extension = Path.GetExtension(file.FileName);
                if (!FileService.ValidateFileExtension(extension, Category))
                {
                    return BadRequest($"Unsupported file type for {Category}. Allowed extensions vary by category.");
                }

                var relativePath = await FileService.SaveFileAsync(file, Category);

                
                return Ok(new 
                { 
                    Message = $"{Category} uploaded successfully", 
                    FilePath = relativePath,
                    DownloadUrl = $"{Request.Scheme}://{Request.Host}/api/{Category.ToLower()}/download/{Path.GetFileName(relativePath)}"
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error uploading {Category}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("download/{fileName}")]
        public async Task<IActionResult> Download(string fileName, [FromQuery] bool preview = false)
        {
            try
            {
                // Strict check on fetch: Ensure the file being requested matches the category
                string extension = Path.GetExtension(fileName);
                if (!FileService.ValidateFileExtension(extension, Category))
                {
                    return BadRequest($"Access Denied: The file type of '{fileName}' does not match the '{Category}' category.");
                }

                var (stream, contentType, name) = await FileService.GetFileAsync(Category, fileName);
                
                if (preview)
                {
                    // Explicitly tell the browser to show the file inline
                    Response.Headers.Append("Content-Disposition", "inline");
                    return File(stream, contentType, enableRangeProcessing: true);
                }
                
                return File(stream, contentType, fileName, enableRangeProcessing: true);

            }
            catch (FileNotFoundException)
            {
                return NotFound($"{Category} file not found");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error downloading {Category}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }



        [HttpPut("update/{fileName}")]
        public async Task<IActionResult> Update(string fileName, IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("New file content is required");

                string extension = Path.GetExtension(file.FileName);
                if (!FileService.ValidateFileExtension(extension, Category))
                {
                    return BadRequest($"Unsupported file type for {Category}.");
                }

                if (!FileService.FileExists(Category, fileName))

                    return NotFound($"{Category} file to update not found");

                // Delete old file
                FileService.DeleteFile(Category, fileName);

                // Save new file (we keep categorized folder but generate new GUID as per original design, 
                // OR we could try to keep same name if preferred. Using original design of unique names.)
                var relativePath = await FileService.SaveFileAsync(file, Category);

                return Ok(new
                {
                    Message = $"{Category} updated successfully",
                    OldFile = fileName,
                    NewFile = Path.GetFileName(relativePath),
                    DownloadUrl = $"{Request.Scheme}://{Request.Host}/api/{Category.ToLower()}/download/{Path.GetFileName(relativePath)}"
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error updating {Category}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("delete/{fileName}")]
        public IActionResult Delete(string fileName)
        {
            try
            {
                FileService.DeleteFile(Category, fileName);
                return Ok(new { Message = $"{Category} file deleted successfully" });
            }
            catch (FileNotFoundException)
            {
                return NotFound($"{Category} file not found");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error deleting {Category}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("list")]
        public IActionResult List()
        {
            var allFiles = FileService.GetFilesByCategory(Category);
            // Final safety filter: ensure only files matching category rules are listed
            var validFiles = allFiles.Where(f => FileService.ValidateFileExtension(Path.GetExtension(f), Category));
            return Ok(validFiles);
        }

    }
}


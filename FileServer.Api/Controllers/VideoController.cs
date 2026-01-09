using FileServer.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileServer.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VideoController : BaseFileController
    {
        public VideoController(IFileStorageService fileService, ILogger<VideoController> logger) 
            : base(fileService, logger) { }

        protected override string Category => "Video";
    }
}

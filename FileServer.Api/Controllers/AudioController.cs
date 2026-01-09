using FileServer.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileServer.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AudioController : BaseFileController
    {
        public AudioController(IFileStorageService fileService, ILogger<AudioController> logger) 
            : base(fileService, logger) { }

        protected override string Category => "Audio";
    }
}

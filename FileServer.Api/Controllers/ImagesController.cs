using FileServer.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileServer.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImagesController : BaseFileController
    {
        public ImagesController(IFileStorageService fileService, ILogger<ImagesController> logger) 
            : base(fileService, logger) { }

        protected override string Category => "Images";
    }
}

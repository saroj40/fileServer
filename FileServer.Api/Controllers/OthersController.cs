using FileServer.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileServer.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OthersController : BaseFileController
    {
        public OthersController(IFileStorageService fileService, ILogger<OthersController> logger) 
            : base(fileService, logger) { }

        protected override string Category => "Others";
    }
}

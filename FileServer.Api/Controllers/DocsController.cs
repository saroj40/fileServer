using FileServer.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileServer.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocsController : BaseFileController
    {
        public DocsController(IFileStorageService fileService, ILogger<DocsController> logger) 
            : base(fileService, logger) { }

        protected override string Category => "Docs";
    }
}

using FileServer.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileServer.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PdfController : BaseFileController
    {
        public PdfController(IFileStorageService fileService, ILogger<PdfController> logger) 
            : base(fileService, logger) { }

        protected override string Category => "Pdf";
    }
}

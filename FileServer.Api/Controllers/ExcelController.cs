using FileServer.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileServer.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExcelController : BaseFileController
    {
        public ExcelController(IFileStorageService fileService, ILogger<ExcelController> logger) 
            : base(fileService, logger) { }

        protected override string Category => "Excel";
    }
}

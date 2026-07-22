using Microsoft.AspNetCore.Mvc;

namespace Template.Infrastructure.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly IFilesService _service;
        private readonly ILogger<FilesController> _logger;

        public FilesController(IFilesService service, ILogger<FilesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpPost(Name = "UploadFile")]
        public async Task<IActionResult> Upload(string userMail, IFormFile file)
        {
            _logger.LogInformation($"Uploading file for user: {userMail}, FileName: {file.FileName}");

            await _service.UploadAsync(userMail, file);
            return Ok();
        }
    }
}

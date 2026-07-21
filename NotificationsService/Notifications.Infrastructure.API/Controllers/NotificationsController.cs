using Microsoft.AspNetCore.Mvc;
using Notifications.Domain.Entities;
using Notifications.Domain.Services;

namespace Notifications.Infrastructure.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly ILogger<NotificationsController> _logger;
        private readonly INotificationsService _service;

        public NotificationsController(ILogger<NotificationsController> logger, INotificationsService notificationsService)
        {
            _logger = logger;
            _service = notificationsService;
        }

        [HttpGet]
        public async Task<IActionResult> Get(int page = 1, int pageSize = 10)
        {
            if (page <= 0 || pageSize <= 0)
            {
                _logger.LogInformation($"Invalid pagination parameters: Page = {page}, PageSize = {pageSize}");
                return BadRequest("Page and PageSize must be greater than zero.");
            }

            var notifications = _service.GetPaginated(page, pageSize);
            if (notifications == null)
                return NotFound();

            return Ok(notifications);
        }
    }
}

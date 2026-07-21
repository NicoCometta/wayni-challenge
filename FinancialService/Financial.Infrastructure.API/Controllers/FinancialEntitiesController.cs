using Financial.Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace Financial.Infrastructure.API.Controllers
{
    [ApiController]
    [Route("api/entidades")]
    public class FinancialEntitiesController : ControllerBase
    {
        private readonly IFinancialEntitiesService _service;

        public FinancialEntitiesController(IFinancialEntitiesService financialEntitiesService)
        {
            _service = financialEntitiesService;
        }

        [HttpGet("{cuil}")]
        public async Task<IActionResult> Get(int page = 1, int pageSize = 10)
        {
            if (page <= 0 || pageSize <= 0)
            {
                return BadRequest("Page and PageSize must be greater than zero.");
            }

            var financialEntity = _service.GetPaginated(page, pageSize);
            if (financialEntity == null)
                return NotFound();

            return Ok(financialEntity);
        }
    }
}

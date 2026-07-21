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
        public async Task<IActionResult> Get(string cuil)
        {
            var financialEntity = await _service.GetFinancialEntityByCuilAsync(cuil);
            if (financialEntity == null)
                return NotFound();

            return Ok(financialEntity);
        }
    }
}

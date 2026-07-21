using Financial.Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace Financial.Infrastructure.API.Controllers
{
    [ApiController]
    [Route("api/deudores")]
    public class DebtorController : ControllerBase
    {
        private readonly IDebtorService _service;

        public DebtorController(IDebtorService debtorService)
        {
            _service = debtorService;
        }

        [HttpGet("{cuil}")]
        public async Task<IActionResult> Get(string cuil)
        {
            var debtor = await _service.GetDebtorByCuilAsync(cuil);
            if (debtor == null)
                return NotFound();

            return Ok(debtor);
        }

        [HttpGet("/top/{quantity}")]
        public async Task<IActionResult> GetTopDebtors(int quantity)
        {
            // Implementation for fetching top debtors
            var debtors = await _service.GetTopDebtorByAsync(quantity);
            
            return Ok(debtors);
        }
    }
}

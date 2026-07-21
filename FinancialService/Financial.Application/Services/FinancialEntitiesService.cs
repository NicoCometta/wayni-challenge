using Financial.Domain.Entities;
using Financial.Domain.Persistance;
using Financial.Domain.Services;
using Microsoft.Extensions.Logging;
using Template.Domain.Services;

namespace Financial.Application.Services
{
    public class FinancialEntitiesService : BaseService<FinancialEntity>, IFinancialEntitiesService
    {
        private readonly ILogger<FinancialEntitiesService> _logger;

        public FinancialEntitiesService(IUnitOfWork<ApplicationDbContext> unitOfWork, ILogger<FinancialEntitiesService> logger)
            : base(unitOfWork)
        {
            _logger = logger;
        }

        public IEnumerable<FinancialEntity> GetPaginated(int pageNumber, int pageSize)
        {
            return base.GetPaginated(pageNumber, pageSize);
        }
    }
}

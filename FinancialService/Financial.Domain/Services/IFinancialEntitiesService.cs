using Financial.Domain.Entities;

namespace Financial.Domain.Services
{
    public interface IFinancialEntitiesService
    {
        IEnumerable<FinancialEntity> GetPaginated(int pageNumber, int pageSize);
    }
}

using Financial.Domain.Entities;
using Financial.Domain.Events;

namespace Financial.Domain.Services
{
    public interface IDebtorService
    {
        Task<Debtor?> GetDebtorByCuilAsync(string cuil);
        Task<List<Debtor>> GetTopDebtorByAsync(int quantity);
        Task ProcessFileUploadedEventAsync(IEvent @event, CancellationToken cancellationToken = default);
    }
}

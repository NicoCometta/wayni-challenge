using Notifications.Domain.DTOs;
using Notifications.Domain.Events;

namespace Notifications.Domain.Services
{
    public interface INotificationsService
    {
        IEnumerable<IDto> GetPaginated(int page, int pageSize);
        Task SendEmailAsync(IEvent processedFileEvent, CancellationToken stoppingToken);
    }
}

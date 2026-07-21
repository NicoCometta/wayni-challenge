using Notifications.Domain.Entities;
using Notifications.Domain.Events;

namespace Notifications.Domain.Services
{
    public interface INotificationsService
    {
        IEnumerable<Notification> GetPaginated(int page, int pageSize);
        Task SendEmailAsync(IEvent processedFileEvent, CancellationToken stoppingToken);
    }
}

using Notifications.Domain.Events;

namespace Notifications.Application.Adapters
{
    public interface IEventsPublisher
    {
        Task PublishAsync(IEvent @event);
    }
}

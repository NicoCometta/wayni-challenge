using Financial.Domain.Events;

namespace Financial.Application.Adapters
{
    public interface IEventsPublisher
    {
        Task PublishAsync(IEvent @event);
    }
}

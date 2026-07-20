using FilesManager.Domain.Events;

namespace FilesManager.Application.Adapters
{
    public interface IEventsPublisher
    {
        Task PublishAsync(IEvent @event);
    }
}

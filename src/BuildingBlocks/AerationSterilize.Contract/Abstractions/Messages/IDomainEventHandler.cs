using MediatR;

namespace Contracts.Abstractions.Messages;
public interface IDomainEventHandler<TEvent> : INotificationHandler<TEvent>
    where TEvent : IDomainEvent
{
}

using MediatR;

namespace Contracts.Abstractions.Messages;
public interface IDomainEvent : INotification
{
    Guid Id { get; init; }
}

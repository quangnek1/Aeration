using MediatR;
using Shared.Seedwork;

namespace Contracts.Abstractions.Messages;
public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}

using VZ.CQRS.Command;
using VZ.CQRS.Query;

namespace VZ.CQRS;

public interface ICommandDispatcher
{
    Task<TResponse> Send<TRequest, TResponse>(TRequest request, CancellationToken cancellationToken)
        where TRequest : ICommand<TResponse>;
}

public interface IQueryDispatcher
{
    Task<TResponse> Send<TRequest, TResponse>(TRequest request, CancellationToken cancellationToken)
        where TRequest : IQuery<TResponse>;
}
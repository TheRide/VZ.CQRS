using VZ.CQRS.Command;
using VZ.CQRS.Decorators;
using VZ.CQRS.Query;

namespace VZ.CQRS;

public class Dispatcher(IServiceProvider serviceProvider) : IQueryDispatcher, ICommandDispatcher
{
    async Task<TResponse> IQueryDispatcher.Send<TRequest, TResponse>(TRequest request,
        CancellationToken cancellationToken)
    {
        return await SendInternal<TRequest, TResponse>(
            request,
            typeof(IQueryHandler<,>),
            cancellationToken
        );
    }

    async Task<TResponse> ICommandDispatcher.Send<TRequest, TResponse>(TRequest request,
        CancellationToken cancellationToken)
    {
        return await SendInternal<TRequest, TResponse>(
            request,
            typeof(ICommandHandler<,>),
            cancellationToken
        );
    }

    private async Task<TResponse> SendInternal<TRequest, TResponse>(
        TRequest request,
        Type handlerInterfaceType,
        CancellationToken cancellationToken)
    {
        var closedHandlerType = handlerInterfaceType.MakeGenericType(typeof(TRequest), typeof(TResponse));

        if (serviceProvider.GetService(closedHandlerType) is not IRequestHandler<TRequest, TResponse> handler)
        {
            throw new InvalidOperationException(
                $"No Handler found for the request: {typeof(TRequest).Name} and return type: {typeof(TResponse).Name}.");
        }

        RequestHandlerDelegate<TResponse> handlerDelegate = ct => handler.Handle(request, ct);

        var behaviors = GetPipelineBehaviors<TRequest, TResponse>();
        foreach (var behavior in behaviors.Reverse())
        {
            var next = handlerDelegate;
            handlerDelegate = ct => behavior.Handle(request, next, ct);
        }

        return await handlerDelegate(cancellationToken);
    }

    private IEnumerable<IPipelineBehavior<TRequest, TResponse>> GetPipelineBehaviors<TRequest, TResponse>()
    {
        return serviceProvider.GetServices<IPipelineBehavior<TRequest, TResponse>>();
    }
}
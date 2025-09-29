using MediatR;

namespace ProjetoAluguel.Application.Common
{
    public interface ICommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
        where TCommand : IRequest<TResponse>
    {
    }

    public interface ICommandHandler<TCommand> : IRequestHandler<TCommand>
        where TCommand : IRequest
    {
    }
}


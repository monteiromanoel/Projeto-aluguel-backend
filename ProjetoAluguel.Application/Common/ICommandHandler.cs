using LiteBus.Commands.Abstractions;

namespace ProjetoAluguel.Application.Common
{
    public interface ICommandHandler<TCommand, TResponse> : LiteBus.Commands.Abstractions.ICommandHandler<TCommand, TResponse>
        where TCommand : ICommand<TResponse>
    {
    }

    public interface ICommandHandler<TCommand> : LiteBus.Commands.Abstractions.ICommandHandler<TCommand>
        where TCommand : ICommand
    {
    }
}


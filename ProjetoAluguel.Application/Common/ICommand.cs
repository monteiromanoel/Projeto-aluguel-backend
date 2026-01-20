using LiteBus.Commands.Abstractions;

namespace ProjetoAluguel.Application.Common
{
    public interface ICommand<TResponse> : LiteBus.Commands.Abstractions.ICommand<TResponse>
    {
    }

    public interface ICommand : LiteBus.Commands.Abstractions.ICommand
    {
    }
}


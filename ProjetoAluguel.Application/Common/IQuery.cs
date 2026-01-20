using LiteBus.Queries.Abstractions;

namespace ProjetoAluguel.Application.Common
{
    public interface IQuery<TResponse> : LiteBus.Queries.Abstractions.IQuery<TResponse>
    {
    }
}


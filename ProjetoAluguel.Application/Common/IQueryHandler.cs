using LiteBus.Queries.Abstractions;

namespace ProjetoAluguel.Application.Common
{
    public interface IQueryHandler<TQuery, TResponse> : LiteBus.Queries.Abstractions.IQueryHandler<TQuery, TResponse>
        where TQuery : IQuery<TResponse>
    {
    }
}


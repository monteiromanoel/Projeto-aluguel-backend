using MediatR;

namespace ProjetoAluguel.Application.Common
{
    public interface IQuery<TResponse> : IRequest<TResponse>
    {
    }
}


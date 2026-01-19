using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.DTOs.Property;

namespace ProjetoAluguel.Application.Queries.Property
{
    public class GetPropertyByIdQuery : IQuery<ResponseGetPropertyDto>
    {
        public Guid Id { get; set; }
    }
}

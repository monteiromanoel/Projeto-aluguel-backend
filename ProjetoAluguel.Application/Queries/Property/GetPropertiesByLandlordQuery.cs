using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.DTOs.Property;

namespace ProjetoAluguel.Application.Queries.Property
{
    public class GetPropertiesByLandlordQuery : IQuery<List<ResponseGetPropertyDto>>
    {
        public Guid LandlordId { get; set; }
    }
}

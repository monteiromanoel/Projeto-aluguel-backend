using ProjetoAluguel.Application.Common;

namespace ProjetoAluguel.Application.Queries.Property
{
    public class GetPropertiesByLandlordQuery : IQuery<List<Domain.Entities.Property>>
    {
        public Guid LandlordId { get; set; }
    }
}

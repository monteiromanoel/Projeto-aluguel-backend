using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.DTOs.Address;
using ProjetoAluguel.Application.DTOs.Property;
using ProjetoAluguel.Application.Interfaces.Respository;
using ProjetoAluguel.Application.Queries.Property;

namespace ProjetoAluguel.Application.Handlers.Property
{
    public class GetPropertiesByLandlordHandler : IQueryHandler<GetPropertiesByLandlordQuery, List<ResponseGetPropertyDto>>
    {
        private readonly IPropertyRepository _propertyRepository;

        public GetPropertiesByLandlordHandler(IPropertyRepository propertyRepository)
        {
            _propertyRepository = propertyRepository;
        }
        public async Task<List<ResponseGetPropertyDto>> HandleAsync(GetPropertiesByLandlordQuery query, CancellationToken cancellationToken = default)
        {
            var propertiesDb = await _propertyRepository.GetByLandlordIdAsync(query.LandlordId);
            var result = propertiesDb.Select(MapToResponseDto).ToList();
            return result;
        }

        private static ResponseGetPropertyDto MapToResponseDto(Domain.Entities.Property property)
        {
            return new ResponseGetPropertyDto
            {
                Id = property.Id,
                LandlordId = property.LandlordId,
                Address = new ResultAddressDto
                {
                    Street = property.Address.Street,
                    District = property.Address.District,
                    City = property.Address.City,
                    State = property.Address.State,
                    ZipCode = property.Address.ZipCode,
                    Number = property.Address.Number,
                    Complement = property.Address.Complement
                },
                Description = property.Description,
                CreatedAt = property.CreatedAt,
                UpdatedAt = property.UpdatedAt
            };
        }
    }
}

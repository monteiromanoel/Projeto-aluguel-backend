using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.DTOs.Address;
using ProjetoAluguel.Application.DTOs.Property;
using ProjetoAluguel.Application.Interfaces.Respository;
using ProjetoAluguel.Application.Queries.Property;

namespace ProjetoAluguel.Application.Handlers.Property
{
    public class GetPropertyByIdHandler : IQueryHandler<GetPropertyByIdQuery, ResponseGetPropertyDto>
    {
        private readonly IPropertyRepository _propertyRepository;

        public GetPropertyByIdHandler(IPropertyRepository propertyRepository)
        {
            _propertyRepository = propertyRepository;
        }

        public async Task<ResponseGetPropertyDto> HandleAsync(GetPropertyByIdQuery query, CancellationToken cancellationToken = default)
        {
            var propertyDb = await _propertyRepository.GetByIdAsync(query.Id);
            var result = MapToResponseDto(propertyDb);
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
                    Id = property.Address.Id,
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

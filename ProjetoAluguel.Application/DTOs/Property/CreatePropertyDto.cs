using ProjetoAluguel.Application.DTOs.Address;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.DTOs.Property
{
    public class CreatePropertyDto
    {
        public Guid LandlordId { get; set; }
        public CreateAddressDto Address { get; set; }
        public string Description { get; set; }
        public decimal? CondoFee { get; set; }
        public decimal? PropertyTax { get; set; }
        public PropertyTypeEnum PropertyType { get; set; }
        public List<string>? ImagesUrl { get; set; }
    }
}

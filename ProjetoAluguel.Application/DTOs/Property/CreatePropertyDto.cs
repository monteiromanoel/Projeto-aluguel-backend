using ProjetoAluguel.Application.DTOs.Address;

namespace ProjetoAluguel.Application.DTOs.Property
{
    public class CreatePropertyDto
    {
        public Guid LandlordId { get; set; }
        public CreateAddressDto Address { get; set; }
        public string Description { get; set; }
        public List<string>? ImagesUrl { get; set; }
    }
}

using ProjetoAluguel.Application.DTOs.Address;

namespace ProjetoAluguel.Application.DTOs.Property
{
    public class ResponseGetPropertyDto
    {
        public Guid Id { get; set; }
        public ResultAddressDto Address { get; set; }
        public Guid LandlordId { get; set; }
        public string Description { get; set; }
        public List<string>? ImagesUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Domain.Entities
{
    public class Property
    {
        public Guid Id { get; set; }
        public Guid AddressId { get; set; }
        public Address Address { get; set; }
        public Guid LandlordId { get; set; }
        public User Landlord { get; set; }
        public PropertyTypeEnum PropertyType { get; set; }
        public decimal? CondoFee { get; set; }
        public decimal? PropertyTax { get; set; }
        public string Description { get; set; }
        public List<string>? ImagesUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        protected Property() { }

        public Property(Guid landlordId, PropertyTypeEnum propertyType, decimal? condoFee, decimal? propertyTax, string description, List<string>? imagesUrl)
        {
            Id = Guid.NewGuid();
            LandlordId = landlordId;
            PropertyType = propertyType;
            CondoFee = condoFee;
            PropertyTax = propertyTax;
            Description = description;
            ImagesUrl = imagesUrl;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}

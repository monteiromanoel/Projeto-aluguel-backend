namespace ProjetoAluguel.Domain.Entities
{
    public class Property
    {
        public Guid Id { get; set; }
        public Guid AddressId { get; set; }
        public Address Address { get; set; }
        public Guid LandlordId { get; set; }
        public string Description { get; set; }
        public List<string>? ImagesUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Property()
        {

        }
    }
}

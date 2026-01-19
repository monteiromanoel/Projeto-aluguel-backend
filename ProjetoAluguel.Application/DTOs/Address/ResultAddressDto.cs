namespace ProjetoAluguel.Application.DTOs.Address
{
    public class ResultAddressDto
    {
        public Guid Id { get; set; }
        public string Street { get; set; }
        public int Number { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string? Complement { get; set; }

    }
}

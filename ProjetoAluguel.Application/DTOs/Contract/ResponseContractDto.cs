namespace ProjetoAluguel.Application.DTOs.Contract
{
    public class ResponseContractDto
    {
        public Guid Id { get; set; }
        public Domain.Entities.Property Property { get; set; }
        public Domain.Entities.User Tenant { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int ContractTime { get; set; } // em meses
        public decimal MonthlyRent { get; set; }
        public int PaymentDueDay { get; set; }
        public decimal DepositAmount { get; set; }
        public bool IsActive { get; set; }
        public int Version { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

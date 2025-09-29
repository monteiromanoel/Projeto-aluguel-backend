namespace ProjetoAluguel.Domain.Entities
{
    public class Payment
    {
        public Guid Id { get; set; }
        public Guid ContractId { get; set; }
        public Guid TenantId { get; set; }
        public DateTime PaymentDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Amount { get; set; }
        public decimal? LateFee { get; set; }
        public bool IsPaid { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Payment() { }
    }
}

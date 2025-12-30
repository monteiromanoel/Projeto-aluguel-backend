namespace ProjetoAluguel.Domain.Entities;
public class Contract
{
    public Guid Id { get; set; }
    public Guid PropertyId { get; set; }
    public Property Property { get; set; }

    public Guid TenantId { get; set; }
    public User Tenant { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int ContractTime { get; set; } // em meses
    public decimal MonthlyRent { get; set; }
    public decimal DepositAmount { get; set; }
    public bool IsActive { get; set; }
    public int Version { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Contract() { }

    public static DateTime CalculateEndDate(DateTime startDate, int months)
    {
        return startDate.AddMonths(months).AddDays(-1);
    }
}


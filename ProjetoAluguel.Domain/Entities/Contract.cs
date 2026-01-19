namespace ProjetoAluguel.Domain.Entities;
public class Contract
{
    public Guid Id { get; set; }
    public Guid PropertyId { get; set; }
    public Property Property { get; set; }

    public Guid TenantId { get; set; } // dado de relacionamento
    public User Tenant { get; set; } // dado de transição

    // Template utilizado
    public Guid ContractTemplateVersionId { get; set; }
    public ContractTemplateVersion TemplateVersion { get; set; }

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

    protected Contract() { }

    public Contract(
        Guid propertyId, 
        Guid tenantId, 
        DateTime startDate, 
        int contractTime, 
        decimal monthlyRent, 
        decimal depositAmount, 
        int paymentDueDay,
        Guid contractTemplateVersionId
        )
    {
        Id = Guid.NewGuid();
        PropertyId = propertyId;
        TenantId = tenantId;
        StartDate = startDate;
        ContractTime = contractTime;
        MonthlyRent = monthlyRent;
        DepositAmount = depositAmount;
        PaymentDueDay = paymentDueDay;
        ContractTemplateVersionId = contractTemplateVersionId;
        EndDate = CalculateEndDate(startDate, contractTime);
        IsActive = true;
        Version = 1;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public static DateTime CalculateEndDate(DateTime startDate, int months)
    {
        return startDate.AddMonths(months).AddDays(-1);
    }
}


using MediatR;

namespace ProjetoAluguel.Application.Commands.Contract
{
    public class CreateContractCommand : IRequest<Guid>
    {
        public Guid PropertyId { get; set; }
        public Guid TenantId { get; set; }
        public DateTime StartDate { get; set; }
        public int ContractTime { get; set; } // em meses
        public decimal MonthlyRent { get; set; }
        public decimal DepositAmount { get; set; }
        public int PaymentDueDay { get; set; }
        public int ContractTemplateVersion { get; set; }
        }
}

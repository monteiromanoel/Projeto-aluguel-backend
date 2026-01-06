using FluentValidation;
using ProjetoAluguel.Application.Commands.Contract;
using ProjetoAluguel.Application.DTOs.Address;

namespace ProjetoAluguel.Application.Validators.Contract
{
    public class CreateContractCommandValidator : AbstractValidator<CreateContractCommand>
    {
        public CreateContractCommandValidator()
        {
            RuleFor(x => x.PropertyId)
                .NotEmpty().WithMessage("O campo PropertyId é obrigatório.");
            RuleFor(x => x.TenantId)
                .NotEmpty().WithMessage("O campo TenantId é obrigatório.");
            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("O campo StartDate é obrigatório.")
                .GreaterThanOrEqualTo(DateTime.UtcNow.Date).WithMessage("O campo StartDate deve ser uma data futura ou igual a hoje.");
            RuleFor(x => x.ContractTime)
                .GreaterThan(0).WithMessage("O campo ContractTime deve ser maior que zero.");
            RuleFor(x => x.MonthlyRent)
                .GreaterThan(0).WithMessage("O campo MonthlyRent deve ser maior que zero.");
            RuleFor(x => x.DepositAmount)
                .GreaterThanOrEqualTo(0).WithMessage("O campo DepositAmount não pode ser negativo.");
            RuleFor(x => x.PaymentDueDay) // validar melhor com meses do ano, como finalizando em 30, 28 ou 29 dias.
                .GreaterThan(0)
                .LessThan(32)
                .WithMessage("O campo PaymentDueDay deve ser um dia de vencimento válido.");
        }
    }
}

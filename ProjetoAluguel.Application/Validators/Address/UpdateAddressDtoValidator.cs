using FluentValidation;
using ProjetoAluguel.Application.DTOs.Address;

namespace ProjetoAluguel.Application.Validators.Address
{
    public class UpdateAddressDtoValidator : AbstractValidator<UpdateAddressDto>
    {
        public UpdateAddressDtoValidator()
        {
            RuleFor(x => x.Street)
                .NotEmpty().WithMessage("O campo Street é obrigatório.")
                .MaximumLength(200).WithMessage("O campo Street deve ter no máximo 200 caracteres.");

            RuleFor(x => x.Number)
                .GreaterThan(0).WithMessage("O campo Number deve ser maior que zero.");

            RuleFor(x => x.District)
                .NotEmpty().WithMessage("O campo District é obrigatório.")
                .MaximumLength(100).WithMessage("O campo District deve ter no máximo 100 caracteres.");

            RuleFor(x => x.City)
                .NotEmpty().WithMessage("O campo City é obrigatório.")
                .MaximumLength(100).WithMessage("O campo City deve ter no máximo 100 caracteres.");

            RuleFor(x => x.State)
                .NotEmpty().WithMessage("O campo State é obrigatório.")
                .MaximumLength(50).WithMessage("O campo State deve ter no máximo 50 caracteres.");

            RuleFor(x => x.ZipCode)
                .NotEmpty().WithMessage("O campo ZipCode é obrigatório.")
                .MaximumLength(10).WithMessage("O campo ZipCode deve ter no máximo 10 caracteres.");

            RuleFor(x => x.Complement)
                .NotEmpty().WithMessage("O campo Complement é obrigatório.")
                .MaximumLength(100).WithMessage("O campo Complement deve ter no máximo 100 caracteres.");
        }
    }
}



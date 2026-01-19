using FluentValidation;
using ProjetoAluguel.Application.Commands.Property;
using ProjetoAluguel.Application.Commands.User;
using ProjetoAluguel.Application.Validators.Address;

namespace ProjetoAluguel.Application.Validators.Property
{
    public class CreatePropertyCommandValidator : AbstractValidator<CreatePropertyCommand>
    {
        public CreatePropertyCommandValidator() 
        {
            RuleFor(x => x.CreatePropertyDto)
                .NotNull().WithMessage("CreatePropertyDto é obrigatório.");
            When(x => x.CreatePropertyDto != null, () =>
            {
                RuleFor(x => x.CreatePropertyDto.LandlordId)
                    .NotEmpty().WithMessage("O campo LandlordId é obrigatório.");
                RuleFor(x => x.CreatePropertyDto.Address)
                    .NotNull().WithMessage("O campo Address é obrigatório.")
                    .SetValidator(new CreateAddressDtoValidator());
                RuleFor(x => x.CreatePropertyDto.Description)
                    .NotEmpty().WithMessage("O campo Description é obrigatório.")
                    .MaximumLength(500).WithMessage("O campo Description deve ter no máximo 500 caracteres.");
                RuleFor(x => x.CreatePropertyDto.PropertyType)
                    .IsInEnum().WithMessage("O campo PropertyType deve ser um valor válido.");
                RuleFor(x => x.CreatePropertyDto.CondoFee)
                    .GreaterThanOrEqualTo(0).When(x => x.CreatePropertyDto.CondoFee.HasValue)
                    .WithMessage("O campo CondoFee deve ser maior ou igual a zero.");
                RuleFor(x => x.CreatePropertyDto.PropertyTax)
                    .GreaterThanOrEqualTo(0).When(x => x.CreatePropertyDto.PropertyTax.HasValue)
                    .WithMessage("O campo PropertyTax deve ser maior ou igual a zero.");
                RuleForEach(x => x.CreatePropertyDto.ImagesUrl)
                    .MaximumLength(200).WithMessage("Cada URL de imagem deve ter no máximo 200 caracteres.");
            });
        }
    }
}

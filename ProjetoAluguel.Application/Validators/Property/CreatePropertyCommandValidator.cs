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
                RuleForEach(x => x.CreatePropertyDto.ImagesUrl)
                    .MaximumLength(200).WithMessage("Cada URL de imagem deve ter no máximo 200 caracteres.");
            });
        }
    }
}

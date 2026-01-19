using FluentValidation;
using ProjetoAluguel.Application.Commands.User;
using ProjetoAluguel.Application.DTOs.Address;
using ProjetoAluguel.Application.Validators.Address;

namespace ProjetoAluguel.Application.Validators.User
{
    public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
    {
        public UpdateUserCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("O Id é obrigatório.");

            RuleFor(x => x.Dto)
                .NotNull().WithMessage("O UpdateUserDto é obrigatório.");

            When(x => x.Dto != null, () =>
            {
                RuleFor(x => x.Dto.Name)
                    .NotEmpty().WithMessage("O campo Name é obrigatório.")
                    .MaximumLength(200).WithMessage("O campo Name deve ter no máximo 200 caracteres.");

                RuleFor(x => x.Dto.Document)
                    .NotEmpty().WithMessage("O campo Document é obrigatório.")
                    .MaximumLength(20).WithMessage("O campo Document deve ter no máximo 20 caracteres.");

                // LandlordAddress é opcional no update (pode ser null se não quiser atualizar)
                // Mas se for fornecido, deve ser válido
                RuleFor(x => x.Dto.LandlordAddress)
                    .SetValidator(new UpdateAddressDtoValidator())
                    .When(x => x.Dto.LandlordAddress != null);
            });
        }
    }
}



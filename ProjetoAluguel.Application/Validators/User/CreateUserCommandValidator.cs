using FluentValidation;
using ProjetoAluguel.Application.Commands.User;
using ProjetoAluguel.Application.DTOs.Address;
using ProjetoAluguel.Application.Validators.Address;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.Validators.User
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(x => x.CreateUserDTO)
                .NotNull().WithMessage("CreateUserDTO é obrigatório.");

            When(x => x.CreateUserDTO != null, () =>
            {
                RuleFor(x => x.CreateUserDTO.Name)
                    .NotEmpty().WithMessage("O campo Name é obrigatório.")
                    .MaximumLength(200).WithMessage("O campo Name deve ter no máximo 200 caracteres.");

                RuleFor(x => x.CreateUserDTO.Document)
                    .NotEmpty().WithMessage("O campo Document é obrigatório.")
                    .MaximumLength(20).WithMessage("O campo Document deve ter no máximo 20 caracteres.");

                RuleFor(x => x.CreateUserDTO.UserType)
                    .IsInEnum().WithMessage("O campo UserType deve ser um valor válido do enum.");

                // Validação condicional: LandlordAddress é obrigatório apenas quando UserType é Landlord
                When(x => x.CreateUserDTO.UserType == UserTypeEnum.Landlord, () =>
                {
                    RuleFor(x => x.CreateUserDTO.LandlordAddress)
                        .NotNull().WithMessage("O campo LandlordAddress é obrigatório para usuários do tipo Landlord.")
                        .SetValidator(new CreateAddressDtoValidator());
                });

                // Quando UserType é Tenant, não validar LandlordAddress (pode ser null)
                // Não há necessidade de validação específica para Tenant neste caso
            });
        }
    }
}


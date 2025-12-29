using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.DTOs.User;

namespace ProjetoAluguel.Application.Commands.User
{
    public class UpdateUserCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public UpdateUserDto Dto { get; set; }

        public UpdateUserCommand(Guid id, UpdateUserDto dto)
        {
            Id = id;
            Dto = dto;
        }
    }
}

using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.Commands.User
{
    public class CreateUserCommand : ICommand<Guid>
    {
        public string Name { get; set; }
        public string Document { get; set; }
        public UserTypeEnum UserType { get; set; }
    }
}

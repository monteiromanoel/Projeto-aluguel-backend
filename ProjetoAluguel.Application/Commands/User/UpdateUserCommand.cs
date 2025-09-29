using ProjetoAluguel.Application.Common;

namespace ProjetoAluguel.Application.Commands.User
{
    public class UpdateUserCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Document { get; set; }
    }
}

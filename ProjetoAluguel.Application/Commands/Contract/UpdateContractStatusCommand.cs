using ProjetoAluguel.Application.Common;

namespace ProjetoAluguel.Application.Commands.Contract
{
    public class UpdateContractStatusCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
    }
}

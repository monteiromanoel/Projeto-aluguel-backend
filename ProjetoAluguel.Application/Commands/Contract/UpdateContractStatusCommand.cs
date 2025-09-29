using MediatR;

namespace ProjetoAluguel.Application.Commands.Contract
{
    public class UpdateContractStatusCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
    }
}

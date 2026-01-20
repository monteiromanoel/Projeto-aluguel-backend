using ProjetoAluguel.Application.Commands.Contract;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces.Respository;

namespace ProjetoAluguel.Application.Handlers.Contract
{
    public class UpdateContractStatusHandler : ICommandHandler<UpdateContractStatusCommand, bool>
    {
        private readonly IContractRepository _contractRepository;

        public UpdateContractStatusHandler(IContractRepository contractRepository)
        {
            _contractRepository = contractRepository;
        }

        public async Task<bool> HandleAsync(UpdateContractStatusCommand command, CancellationToken cancellationToken = default)
        {
            var contract = await _contractRepository.GetByIdAsync(command.Id);
            if (contract == null)
                return false;

            contract.IsActive = command.IsActive;
            await _contractRepository.UpdateAsync(contract);

            return true;
        }
    }
}

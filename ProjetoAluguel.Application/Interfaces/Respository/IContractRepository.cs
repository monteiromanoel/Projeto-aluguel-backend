using ProjetoAluguel.Application.DTOs.Contract;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Interfaces.Respository
{
    public interface IContractRepository
    {
        Task<Contract> GetByIdAsync(Guid id);
        Task<List<Contract>> GetActiveByTenantIdAsync(Guid tenantId);
        Task<List<Contract>> GetByPropertyIdAsync(Guid propertyId);
        Task<Contract> CreateAsync(Contract contract);
        Task<Contract> UpdateAsync(Contract contract);
        Task<bool> DeleteAsync(Guid id);
        Task<Contract?> GetByIdForRenderingAsync(Guid id);
    }
}

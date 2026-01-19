using Microsoft.EntityFrameworkCore;
using ProjetoAluguel.Application.Interfaces.Respository;
using ProjetoAluguel.Domain.Entities;
using ProjetoAluguel.Infrastructure.Data;

namespace ProjetoAluguel.Infrastructure.Persistence.Repositories
{
    public class ContractRepository : IContractRepository
    {
        private readonly ApplicationDbContext _context;

        public ContractRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Contract> GetByIdAsync(Guid id)
        {
            return await _context.Contracts
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Contract>> GetActiveByTenantIdAsync(Guid tenantId)
        {
            return await _context.Contracts
                .Where(c => c.TenantId == tenantId && c.IsActive)
                .ToListAsync();
        }

        public async Task<List<Contract>> GetByPropertyIdAsync(Guid propertyId)
        {
            return await _context.Contracts
                .Where(c => c.PropertyId == propertyId)
                .ToListAsync();
        }

        public async Task<Contract> CreateAsync(Contract contract)
        {
            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();
            return contract;
        }

        public async Task<Contract> UpdateAsync(Contract contract)
        {
            contract.UpdatedAt = DateTime.UtcNow;
            _context.Contracts.Update(contract);
            await _context.SaveChangesAsync();
            return contract;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var contract = await _context.Contracts.FindAsync(id);
            if (contract == null)
                return false;

            _context.Contracts.Remove(contract);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Contract?> GetByIdForRenderingAsync(Guid id)
        {
            return await _context.Contracts
                .Include(c => c.Tenant)
                    .ThenInclude(t => t.Address)

                .Include(c => c.Property)
                    .ThenInclude(p => p.Address)

                .Include(c => c.Property)
                    .ThenInclude(p => p.Landlord)
                        .ThenInclude(l => l.Address)

                .Include(c => c.TemplateVersion)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using ProjetoAluguel.Application.Interfaces.Respository;
using ProjetoAluguel.Domain.Entities;
using ProjetoAluguel.Infrastructure.Data;

namespace ProjetoAluguel.Infrastructure.Persistence.Repositories
{
    public class ContractTemplateRepository : IContractTemplateRepository
    {
        private readonly ApplicationDbContext _context;

        public ContractTemplateRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ContractTemplate?> GetByIdAsync(Guid id)
        {
            return await _context.ContractTemplates
                .FirstOrDefaultAsync(ct => ct.Id == id);
        }

        public async Task<ContractTemplate?> GetByNameAsync(string name)
        {
            return await _context.ContractTemplates
                .FirstOrDefaultAsync(ct => ct.Name == name);
        }

        public async Task<bool> AddAsync(ContractTemplate template, CancellationToken cancellationToken)
        {
            var createdTemplate = await _context.ContractTemplates.AddAsync(template, cancellationToken);
            if (createdTemplate.Entity == null)
                return false;
            
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

using Microsoft.EntityFrameworkCore;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Entities;
using ProjetoAluguel.Infrastructure.Data;

namespace ProjetoAluguel.Infrastructure.Persistence.Repositories
{
    public class ContractTemplateVersionRepository : IContractTemplateVersionRepository
    {
        private readonly ApplicationDbContext _context;

        public ContractTemplateVersionRepository(ApplicationDbContext context)
        {
            _context = context;
        }   

        public async Task<bool> AddAsync(ContractTemplateVersion templateVersion, CancellationToken cancellationToken)
        {
            var createdTemplateVersion = await _context.ContractTemplateVersions.AddAsync(templateVersion, cancellationToken);
            if (createdTemplateVersion.Entity == null)
                return false;
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<ContractTemplateVersion?> GetByIdAsync(Guid id)
        {
            return await _context.ContractTemplateVersions
                .FirstOrDefaultAsync(ctv => ctv.Id == id); 
        }

        public async Task<ContractTemplateVersion?> GetByTemplateAndVersionAsync(Guid templateId, int version)
        {
            return await _context.ContractTemplateVersions
                .FirstOrDefaultAsync(ctv => ctv.ContractTemplateId == templateId && ctv.Version == version);
        }

        public async Task<ContractTemplateVersion?> GetCurrentByTemplateIdAsync(Guid templateId)
        {
            return await _context.ContractTemplateVersions
                .FirstOrDefaultAsync(ctv => ctv.ContractTemplateId == templateId && ctv.IsCurrent);
        }
    }
}

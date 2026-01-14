using Microsoft.EntityFrameworkCore;
using ProjetoAluguel.Application.Interfaces.Respository;
using ProjetoAluguel.Domain.Entities;
using ProjetoAluguel.Infrastructure.Data;

namespace ProjetoAluguel.Infrastructure.Persistence.Repositories
{
    public class PropertyRepository : IPropertyRepository
    {
        private readonly ApplicationDbContext _context;

        public PropertyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Property> GetByIdAsync(Guid id)
        {
            return await _context.Properties
                .Include(u => u.Address)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Property>> GetByLandlordIdAsync(Guid landlordId)
        {
            return await _context.Properties
                .Where(p => p.LandlordId == landlordId)
                .Include(p => p.Address)
                .ToListAsync();
        }

        public async Task<Property> CreateAsync(Property property)
        {
            _context.Properties.Add(property);
            await _context.SaveChangesAsync();
            return property;
        }

        public async Task<Property> UpdateAsync(Property property)
        {
            property.UpdatedAt = DateTime.UtcNow;
            _context.Properties.Update(property);
            await _context.SaveChangesAsync();
            return property;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property == null)
                return false;

            _context.Properties.Remove(property);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

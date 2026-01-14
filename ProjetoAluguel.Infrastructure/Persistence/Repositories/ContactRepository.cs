using Microsoft.EntityFrameworkCore;
using ProjetoAluguel.Application.Interfaces.Respository;
using ProjetoAluguel.Domain.Entities;
using ProjetoAluguel.Infrastructure.Data;

namespace ProjetoAluguel.Infrastructure.Persistence.Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly ApplicationDbContext _context;

        public ContactRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Contact?> GetByIdAsync(Guid id)
        {
            return await _context.Contacts
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Contact>> GetByUserIdAsync(Guid userId)
        {
            return await _context.Contacts
                .Where(c => c.UserId == userId)
                .ToListAsync();
        }

        public async Task<Contact> CreateAsync(Contact contact)
        {
            contact.CreatedAt = DateTime.UtcNow;
            contact.UpdatedAt = DateTime.UtcNow;
            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();
            return contact;
        }

        public async Task<Contact> CreateRangeAsync(List<Contact> contacts)
        {
            var now = DateTime.UtcNow;
            foreach (var contact in contacts)
            {
                contact.CreatedAt = now;
                contact.UpdatedAt = now;
            }
            _context.Contacts.AddRange(contacts);
            await _context.SaveChangesAsync();
            return contacts.First(); // Retorna o primeiro para manter compatibilidade
        }

        public async Task<Contact> UpdateAsync(Contact contact)
        {
            contact.UpdatedAt = DateTime.UtcNow;
            _context.Contacts.Update(contact);
            await _context.SaveChangesAsync();
            return contact;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
                return false;

            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteByUserIdAsync(Guid userId)
        {
            var contacts = await _context.Contacts
                .Where(c => c.UserId == userId)
                .ToListAsync();

            if (contacts.Count == 0)
                return false;

            _context.Contacts.RemoveRange(contacts);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

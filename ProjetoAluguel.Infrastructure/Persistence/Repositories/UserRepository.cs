using Microsoft.EntityFrameworkCore;
using ProjetoAluguel.Application.Interfaces.Respository;
using ProjetoAluguel.Domain.Entities;
using ProjetoAluguel.Domain.Enums;
using ProjetoAluguel.Infrastructure.Data;

namespace ProjetoAluguel.Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _context.Users
                .Include(u => u.Contacts)
                .Include(u => u.Address)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<List<User>> GetByTypeAsync(UserTypeEnum userType)
        {
            return await _context.Users
                .Include(u => u.Contacts)
                .Include(u => u.Address)
                .Where(u => u.UserType == userType)
                .ToListAsync();
        }

        public async Task<User> GetUserByDocumentAsync(string document)
        {
            return await _context.Users
                .Include(u => u.Contacts)
                .Include(u => u.Address)
                .FirstOrDefaultAsync(u => u.Document == document);
        }

        public async Task<User> CreateAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> UpdateAsync(User user)
        {
            user.UpdatedAt = DateTime.UtcNow;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}

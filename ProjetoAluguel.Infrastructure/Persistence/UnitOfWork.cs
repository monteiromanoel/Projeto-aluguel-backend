using Microsoft.EntityFrameworkCore.Storage;
using ProjetoAluguel.Application.Interfaces.Respository;
using ProjetoAluguel.Infrastructure.Data;
using ProjetoAluguel.Infrastructure.Extensions;
using ProjetoAluguel.Infrastructure.Persistence.Repositories;

namespace ProjetoAluguel.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Users = new UserRepository(_context);
            Properties = new PropertyRepository(_context);
            Contracts = new ContractRepository(_context);
            Payments = new PaymentRepository(_context);
            Address = new AddressRepository(_context);
        }

        public IUserRepository Users { get; }
        public IPropertyRepository Properties { get; }
        public IContractRepository Contracts { get; }
        public IPaymentRepository Payments { get; }
        public IAddressRepository Address { get; }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}

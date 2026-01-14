using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Application.Interfaces.DocumentBuilder;
using ProjetoAluguel.Application.Interfaces.Respository;
using ProjetoAluguel.Infrastructure.Data;
using ProjetoAluguel.Infrastructure.Persistence;
using ProjetoAluguel.Infrastructure.Persistence.Repositories;
using ProjetoAluguel.Infrastructure.Rendering.DocumentGenerators.Pdf;
using ProjetoAluguel.Infrastructure.Rendering.Formatting;
using ProjetoAluguel.Infrastructure.Rendering.Template;
using ProjetoAluguel.Infrastructure.Services;

namespace ProjetoAluguel.Infrastructure.Extensions
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Configuração do DbContext
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseNpgsql(
                    configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)
                );

                // Configurações adicionais para desenvolvimento
                var enableSensitiveDataLogging = configuration.GetValue<bool>("EnableSensitiveDataLogging");
                if (enableSensitiveDataLogging)
                {
                    options.EnableSensitiveDataLogging();
                }

                var enableDetailedErrors = configuration.GetValue<bool>("EnableDetailedErrors");
                if (enableDetailedErrors)
                {
                    options.EnableDetailedErrors();
                }
            });

            // Registrar Repositórios
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IPropertyRepository, PropertyRepository>();
            services.AddScoped<IContractRepository, ContractRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<IAddressRepository, AddressRepository>();
            services.AddScoped<IContactRepository, ContactRepository>();
            services.AddScoped<IContractTemplateRepository, ContractTemplateRepository>();
            services.AddScoped<IContractTemplateVersionRepository, ContractTemplateVersionRepository>();

            // Registrar Serviços de Infraestrutura
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IFileStorageService, FileStorageService>();
            services.AddScoped<ICacheService, CacheService>();
            services.AddScoped<IDocumentFormatter, PtBrDocumentFormatter>();
            services.AddScoped<ITemplateRenderer, ScribanTemplateRenderer>();
            services.AddScoped<IDocumentBuilder, PdfGenerator>();
            services.AddScoped<IPdfEngine, QuestPdfEngine>();

            // Registrar Unit of Work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }

    // Interfaces para serviços de infraestrutura
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
    }

    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(Stream fileStream, string fileName);
        Task<Stream> GetFileAsync(string fileName);
        Task<bool> DeleteFileAsync(string fileName);
    }

    public interface ICacheService
    {
        Task<T> GetAsync<T>(string key);
        Task SetAsync<T>(string key, T value, TimeSpan? expiration = null);
        Task RemoveAsync(string key);
    }

    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IPropertyRepository Properties { get; }
        IContractRepository Contracts { get; }
        IPaymentRepository Payments { get; }
        IAddressRepository Address { get; }
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}

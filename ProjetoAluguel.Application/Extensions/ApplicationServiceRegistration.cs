using FluentValidation;
using LiteBus.Extensions.Microsoft.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using ProjetoAluguel.Application.Behaviors;

namespace ProjetoAluguel.Application.Extensions
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Registrar FluentValidation
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            // Registrar LiteBus
            // O LiteBus descobre automaticamente os handlers no assembly atual
            services.AddLiteBus(_ => { });

            // Registrar Pre-Handlers de validação
            services.AddScoped(typeof(ValidationCommandPreHandler<>));
            services.AddScoped(typeof(ValidationQueryPreHandler<>));

            // Registrar serviços específicos da aplicação
            services.AddScoped<IApplicationService, ApplicationService>();

            return services;
        }
    }

    // Interface para serviços específicos da aplicação
    public interface IApplicationService
    {
        Task<bool> ValidateBusinessRulesAsync<T>(T entity);
    }

    // Implementação de exemplo
    public class ApplicationService : IApplicationService
    {
        public async Task<bool> ValidateBusinessRulesAsync<T>(T entity)
        {
            // Implementar validações de negócio específicas
            await Task.Delay(1); // Simular operação assíncrona
            return true;
        }
    }
}

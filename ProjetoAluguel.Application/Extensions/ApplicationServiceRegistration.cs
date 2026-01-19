using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using MediatR;
using ProjetoAluguel.Application.Behaviors;

namespace ProjetoAluguel.Application.Extensions
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Registrar FluentValidation
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            // Registrar MediatR
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
                // Registrar Behavior de validação
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            });

            // Registrar AutoMapper (se necessário)
            // services.AddAutoMapper(Assembly.GetExecutingAssembly());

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

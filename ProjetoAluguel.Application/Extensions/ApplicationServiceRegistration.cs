using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using MediatR;
using ProjetoAluguel.Application.Handlers.User;

namespace ProjetoAluguel.Application.Extensions
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Registrar MediatR - usando um tipo do assembly para garantir que o assembly correto seja usado
            // Na versão 12.x, podemos usar diretamente o assembly
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateUserHandler).Assembly));

            // Registrar FluentValidation
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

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

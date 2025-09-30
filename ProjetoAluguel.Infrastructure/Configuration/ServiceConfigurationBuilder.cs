using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProjetoAluguel.Application.Extensions;
using ProjetoAluguel.Infrastructure.Extensions;

namespace ProjetoAluguel.Infrastructure.Configuration
{
    public static class ServiceConfigurationBuilder
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Configurar serviços da camada de aplicação
            services.AddApplicationServices(configuration);

            // Configurar serviços da camada de infraestrutura
            services.AddInfrastructureServices(configuration);

            // Configurar serviços adicionais
            services.AddAdditionalServices(configuration);

            return services;
        }

        private static IServiceCollection AddAdditionalServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Configurar Memory Cache
            services.AddMemoryCache();

            return services;
        }
    }
}

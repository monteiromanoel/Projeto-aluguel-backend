using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ProjetoAluguel.Application.Interfaces
{
    public interface IServiceRegistration
    {
        void RegisterServices(IServiceCollection services, IConfiguration configuration);
    }
}

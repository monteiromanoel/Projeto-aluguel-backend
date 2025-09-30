using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace ProjetoAluguel.Infrastructure.Extensions
{
    public static class ServiceRegistrationExtensions
    {
        public static IServiceCollection AddServicesFromAssembly<T>(this IServiceCollection services, Assembly assembly)
        {
            var serviceTypes = assembly.GetTypes()
                .Where(type => type.IsClass && !type.IsAbstract && typeof(T).IsAssignableFrom(type))
                .ToList();

            foreach (var serviceType in serviceTypes)
            {
                var interfaces = serviceType.GetInterfaces()
                    .Where(i => i != typeof(T))
                    .ToList();

                if (interfaces.Any())
                {
                    foreach (var interfaceType in interfaces)
                    {
                        services.AddScoped(interfaceType, serviceType);
                    }
                }
                else
                {
                    services.AddScoped(serviceType);
                }
            }

            return services;
        }

        public static IServiceCollection AddServicesWithLifetime<T>(this IServiceCollection services, Assembly assembly, ServiceLifetime lifetime)
        {
            var serviceTypes = assembly.GetTypes()
                .Where(type => type.IsClass && !type.IsAbstract && typeof(T).IsAssignableFrom(type))
                .ToList();

            foreach (var serviceType in serviceTypes)
            {
                var interfaces = serviceType.GetInterfaces()
                    .Where(i => i != typeof(T))
                    .ToList();

                if (interfaces.Any())
                {
                    foreach (var interfaceType in interfaces)
                    {
                        services.Add(new ServiceDescriptor(interfaceType, serviceType, lifetime));
                    }
                }
                else
                {
                    services.Add(new ServiceDescriptor(serviceType, serviceType, lifetime));
                }
            }

            return services;
        }
    }
}

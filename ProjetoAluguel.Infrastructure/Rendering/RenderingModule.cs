using Microsoft.Extensions.DependencyInjection;
using ProjetoAluguel.Application.Interfaces.DocumentBuilder;
using ProjetoAluguel.Infrastructure.Rendering.DocumentGenerators.RawText;
using ProjetoAluguel.Infrastructure.Rendering.Factory;
using ProjetoAluguel.Infrastructure.Rendering.Template;

namespace ProjetoAluguel.Infrastructure.Rendering
{
    public static class RenderingModule
    {
        public static IServiceCollection AddRendering(this IServiceCollection services)
        {
            services.AddScoped<ITemplateRenderer, ScribanTemplateRenderer>();

            services.AddScoped<IDocumentBuilder, RawTextGenerator>();
            //services.AddScoped<IDocumentBuilder, PdfGenerator>();
            //services.AddScoped<IDocumentBuilder, HtmlGenerator>();

            services.AddScoped<IDocumentBuilderFactory, DocumentBuilderFactory>();

            return services;
        }
    }
}

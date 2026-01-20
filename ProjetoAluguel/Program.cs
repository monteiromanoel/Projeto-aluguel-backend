
using ProjetoAluguel.Infrastructure.Configuration;

namespace ProjetoAluguel
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configure all services using the centralized configuration
            builder.Services.ConfigureServices(builder.Configuration);

            // Add services to the container.
            builder.Services.AddControllers()
                .ConfigureApiBehaviorOptions(options =>
                {
                    // Desabilitar validação automática do modelo para usar FluentValidation via LiteBus
                    options.SuppressModelStateInvalidFilter = true;
                });
            
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new() { 
                    Title = "Projeto Aluguel API", 
                    Version = "v1",
                    Description = "API para gestão de aluguéis com arquitetura CQRS"
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Projeto Aluguel API v1");
                    c.RoutePrefix = string.Empty; // Para acessar Swagger na raiz
                });
            }

            // Middleware personalizado
            app.UseMiddleware<ProjetoAluguel.Infrastructure.Middleware.ExceptionHandlingMiddleware>();
            app.UseMiddleware<ProjetoAluguel.Infrastructure.Middleware.RequestLoggingMiddleware>();

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}

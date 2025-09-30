using Microsoft.Extensions.Logging;
using ProjetoAluguel.Infrastructure.Extensions;

namespace ProjetoAluguel.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;

        public EmailService(ILogger<EmailService> logger)
        {
            _logger = logger;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            try
            {
                _logger.LogInformation("Enviando email para {To} com assunto {Subject}", to, subject);
                
                // Implementar lógica de envio de email
                // Por exemplo, usando SendGrid, SMTP, etc.
                await Task.Delay(100); // Simular envio
                
                _logger.LogInformation("Email enviado com sucesso para {To}", to);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao enviar email para {To}", to);
                throw;
            }
        }
    }
}

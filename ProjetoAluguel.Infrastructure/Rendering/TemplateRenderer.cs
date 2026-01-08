using ProjetoAluguel.Application.DTOs.Contract;
using ProjetoAluguel.Application.Interfaces;
using Scriban;

namespace ProjetoAluguel.Infrastructure.Rendering
{
    public class TemplateRenderer : ITemplateRenderer
    {
        public string BuildDocument(ContractRenderingDto dto)
        {
            var template = Template.Parse(dto.TemplateContent);

            if (template.HasErrors)
                throw new InvalidOperationException(
                    string.Join(Environment.NewLine, template.Messages));

            var model = new
            {
                contract = dto.Contract,
                tenant = dto.Tenant,
                landlord = dto.Landlord,
                property = dto.Property,
                meta = new
                {
                    type = dto.Property.PropertyType.ToString().ToLowerInvariant()
                }
            };

            return template.Render(model, member => member.Name);
        }
    }
}

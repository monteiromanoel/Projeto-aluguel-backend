using ProjetoAluguel.Application.DTOs.Contract;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Infrastructure.Rendering.Template
{
    public class ScribanTemplateRenderer : ITemplateRenderer
    {
        public string BuildDocument(ContractRenderingDto dto)
        {
            var template = Scriban.Template.Parse(dto.TemplateContent);

            if (template.HasErrors)
                throw new InvalidOperationException(
                    string.Join(Environment.NewLine, template.Messages));

            var contract = dto.Contract;

            var model = new
            {
                contract = new
                {
                    contract.MonthlyRent,
                    TwoMonthsRent = contract.MonthlyRent * 2,
                    contract.StartDate,
                    contract.EndDate,
                    contract.ContractTime,
                    contract.PaymentDueDay
                },

                tenant = new
                {
                    dto.Tenant.Name,
                    dto.Tenant.Document,
                    dto.Tenant.Address
                },

                landlord = new
                {
                    dto.Landlord.Name,
                    dto.Landlord.Document,
                    dto.Landlord.Address
                },

                property = new
                {
                    Type = dto.Property.PropertyType.ToString().ToLowerInvariant(),
                    dto.Property.Address
                },

                meta = new
                {
                    type = dto.Property.PropertyType.ToString().ToLowerInvariant(),
                    subtype = "apartment",
                    label = "residencial",
                    contract = "rent",
                    version = 1,
                    language = "pt-BR"
                }
            };

            return template.Render(model, member => member.Name);
        }

        private static string FormatAddress(Address address)
        {
            if (address == null) return string.Empty;

            return $"{address.Street}, {address.Number}, {address.District} - {address.City}/{address.State}";
        }
    }
}

using Humanizer;
using ProjetoAluguel.Application.Documents.RenderingDocument;
using ProjetoAluguel.Application.DTOs.Contract;
using ProjetoAluguel.Application.Interfaces.DocumentBuilder;
using ProjetoAluguel.Domain.Entities;
using ProjetoAluguel.Infrastructure.Rendering.Parsing;
using Scriban;
using System.Diagnostics.Contracts;

namespace ProjetoAluguel.Infrastructure.Rendering.Template
{
    public class ScribanTemplateRenderer : ITemplateRenderer
    {
        private readonly IDocumentFormatter _formatter;

        public ScribanTemplateRenderer(IDocumentFormatter formatter)
        {
            _formatter = formatter;
        }

        public RenderedDocument BuildDocument(ContractRenderingDto dto)
        {
            var template = Scriban.Template.Parse(dto.TemplateContent);

            if (template.HasErrors)
                throw new InvalidOperationException(
                    string.Join(Environment.NewLine, template.Messages));

            var model = BuildTemplateModel(dto);

            var json = template.Render(model, member => member.Name);

            return RenderedDocumentParser.Parse(json);
        }

        private object BuildTemplateModel(ContractRenderingDto dto)
        {
            var contract = dto.Contract;

            var model = new
            {
                contract = new
                {
                    MonthlyRent = _formatter.Currency(contract.MonthlyRent),
                    TwoMonthsRent = _formatter.Currency(contract.MonthlyRent * 2),
                    StartDate = _formatter.DateFull(contract.StartDate),
                    EndDate = _formatter.DateFull(contract.EndDate),
                    contract.ContractTime,
                    contract.PaymentDueDay
                },

                tenant = new
                {
                    dto.Tenant.Name,
                    Document = _formatter.Document(dto.Tenant.Document),
                    IdRegistryDocument = _formatter.IdRegistryDocument(dto.Tenant.IdRegistryDocument),
                    dto.Tenant.Address
                },

                landlord = new
                {
                    dto.Landlord.Name,
                    Document = _formatter.Document(dto.Landlord.Document),
                    IdRegistryDocument = _formatter.IdRegistryDocument(dto.Landlord.IdRegistryDocument),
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

            return model;
        }

        private static string FormatAddress(Address address)
        {
            if (address == null) return string.Empty;

            return $"{address.Street}, {address.Number}, {address.District} - {address.City}/{address.State}";
        }
    }
}

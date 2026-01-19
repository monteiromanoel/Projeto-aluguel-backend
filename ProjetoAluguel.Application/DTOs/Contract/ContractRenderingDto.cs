namespace ProjetoAluguel.Application.DTOs.Contract
{
    public class ContractRenderingDto
    {
        public Domain.Entities.Property Property { get; set; }
        public Domain.Entities.User Tenant { get; set; }
        public Domain.Entities.User Landlord { get; set; }
        public Domain.Entities.Contract Contract { get; set; }
        public string TemplateContent { get; set; }

        public ContractRenderingDto(
            Domain.Entities.Property property,
            Domain.Entities.User tenant,
            Domain.Entities.User landlord,
            Domain.Entities.Contract contract,
            string templateContent)
        {
            Property = property;
            Tenant = tenant;
            Landlord = landlord;
            Contract = contract;
            TemplateContent = templateContent;
        }
    }
}

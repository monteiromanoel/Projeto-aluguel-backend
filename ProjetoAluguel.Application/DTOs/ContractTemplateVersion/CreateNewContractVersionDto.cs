namespace ProjetoAluguel.Application.DTOs.ContractTemplateVersion
{
    public class CreateNewContractVersionDto
    {
        public string Content { get; set; }
        public int Version { get; set; }
        public Guid TemplateId { get; set; }
    }
}

namespace ProjetoAluguel.Domain.Entities
{
    public class ContractTemplate
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }

        public ICollection<ContractTemplateVersion> Versions { get; set; }
    }
}

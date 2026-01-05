namespace ProjetoAluguel.Domain.Entities
{
    public class ContractTemplateVersion
    {
        public Guid Id { get; set; }

        public Guid ContractTemplateId { get; set; }
        public ContractTemplate Template { get; set; }

        public int Version { get; set; }
        public string Content { get; set; }

        public bool IsCurrent { get; set; }
        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

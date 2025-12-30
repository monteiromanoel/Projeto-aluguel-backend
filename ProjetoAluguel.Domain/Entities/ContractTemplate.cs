namespace ProjetoAluguel.Domain.Entities
{
    public class ContractTemplate
    {
        public Guid Id { get; set; }
        public Guid ContractId { get; set; }
        public string Content { get; set; }
        public int Version { get; set; }
    }
}

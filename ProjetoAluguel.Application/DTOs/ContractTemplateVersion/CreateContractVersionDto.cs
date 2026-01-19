using System.Text.Json;

namespace ProjetoAluguel.Application.DTOs.ContractTemplateVersion
{
    public class CreateContractVersionDto
    {
        public Guid ContractTemplateId { get; set; }
        public int Version { get; set; }

        public JsonDocument Content { get; set; }

        public bool IsCurrent { get; set; }
        public bool IsActive { get; set; }
    }
}

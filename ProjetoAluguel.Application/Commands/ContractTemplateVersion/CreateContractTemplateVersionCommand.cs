using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.DTOs.ContractTemplateVersion;
using System.Text.Json;

namespace ProjetoAluguel.Application.Commands.ContractTemplateVersion
{
    public class CreateContractTemplateVersionCommand : ICommand<bool>
    {
        public Guid ContractTemplateId { get; set; }
        public int Version { get; set; }

        public JsonDocument Content { get; set; }

        public bool IsCurrent { get; set; }
        public bool IsActive { get; set; }

        public CreateContractTemplateVersionCommand(Guid contractTemplateId, int version, JsonDocument content, bool isCurrent, bool isActive)
        {
            ContractTemplateId = contractTemplateId;
            Version = version;
            Content = content;
            IsCurrent = isCurrent;
            IsActive = isActive;
        }
    }
}

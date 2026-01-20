using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.DTOs.ContractTemplateVersion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoAluguel.Application.Commands.ContractTemplateVersion
{
    public class CreateNewContractVersionCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public CreateNewContractVersionDto dto { get; set; }

        public CreateNewContractVersionCommand(Guid id, CreateNewContractVersionDto dto)
        {
            Id = id;
            this.dto = dto;
        }
    }
}

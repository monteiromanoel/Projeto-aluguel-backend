using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoAluguel.Application.Commands.ContractTemplate
{
    public class CreateContractTemplateCommand
    {
        public string Name { get; set; }
        public bool IsActive { get; set; }

        public CreateContractTemplateCommand(string name, bool isActive) 
        {
            Name = name;
            IsActive = isActive;
        }
    }
}

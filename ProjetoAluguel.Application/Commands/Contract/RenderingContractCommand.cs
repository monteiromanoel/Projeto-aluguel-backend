using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ProjetoAluguel.Application.Commands.Contract
{
    public class RenderingContractCommand : ICommand<string>
    {
        public Guid Id { get; }
        public List<RenderingTypeEnum> RenderingType { get; }

        public RenderingContractCommand(Guid id, List<RenderingTypeEnum> renderingType)
        {
            Id = id;
            RenderingType = renderingType;
        }
    }
}

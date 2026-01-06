using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjetoAluguel.Application.Commands.ContractTemplate;
using ProjetoAluguel.Controllers.Controllers.Base;

namespace ProjetoAluguel.Controllers.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContractTemplateController : BaseController
    {
        public ContractTemplateController(IMediator mediator) : base(mediator) { }

        [HttpPost("create")]
        public async Task<IActionResult> CreateContractTemplate([FromBody] CreateContractTemplateCommand command)
        {
            await _mediator.Send(command);

            return Created();
        }
    }
}

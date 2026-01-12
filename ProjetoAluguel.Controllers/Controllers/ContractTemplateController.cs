using MediatR;
using Microsoft.AspNetCore.Mvc;
using Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.Mapping;
using ProjetoAluguel.Application.Commands.ContractTemplate;
using ProjetoAluguel.Application.Commands.ContractTemplateVersion;
using ProjetoAluguel.Application.DTOs.ContractTemplateVersion;
using ProjetoAluguel.Controllers.Controllers.Base;

namespace ProjetoAluguel.Controllers.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContractTemplateController : BaseController
    {
        public ContractTemplateController(IMediator mediator) : base(mediator) { }

        [HttpPost("create-template")]
        public async Task<IActionResult> CreateContractTemplate([FromBody] CreateContractTemplateCommand command)
        {
            await _mediator.Send(command);

            return Created();
        }

        [HttpPost("create-template-version")]
        public async Task<IActionResult> CreateContractTemplateVersion([FromBody] CreateContractTemplateVersionCommand command)
        {
            await _mediator.Send(command);
            return Created();
        }

        [HttpPost("create-new-version")]
        public async Task<IActionResult> CreateNewTemplateVersion([FromQuery] Guid id, [FromBody] CreateNewContractVersionDto dto)
        {
            var command = new CreateNewContractVersionCommand(id, dto);
            await _mediator.Send(command);
            return Ok($"Nova versão do contrato {id} criada com sucesso!");
        }
    }
}

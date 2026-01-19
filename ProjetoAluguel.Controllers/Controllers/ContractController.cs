using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjetoAluguel.Application.Commands.Contract;
using ProjetoAluguel.Application.Queries.Contract;
using ProjetoAluguel.Controllers.Controllers.Base;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Controllers.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContractController : BaseController
    {
        public ContractController(IMediator mediator) : base(mediator) { }

        [HttpPost("create")]
        public async Task<IActionResult> CreateContract([FromBody] CreateContractCommand command)
        {
            await _mediator.Send(command);

            return Created();
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateContractStatus(Guid id, [FromBody] UpdateContractStatusCommand command)
        {
            command.Id = id;
            var result = await _mediator.Send(command);

            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetContract(Guid id)
        {
            var query = new GetContractByIdQuery { Id = id };
            var contract = await _mediator.Send(query);

            if (contract == null)
                return NotFound();

            return Ok(contract);
        }

        [HttpGet("tenant/{tenantId}/active")]
        public async Task<IActionResult> GetActiveContractsByTenant(Guid tenantId)
        {
            var query = new GetActiveContractsByTenantQuery { TenantId = tenantId };
            var contracts = await _mediator.Send(query);
            return Ok(contracts);
        }

        [HttpPost("render")]
        public async Task<IActionResult> RenderContract(RenderingContractCommand request)
        { 
            var result = await _mediator.Send(request);
            if (result.Binary != null)
                return File(result.Binary, result.ContentType, result.FileName);

            return Content(result.Text ?? "", result.ContentType);
        }
    }
}

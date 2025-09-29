using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjetoAluguel.Application.Commands.Contract;
using ProjetoAluguel.Application.Queries.Contract;

namespace ProjetoAluguel.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContractController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ContractController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateContract([FromBody] CreateContractCommand command)
        {
            var contractId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetContract), new { id = contractId }, contractId);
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
    }
}

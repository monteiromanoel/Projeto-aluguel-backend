using LiteBus.Commands.Abstractions;
using LiteBus.Queries.Abstractions;
using Microsoft.AspNetCore.Mvc;
using ProjetoAluguel.Application.Commands.Contract;
using ProjetoAluguel.Application.DTOs.Contract;
using ProjetoAluguel.Application.Queries.Contract;
using ProjetoAluguel.Controllers.Controllers.Base;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Controllers.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContractController : BaseController
    {
        public ContractController(ICommandMediator commandMediator, IQueryMediator queryMediator) : base(commandMediator, queryMediator) { }

        [HttpPost("create")]
        public async Task<IActionResult> CreateContract([FromBody] CreateContractCommand command)
        {
            await _commandMediator.SendAsync(command);

            return Created();
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateContractStatus(Guid id, [FromBody] UpdateContractStatusCommand command)
        {
            command.Id = id;
            var result = await _commandMediator.SendAsync<bool>(command);

            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetContract(Guid id)
        {
            var query = new GetContractByIdQuery { Id = id };
            var contract = await _queryMediator.QueryAsync<Domain.Entities.Contract>(query);

            if (contract == null)
                return NotFound();

            return Ok(contract);
        }

        [HttpGet("tenant/{tenantId}/active")]
        public async Task<IActionResult> GetActiveContractsByTenant(Guid tenantId)
        {
            var query = new GetActiveContractsByTenantQuery { TenantId = tenantId };
            var contracts = await _queryMediator.QueryAsync<List<Domain.Entities.Contract>>(query);
            return Ok(contracts);
        }

        [HttpPost("render")]
        public async Task<IActionResult> RenderContract(RenderingContractCommand request)
        { 
            var result = await _commandMediator.SendAsync<RenderedDocumentResultDto>(request);
            if (result.Binary != null)
                return File(result.Binary, result.ContentType, result.FileName);

            return Content(result.Text ?? "", result.ContentType);
        }
    }
}

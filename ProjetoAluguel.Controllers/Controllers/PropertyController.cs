using LiteBus.Commands.Abstractions;
using LiteBus.Queries.Abstractions;
using Microsoft.AspNetCore.Mvc;
using ProjetoAluguel.Application.Commands.Property;
using ProjetoAluguel.Application.DTOs.Property;
using ProjetoAluguel.Application.Queries.Property;
using ProjetoAluguel.Controllers.Controllers.Base;

namespace ProjetoAluguel.Controllers.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertyController : BaseController
    {
        public PropertyController(ICommandMediator commandMediator, IQueryMediator queryMediator) : base(commandMediator, queryMediator) { }

        [HttpPost("create")]
        public async Task<IActionResult> CreateProperty([FromBody] CreatePropertyCommand command)
        { 
            await _commandMediator.SendAsync(command);
            return Created();
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ResponseGetPropertyDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProperty(Guid id)
        {
            var query = new GetPropertyByIdQuery { Id = id };
            var Property = await _queryMediator.QueryAsync<ResponseGetPropertyDto>(query);

            if (Property == null)
                return NotFound();

            return Ok(Property);
        }

        [HttpGet("landlord/{landlordId}")]
        public async Task<IActionResult> GetPropertiesByLandlord(Guid landlordId)
        {
            var query = new GetPropertiesByLandlordQuery { LandlordId = landlordId };
            var properties = await _queryMediator.QueryAsync<List<ResponseGetPropertyDto>>(query);
            return Ok(properties);
        }

        // todo
        [HttpGet("contract/{contractId}")]
        public async Task<IActionResult> GetPropertyByContract(Guid contractId)
        {
            var query = new GetPropertyByContractQuery { ContractId = contractId };
            var property = await _queryMediator.QueryAsync<List<Domain.Entities.Property>>(query);

            if (property == null)
                return NotFound();
            return Ok(property);
        }


    }
}

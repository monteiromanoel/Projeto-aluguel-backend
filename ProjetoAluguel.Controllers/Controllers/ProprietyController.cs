using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjetoAluguel.Application.Commands.Property;
using ProjetoAluguel.Application.Queries.Property;
using ProjetoAluguel.Controllers.Controllers.Base;

namespace ProjetoAluguel.Controllers.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProprietyController : BaseController
    {
        public ProprietyController(IMediator mediator) : base(mediator) { }

        [HttpPost]
        public async Task<IActionResult> CreateProperty([FromBody] CreatePropertyCommand command)
        { 
            var PropertyId = await _mediator.Send(command);
            return CreatedAtAction(nameof(PropertyId), new { id = PropertyId }, PropertyId);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProperty(Guid id)
        {
            var query = new GetPropertyByIdQuery { Id = id };
            var Property = await _mediator.Send(query);

            if (Property == null)
                return NotFound();

            return Ok(Property);
        }

        [HttpGet("landlord/{landlordId}")]
        public async Task<IActionResult> GetPropertiesByLandlord(Guid landlordId)
        {
            var query = new GetPropertiesByLandlordQuery { LandlordId = landlordId };
            var properties = await _mediator.Send(query);
            return Ok(properties);
        }

        [HttpGet("contract/{contractId}")]
        public async Task<IActionResult> GetPropertyByContract(Guid contractId)
        {
            var query = new GetPropertyByContractQuery { ContractId = contractId };
            var property = await _mediator.Send(query);

            if (property == null)
                return NotFound();
            return Ok(property);
        }
    }
}

using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjetoAluguel.Application.Commands.Propriety;
using ProjetoAluguel.Application.Queries.Propriety;

namespace ProjetoAluguel.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProprietyController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProprietyController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePropriety([FromBody] CreateProprietyCommand command)
        {
            var ProprietyId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetPropriety), new { id = ProprietyId }, ProprietyId);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPropriety(Guid id)
        {
            var query = new GetProprietyByIdQuery { Id = id };
            var Propriety = await _mediator.Send(query);
            
            if (Propriety == null)
                return NotFound();
                
            return Ok(Propriety);
        }

        [HttpGet("landlord/{landlordId}")]
        public async Task<IActionResult> GetPropertiesByLandlord(Guid landlordId)
        {
            var query = new GetPropertiesByLandlordQuery { LandlordId = landlordId };
            var properties = await _mediator.Send(query);
            return Ok(properties);
        }
    }
}

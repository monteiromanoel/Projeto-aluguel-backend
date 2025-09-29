using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ProjetoAluguel.WebApi.Controllers.Base
{
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        protected readonly IMediator _mediator;

        protected BaseController(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected async Task<IActionResult> HandleCommand<TCommand, TResponse>(TCommand command)
            where TCommand : IRequest<TResponse>
        {
            try
            {
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        protected async Task<IActionResult> HandleQuery<TQuery, TResponse>(TQuery query)
            where TQuery : IRequest<TResponse>
        {
            try
            {
                var result = await _mediator.Send(query);
                if (result == null)
                    return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        protected async Task<IActionResult> HandleCommand<TCommand>(TCommand command)
            where TCommand : IRequest
        {
            try
            {
                await _mediator.Send(command);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}


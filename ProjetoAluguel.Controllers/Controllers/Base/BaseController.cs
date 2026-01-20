using LiteBus.Commands.Abstractions;
using LiteBus.Queries.Abstractions;
using Microsoft.AspNetCore.Mvc;
using ProjetoAluguel.Application.Common;

namespace ProjetoAluguel.Controllers.Controllers.Base
{
    public abstract class BaseController : Controller
    {
        protected readonly ICommandMediator _commandMediator;
        protected readonly IQueryMediator _queryMediator;

        protected BaseController(ICommandMediator commandMediator, IQueryMediator queryMediator)
        {
            _commandMediator = commandMediator;
            _queryMediator = queryMediator;
        }

        protected async Task<IActionResult> HandleCommand<TCommand, TResponse>(TCommand command, CancellationToken cancellationToken = default)
            where TCommand : ProjetoAluguel.Application.Common.ICommand<TResponse>
        {
            try
            {
                var result = await _commandMediator.SendAsync<TResponse>(command, cancellationToken: cancellationToken);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        protected async Task<IActionResult> HandleQuery<TQuery, TResponse>(TQuery query, CancellationToken cancellationToken = default)
            where TQuery : ProjetoAluguel.Application.Common.IQuery<TResponse>
        {
            try
            {
                var result = await _queryMediator.QueryAsync<TResponse>(query, cancellationToken: cancellationToken);
                if (result == null)
                    return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        protected async Task<IActionResult> HandleCommand<TCommand>(TCommand command, CancellationToken cancellationToken = default)
            where TCommand : ProjetoAluguel.Application.Common.ICommand
        {
            try
            {
                await _commandMediator.SendAsync(command, cancellationToken);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}

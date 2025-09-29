using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjetoAluguel.Application.Commands.User;
using ProjetoAluguel.Application.Queries.User;
using ProjetoAluguel.WebApi.Controllers.Base;

namespace ProjetoAluguel.WebApi.Controllers.V2
{
    [ApiController]
    [Route("api/v2/[controller]")]
    public class UserV2Controller : BaseController
    {
        public UserV2Controller(IMediator mediator) : base(mediator)
        {
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command)
        {
            var result = await HandleCommand<CreateUserCommand, Guid>(command);
            if (result is OkObjectResult okResult)
            {
                return CreatedAtAction(nameof(GetUser), new { id = okResult.Value }, okResult.Value);
            }
            return result;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserCommand command)
        {
            command.Id = id;
            var result = await HandleCommand<UpdateUserCommand, bool>(command);
            if (result is OkObjectResult okResult && (bool)okResult.Value == false)
            {
                return NotFound();
            }
            return result;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(Guid id)
        {
            var query = new GetUserByIdQuery { Id = id };
            return await HandleQuery<GetUserByIdQuery, Domain.Entities.User>(query);
        }

        [HttpGet("by-type/{userType}")]
        public async Task<IActionResult> GetUsersByType(int userType)
        {
            var query = new GetUsersByTypeQuery { UserType = (Domain.Enums.UserTypeEnum)userType };
            return await HandleQuery<GetUsersByTypeQuery, List<Domain.Entities.User>>(query);
        }

        // V2 specific endpoint
        [HttpGet("{id}/summary")]
        public async Task<IActionResult> GetUserSummary(Guid id)
        {
            var query = new GetUserByIdQuery { Id = id };
            var user = await _mediator.Send(query);
            
            if (user == null)
                return NotFound();

            var summary = new
            {
                Id = user.Id,
                Name = user.Name,
                UserType = user.UserType.ToString(),
                CreatedAt = user.CreatedAt
            };

            return Ok(summary);
        }
    }
}


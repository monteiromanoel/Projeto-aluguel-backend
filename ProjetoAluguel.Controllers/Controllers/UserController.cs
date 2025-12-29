using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjetoAluguel.Application.Commands.User;
using ProjetoAluguel.Application.DTOs.User;
using ProjetoAluguel.Application.Queries.User;
using ProjetoAluguel.Controllers.Controllers.Base;

namespace ProjetoAluguel.Controllers.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : BaseController
    {
        public UserController(IMediator mediator) : base(mediator) { }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var query = new GetUserByIdQuery { Id = id };
            var User = await _mediator.Send(query);

            if (User == null)
                return NotFound();

            return Ok(User);
        }

        [HttpGet("document/{document}")]
        public async Task<IActionResult> GetUserByDocument(string document)
        { 
            var query = new GetUserByDocumentQuery { Document = document };
            var User = await _mediator.Send(query);

            if (User == null)
                return NotFound();

            return Ok(User);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateUser(CreateUserDTO createUserDto)
        {
            var command = new CreateUserCommand(createUserDto);
            var userId = await _mediator.Send(command);

            return Ok($"User {userId} created.");
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateUser (Guid id, UpdateUserDto updateUserDto)
        {
            var command = new UpdateUserCommand(id, updateUserDto);
            var result = await _mediator.Send(command);
            if (!result)
                return NotFound();
            return Ok($"User {id} updated.");
        }
    }
}

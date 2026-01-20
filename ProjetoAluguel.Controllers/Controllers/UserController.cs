using LiteBus.Commands.Abstractions;
using LiteBus.Queries.Abstractions;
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
        public UserController(ICommandMediator commandMediator, IQueryMediator queryMediator) : base(commandMediator, queryMediator) { }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var query = new GetUserByIdQuery { Id = id };
            var User = await _queryMediator.QueryAsync<ResponseGetUserDTO>(query);

            if (User == null)
                return NotFound();

            return Ok(User);
        }

        [HttpGet("document/{document}")]
        public async Task<IActionResult> GetUserByDocument(string document)
        { 
            var query = new GetUserByDocumentQuery { Document = document };
            var User = await _queryMediator.QueryAsync<ResponseGetUserDTO>(query);

            if (User == null)
                return NotFound();

            return Ok(User);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateUser(CreateUserDTO createUserDto)
        {
            var command = new CreateUserCommand(createUserDto);
            await _commandMediator.SendAsync(command);

            return Created();
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateUser (Guid id, UpdateUserDto updateUserDto)
        {
            var command = new UpdateUserCommand(id, updateUserDto);
            var result = await _commandMediator.SendAsync<bool>(command);
            if (!result)
                return NotFound();
            return Ok($"User {id} updated.");
        }
    }
}

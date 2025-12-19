using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjetoAluguel.Application.Queries.User;
using ProjetoAluguel.Controllers.Controllers.Base;

namespace ProjetoAluguel.Controllers.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : BaseController
    {
        public UserController(IMediator mediator) : base(mediator) { }

        [HttpGet("getAll")]
        public async Task<IActionResult> GetAllUsers()
        { 
            return Ok("GetAllUsers not implemented yet");
        }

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
        public async Task<IActionResult> CreateUser()
        {
            return Ok("CreateUser not implemented yet");
        }
    }
}

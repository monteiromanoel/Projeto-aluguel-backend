using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjetoAluguel.Controllers.Controllers.Base;

namespace ProjetoAluguel.Controllers.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : BaseController
    {
        public UserController(IMediator mediator) : base(mediator) { }

        [HttpGet("users/getAll")]
        public async Task<IActionResult> GetAllUsers()
        { 
            return Ok("GetAllUsers not implemented yet");
        }
    }
}

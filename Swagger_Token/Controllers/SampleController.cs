using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Swagger_Token.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SampleController : ControllerBase
    {
        [HttpGet("public")]
        public IActionResult Public() => Ok("No Token required");


        [HttpGet("private")]
        [Authorize]
        public IActionResult Private() => Ok("Token is vallid");
    }
}

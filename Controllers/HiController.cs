using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebapiStarter.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HiController : ControllerBase
    {
        [HttpGet]
        public Task<string> SayHi()
        {
            return Task.FromResult("Hi");
        }
    }
}

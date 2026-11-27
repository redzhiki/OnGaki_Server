using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnGaki_Server.Services.HomeDashServices;

namespace OnGaki_Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeDashController : ControllerBase
    {
        private readonly IHomeDashService _service;

        public HomeDashController(IHomeDashService service)
        {
            _service = service;
        }
    }
}

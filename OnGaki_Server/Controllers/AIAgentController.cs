using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnGaki_Server.Models;
using OnGaki_Server.ModelsDB;
using OnGaki_Server.Services.AIAgentServices;

namespace OnGaki_Server.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class AIAgentController : ControllerBase
    {
        private readonly IAIAgentService _aiAgentService;
        private readonly OnGakiDbContext _db;

        public AIAgentController(IAIAgentService aiAgentService, OnGakiDbContext db)
        {
            _aiAgentService = aiAgentService;
            _db = db;
        }  
    }
}

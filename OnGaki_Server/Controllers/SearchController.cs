using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnGaki_Server.ModelsDB;
using OnGaki_Server.Services.SearchServices;

namespace OnGaki_Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        private readonly ISearchService _searchService;
        private readonly OnGakiDbContext _db;

        public SearchController(ISearchService searchService, OnGakiDbContext db)
        {
            _searchService = searchService;
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string query, [FromQuery] int limit = 20)
        {
            if (!Guid.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId
            ))
            {
                return Challenge();
            }
            var user = await _db.Users.FindAsync(userId);
            if (user == null)
            {
                return Unauthorized();
            }

            var results = await _searchService.SearchAsync(query, user, limit);
            return Ok(results.Value);
        }
    }
}

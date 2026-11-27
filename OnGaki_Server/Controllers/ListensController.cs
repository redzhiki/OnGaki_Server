using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnGaki_Server.Models;
using OnGaki_Server.Services.ListenServices;

namespace OnGaki_Server.Controllers
{
    [Route("api/tracks/{trackId:guid}/listens")]
    [ApiController]
    public sealed class ListensController(ListenService _service) : ControllerBase
    {
        [HttpPost("{sessionId:guid}/events")]
        public async Task<IActionResult> PostEvent(
            Guid trackId,
            Guid sessionId,
            [FromBody] ListenEventModel evt,
            CancellationToken ct
        )
        {
            if (!Guid.TryParse(
                    User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
                return Challenge();

            int status = await _service.ApplyAsync(userId, trackId, sessionId, evt, ct);
            return StatusCode(status);
        }
    }
}

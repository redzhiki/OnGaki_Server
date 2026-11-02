using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnGaki_Server.Models;
using OnGaki_Server.ModelsDB;
using OnGaki_Server.Services.TrackServices;

namespace OnGaki_Server.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class TracksController : ControllerBase
    {
        private readonly ITrackService _trackService;
        private readonly OnGakiDbContext _db;

        public TracksController(ITrackService trackService, OnGakiDbContext db)
        {
            _db = db;
            _trackService = trackService;
        }

        [HttpGet("{id:guid}/audio")]
        [HttpHead("{id:guid}/audio")]
        public async Task<IActionResult> GetAudio(Guid id, CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
                return Challenge();

            var user = await _db.Users.FindAsync(new object[] { userId }, cancellationToken);
            if (user == null)
                return Unauthorized();

            var result = await _trackService.GetTrackFileAsync(id, user, cancellationToken);
            if (!result.IsSuccess)
                return StatusCode(result.CodeError ?? StatusCodes.Status500InternalServerError,
                    new { message = result.Message });

            var audio = result.Value!;
            return File(audio.Content, audio.ContentType, enableRangeProcessing: true);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetTrack(Guid id, CancellationToken cancellationToken)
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

            var result = await _trackService.GetTrackAsync(id, user, cancellationToken);

            if (!result.IsSuccess)
            {
                return StatusCode(
                    result.CodeError ?? StatusCodes.Status500InternalServerError,
                    new {message = result.Message}
                );
            }

            return Ok(result.Value);
        }

        [HttpGet]
        public async Task<ActionResult<List<TrackItemModel>>> SearchTracks(
            string searchTerm, CancellationToken cancellationToken
        )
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

            var result = await _trackService.SearchTracksAsync(searchTerm, user, cancellationToken);

            if (!result.IsSuccess)
            {
                return StatusCode(
                    result.CodeError ?? StatusCodes.Status500InternalServerError,
                    new {message = result.Message}
                );
            }

            return Ok(result.Value);
        }
    
        [HttpGet("{id:guid}/like")]
        [Authorize]
        public async Task<ActionResult<bool>> IsLikedTrack(Guid id, CancellationToken cancellationToken = default)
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

            var result = await _trackService.IsLikedTrackAsync(id, user, cancellationToken);

            if (!result.IsSuccess)
            {
                return StatusCode(
                    result.CodeError ?? StatusCodes.Status500InternalServerError,
                    new {message = result.Message}
                );
            }

            return Ok(result.Value);
        }
    
        [HttpPut("{id:guid}/like")]
        [Authorize]
        public async Task<ActionResult<bool>> PutLikeTrack(Guid id, CancellationToken cancellationToken = default)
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

            var result = await _trackService.PutLikeTrackAsync(id, user, cancellationToken);

            if (!result.IsSuccess)
            {
                return StatusCode(
                    result.CodeError ?? StatusCodes.Status500InternalServerError,
                    new {message = result.Message}
                );
            }

            return Ok(result.Value);
        }
    
        [HttpDelete("{id:guid}/like")]
        [Authorize]
        public async Task<ActionResult<bool>> DeleteLikeTrack(Guid id, CancellationToken cancellationToken = default)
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

            var result = await _trackService.DeleteLikeTrackAsync(id, user, cancellationToken);

            if (!result.IsSuccess)
            {
                return StatusCode(
                    result.CodeError ?? StatusCodes.Status500InternalServerError,
                    new {message = result.Message}
                );
            }

            return Ok(result.Value);
        }
    }
}

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnGaki_Server.Models;
using OnGaki_Server.ModelsDB;
using OnGaki_Server.Services.ArtistService;

namespace OnGaki_Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArtistsController : ControllerBase
    {
        private readonly IArtistService _artistService;
        private readonly OnGakiDbContext _db;

        public ArtistsController(IArtistService artistService, OnGakiDbContext db)
        {
            _db = db;
            _artistService = artistService;
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<ArtistModel>> GetArtist(Guid id, CancellationToken cancellationToken)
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
            var result = await _artistService.GetArtistAsync(id, user, cancellationToken);
            return Ok(result.Value);
        } 

        [HttpGet("{id}/tracks")]
        [Authorize]
        public async Task<ActionResult<List<TrackItemModel>>> GetArtistTracks(Guid id, CancellationToken cancellationToken)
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

            var result = await _artistService.GetArtistTracksAsync(id, user, cancellationToken);

            if (result == null)
            {
                return NotFound();
            }

            if (!result.IsSuccess)
            {
                return StatusCode(
                    result.CodeError ?? StatusCodes.Status500InternalServerError,
                    new {message = result.Message}
                );
            }

            return Ok(result.Value);
        }

        [HttpGet("{id}/releases")]
        [Authorize]
        public async Task<ActionResult<List<AlbumItemModel>>> GetArtistReleases(Guid id, CancellationToken cancellationToken)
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

            var result = await _artistService.GetArtistAlbumsAsync(id, user, cancellationToken);

            if (result == null)
            {
                return NotFound();
            }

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
        [Authorize]
        public async Task<ActionResult<List<ArtistItemModel>>> SearchArtists(string searchTerm, CancellationToken cancellationToken)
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

            var result = await _artistService.SearchArtistAsync(searchTerm, user, cancellationToken);
            if (result == null)
            {
                return NotFound();
            }

            if (!result.IsSuccess)
            {
                return StatusCode(
                    result.CodeError ?? StatusCodes.Status500InternalServerError,
                    new {message = result.Message}
                );
            }

            return Ok(result.Value);
        }
    
        [HttpGet("{id}/avatar")]
        public async Task<IActionResult> GetAvatar(
            Guid id,
            [FromQuery] int? size = null,
            CancellationToken cancellationToken = default
        )
        {
            var result = await _artistService.GetAvatarAsync(
                id,
                size,
                cancellationToken
            );

            if (!result.IsSuccess)
            {
                return StatusCode(
                    result.CodeError ?? StatusCodes.Status500InternalServerError,
                    new {message = result.Message}
                );
            }

            var cover = result.Value!;

            return File(cover.Content, cover.ContentType);
        }
    
        [HttpGet("{id}/header")]
        public async Task<IActionResult> GetHeader(
            Guid id,
            [FromQuery] int? size = null,
            CancellationToken cancellationToken = default
        )
        {
            var result = await _artistService.GetHeaderAsync(
                id,
                size,
                cancellationToken
            );

            if (!result.IsSuccess)
            {
                return StatusCode(
                    result.CodeError ?? StatusCodes.Status500InternalServerError,
                    new {message = result.Message}
                );
            }

            var cover = result.Value!;

            return File(cover.Content, cover.ContentType);
        }
    
        [HttpGet("{id}/follow")]
        [Authorize]
        public async Task<ActionResult<bool>> IsFollowed(Guid id, CancellationToken cancellationToken = default)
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

            var result = await _artistService.IsFollowedArtistAsync(id, user, cancellationToken);

            if (result == null)
            {
                return NotFound();
            }

            if (!result.IsSuccess)
            {
                return StatusCode(
                    result.CodeError ?? StatusCodes.Status500InternalServerError,
                    new {message = result.Message}
                );
            }

            return Ok(result.Value);
        }

        [HttpPut("{id}/follow")]
        [Authorize]
        public async Task<ActionResult<bool>> AddFollowed(Guid id, CancellationToken cancellationToken = default)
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

            var result = await _artistService.AddFollowArtistAsync(id, user, cancellationToken);

            if (result == null)
            {
                return NotFound();
            }

            if (!result.IsSuccess)
            {
                return StatusCode(
                    result.CodeError ?? StatusCodes.Status500InternalServerError,
                    new {message = result.Message}
                );
            }

            return Ok(result.Value);
        }
    
        [HttpDelete("{id}/follow")]
        [Authorize]
        public async Task<ActionResult<bool>> DeleteFollowed(Guid id, CancellationToken cancellationToken = default)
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

            var result = await _artistService.DeleteFollowArtistAsync(id, user, cancellationToken);

            if (result == null)
            {
                return NotFound();
            }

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

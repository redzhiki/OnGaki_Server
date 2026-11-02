using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnGaki_Server.Helper;
using OnGaki_Server.Models;
using OnGaki_Server.ModelsDB;
using OnGaki_Server.Services.AlbumServices;

namespace OnGaki_Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlbumsController : ControllerBase
    {
        private readonly OnGakiDbContext _db;
        private readonly IAlbumService _albumService;

        public AlbumsController(
            OnGakiDbContext db,
            IAlbumService albumService)
        {
            _db = db;
            _albumService = albumService;
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<AlbumModel>> GetAlbumAsync(Guid id, CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId
            ))
            {
                return Challenge();
            }

            try
            {
                var user = await _db.Users.FindAsync(userId);

                if (user == null)
                {
                    return Unauthorized();
                }

                var result = await _albumService.GetAlbumAsync(id, user, cancellationToken);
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
            catch (Exception ex)
            {
                return BadRequest(Result<AlbumModel>.Failure(500, "Something goes wrong, try later"));
            }
        }
        
        [HttpGet("{id}/tracks")]
        [Authorize]
        public async Task<ActionResult<List<AlbumTrackSlotModel>>> GetAlbumTracks(Guid id, CancellationToken cancellationToken)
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

            var result = await _albumService.GetAlbumTracksAsync(id, user, cancellationToken);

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
        public async Task<ActionResult<List<AlbumItemModel>>> SearchAlbumAsync(string searchTerm, CancellationToken cancellationToken)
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

            var result = await _albumService.SearchAlbumAsync(searchTerm, user, cancellationToken);

            if (!result.IsSuccess)
            {
                return StatusCode(
                    result.CodeError ?? StatusCodes.Status500InternalServerError,
                    new {message = result.Message}
                );
            }

            return Ok(result.Value);
        }
    
        [HttpGet("{id}/cover")]
        public async Task<IActionResult> GetCover(
            Guid id,
            [FromQuery] int? size = null,
            CancellationToken cancellationToken = default
        )
        {
            var result = await _albumService.GetCoverAsync(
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
    
        [HttpGet("{id}/like")]
        [Authorize]
        public async Task<ActionResult<bool>> IsLikedAlbumAsync(Guid id, CancellationToken cancellationToken)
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

            var result = await _albumService.IsLikedAlbumAsync(id, user, cancellationToken);

            if (!result.IsSuccess)
            {
                return StatusCode(
                    result.CodeError ?? StatusCodes.Status500InternalServerError,
                    new {message = result.Message}
                );
            }

            return Ok(result.Value);
        }
    
        [HttpPut("{id}/like")]
        [Authorize]
        public async Task<ActionResult<bool>> UpdateLikeAlbumAsync(Guid id, CancellationToken cancellationToken)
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

            var result = await _albumService.PutLikeAlbumAsync(id, user, cancellationToken);

            if (!result.IsSuccess)
            {
                return StatusCode(
                    result.CodeError ?? StatusCodes.Status500InternalServerError,
                    new {message = result.Message}
                );
            }

            return Ok(result.Value);
        }
    
        [HttpDelete("{id}/like")]
        [Authorize]
        public async Task<ActionResult<bool>> UnlikeAlbumAsync(Guid id, CancellationToken cancellationToken)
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

            var result = await _albumService.UnlikeAlbumAsync(id, user, cancellationToken);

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

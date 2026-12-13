using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnGaki_Server.Models;
using OnGaki_Server.ModelsDB;
using OnGaki_Server.Services.UserServices;

namespace OnGaki_Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly OnGakiDbContext _db;
        private readonly IUserService _userService;

        public UsersController(OnGakiDbContext db, IUserService userService)
        {
            _db = db;
            _userService = userService;
        }

        [HttpGet("libary")]
        [Authorize]
        public async Task<ActionResult<List<LibraryItemModel>>> GetUserLibary(CancellationToken cancellationToken = default,
            bool includeArtists = true,
            bool includePlaylists = true,
            bool includeReleases = true)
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
            
            var result = await _userService.GetUserLibraryAsync(user, includePlaylists, includeArtists, includeReleases, cancellationToken);

            if (!result.IsSuccess)
            {
                return StatusCode(
                    result.CodeError ?? StatusCodes.Status500InternalServerError,
                    new {message = result.Message}
                );
            }

            return Ok(result.Value);
        }

        [HttpGet("liked_tracks")]
        [Authorize]
        public async Task<ActionResult<PlaylistModel>> GetLikedTracksPlaylist(CancellationToken cancellationToken = default)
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
            
            var result = await _userService.GetLikedTracksPlaylistAsync(user, cancellationToken);

            if (!result.IsSuccess)
            {
                return StatusCode(
                    result.CodeError ?? StatusCodes.Status500InternalServerError,
                    new {message = result.Message}
                );
            }

            return Ok(result.Value);
        }

        [HttpGet("liked_tracks/tracks")]
        [Authorize]
        public async Task<ActionResult<List<TrackItemPlaylistModel>>> GetUserLikedTracks(CancellationToken cancellationToken = default)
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
            
            var result = await _userService.GetUserLikedTracks(user, cancellationToken);

            if (!result.IsSuccess)
            {
                return StatusCode(
                    result.CodeError ?? StatusCodes.Status500InternalServerError,
                    new {message = result.Message}
                );
            }

            return Ok(result.Value);
        }

        [HttpGet("recent_listened/tracks")]
        [Authorize]
        public async Task<ActionResult<List<TrackItemPlaylistModel>>> GetUserRecentListenTacks(CancellationToken cancellationToken = default)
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
            
            var result = await _userService.GetUserRecentListenTracks(user, cancellationToken);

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

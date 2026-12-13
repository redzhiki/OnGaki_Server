// using System.ComponentModel;
// using System.Diagnostics;
// using System.Net.Http.Headers;
// using System.Net.Http.Json;
// using System.Security.Claims;
// using System.Text.Json.Serialization;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.AI;
// using Microsoft.Extensions.Options;
// using OnGaki_Server.Models;
// using OnGaki_Server.ModelsDB;
// using OnGaki_Server.Services.TrackServices;

// namespace OnGaki_Server.Services.AIAgentServices;

// public sealed class AIAgentService : IAIAgentService
// {
//     private readonly IChatClient _chatClient;

//     public AIAgentService(
//         IChatClient chatClient)
//     {
//         _chatClient = chatClient;
//     }
// }


// public class AITools(
//     OnGakiDbContext _db,
//     ITrackRepositoryService _trackService,
//     TrackAvailabilityService _availabilityService
//     //IHttpContextAccessor _httpContextAccessor
// )
// {
//     [Description("Search tracks by tilte")]
//     public async Task<List<TrackItemModel>> SearchTrackByTitleAsync(
//         [Description("The search for a search term is performed using lowercase letters.")]
//         string searchTerm,
//         int limit = 15
//     )
//     {
//         Debug.WriteLine("INVOKE!!!!!!!!!!! INVOKE!!!!!!!!!!! INVOKE!!!!!!!!!!! INVOKE!!!!!!!!!!!INVOKE!!!!!!!!!!! vINVOKE!!!!!!!!!!!INVOKE!!!!!!!!!!!v");
//         // if (!Guid.TryParse(
//         //     User.FindFirstValue(ClaimTypes.NameIdentifier),
//         //     out var userId
//         // ))
//         // {
//         //     return new();
//         // }
//         // var user = await _db.Users.FindAsync(userId);
//         // if (user == null)
//         // {
//         //     return new();
//         // }

//         var tracks = await _trackService.FindByTitle(searchTerm, limit);

//        // var filteredTracks = _availabilityService.Filter(tracks, user.CountryCode ?? string.Empty);

//         var result = await tracks.Select(t => new TrackItemModel
//         {
//             Id = t.Id,
//             Title = t.Title,
//             Slug = t.Slug,
//             DurationMs = t.DurationMs ?? 0,
//             IsExlicit = t.IsExlicit,
//             //IsLiked = t.UserTrackLikes.Any(u => u.UserId == user.Id),
//             Artists = t.TrackArtists
//                     .OrderBy(a => a.Position)
//                     .Select(a => new TrackArtists
//                     {
//                         Artist = new ArtistItemModel
//                         {
//                             Id = a.ArtistId,
//                             Name = a.Artist.Name,
//                             Slug = a.Artist.Slug,
//                             AvatarPath = a.Artist.AvatarPath
//                         },
//                         ArtistRole = a.ArtistRole,
//                         Position = a.Position
//                     })
//                     .ToList(),
//                 Album = t.AlbumTrackSlots
//                     .OrderBy(slot => slot.AlbumId)
//                     .Select(slot => new AlbumItemModel
//                     {
//                         Id = slot.Album.Id,
//                         Title = slot.Album.Title,
//                         Slug = slot.Album.Slug,
//                         AlbumType = slot.Album.AlbumType,
//                         CoverPath = $"/api/albums/{slot.Album.Id}/cover?size=120"
//                     })
//                     .FirstOrDefault() ?? new AlbumItemModel()
//         })
//         .ToListAsync();

//         return result;
//     }

//     [Description("Search tracks by name artists")]
//     public async Task<List<TrackItemPlaylistModel>> SearchTrackByArtistName(
//         [Description("The search for a search term is performed using lowercase letters.")]
//         string searchTerm,
//         int limit = 15
//     )
//     {
//         throw new NullReferenceException();
//     }
// }

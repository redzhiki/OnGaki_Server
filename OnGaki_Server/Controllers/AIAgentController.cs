using System.Diagnostics;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using OnGaki_Server.Models;
using OnGaki_Server.ModelsDB;
using OnGaki_Server.Services.AIAgentServices;
using OnGaki_Server.Services.TrackServices;

namespace OnGaki_Server.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class AIAgentController : ControllerBase
    {
        private readonly AiToolsService _aiToolsService;
        private readonly OnGakiDbContext _db;
        private readonly IChatClient _chatClient;

        public AIAgentController(AiToolsService aiToolsService, 
            OnGakiDbContext db,
            IChatClient chatClient)
        {
            _aiToolsService = aiToolsService;
            _db = db;
            _chatClient = chatClient;
        }

        [Authorize]
        public async Task <ActionResult> AiRequest(PromptRequest req)
        {
            
            var options = new ChatOptions
            {
                Tools = new List<AITool>
                {
                    AIFunctionFactory.Create(_aiToolsService.SearchTrackByTitleAsync, "SearchTrackByTitleAsync", "Method for searching tracks by title"),
                    AIFunctionFactory.Create(_aiToolsService.SearchArtistByTitleAsync, "SearchArtistByTitleAsync", "Mehod for searching artists by name"),
                    AIFunctionFactory.Create(_aiToolsService.GetArtistTracksAsync, "GetArtistTracksAsync", "Method for retrieving a list of an artist's songs"),
                    AIFunctionFactory.Create(_aiToolsService.SearchAlbumByNameAsync, "SearchAlbumByNameAsync", "Method for searching albums"),
                    AIFunctionFactory.Create(_aiToolsService.AlbumTracksByIdAsync, "AlbumTracksByIdAsync", "Method for getting album tracks by album id"),
                }
            };

            var messages = new List<ChatMessage>
            {
                new(ChatRole.System, "You are Sasha, a music DJ from OnGaki. Respond to the user's request; if you cannot answer something, simply say so. Do not invent an outcome that does not align with the actual results obtained from the methods. Keep your responses short—in a DJ-style, single-line format—and always reply in the same language the user used."),
                new(ChatRole.User, req.prompt)
            };

            var response = await _chatClient.GetResponseAsync(
                messages,
                options,
                cancellationToken: HttpContext.RequestAborted);
            
            messages.Clear();

            var trackCallIds = response.Messages
                .SelectMany(m => m.Contents.OfType<FunctionCallContent>())
                .Where(c => c.Name is "SearchTrackByTitleAsync" or "GetArtistTracksAsync")
                .Select(c => c.CallId)
                .ToHashSet();

            var songs = response.Messages
                .Where(m => m.Role == ChatRole.Tool)
                .SelectMany(m => m.Contents.OfType<FunctionResultContent>())
                .Where(r => trackCallIds.Contains(r.CallId))
                .SelectMany(r =>
                    r.Result is JsonElement json &&
                    json.ValueKind == JsonValueKind.Array
                        ? json.EnumerateArray().Select(song => song.Clone())
                        : Enumerable.Empty<JsonElement>())
                .ToList();

            var answer = response.Messages
                .Where(m => m.Role == ChatRole.Assistant)
                .SelectMany(m => m.Contents.OfType<TextContent>())
                .Select(c => c.Text)
                .LastOrDefault() ?? string.Empty;

            return Ok(new { answer, songs });
        }
    }

    public record PromptRequest
    (
        string prompt
    );
}

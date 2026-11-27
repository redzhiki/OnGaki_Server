using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using OnGaki_Server.Models;
using OnGaki_Server.ModelsDB;
using OnGaki_Server.Services.TrackServices;

namespace OnGaki_Server.Services.AIAgentServices;

public sealed class AIAgentService : IAIAgentService
{
    private readonly HttpClient _httpClient;
    private readonly LocalLlmOptions _options;
    private readonly ITrackService _trackService;

    public AIAgentService(
        HttpClient httpClient,
        IOptions<LocalLlmOptions> options,
        ITrackService trackService)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _trackService = trackService;
    }
}

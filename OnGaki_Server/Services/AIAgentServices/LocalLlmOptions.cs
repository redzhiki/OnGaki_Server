namespace OnGaki_Server.Services.AIAgentServices;

public sealed class LocalLlmOptions
{
    // URL of an OpenAI-compatible local chat-completions endpoint.
    public string ChatCompletionsUrl { get; set; } = "http://localhost:1234/v1/chat/completions";
    public string Model { get; set; } = "local-model";
    public string? ApiKey { get; set; }
    public int TimeoutSeconds { get; set; } = 60;
}

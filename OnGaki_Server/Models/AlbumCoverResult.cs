namespace OnGaki_Server.Models;

public sealed record AlbumCoverResult(
    Stream Content,
    string ContentType
);

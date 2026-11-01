using System;

namespace OnGaki_Server.Models;

public sealed record TrackFileResult
(
    Stream Content,
    string ContentType
);

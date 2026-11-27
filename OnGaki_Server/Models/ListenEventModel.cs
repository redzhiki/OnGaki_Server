using System;

namespace OnGaki_Server.Models;

public enum ListenEventKind
{
    Start = 1,
    Progress = 2,
    Pause = 3,
    Finish = 4
}

public sealed record ListenEventModel
(
    long Sequence,
    ListenEventKind Kind,
    int PositionMs
);

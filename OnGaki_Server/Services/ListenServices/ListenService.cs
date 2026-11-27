using System;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OnGaki_Server.Models;
using OnGaki_Server.ModelsDB;
using OnGaki_Server.Services.TrackServices;

namespace OnGaki_Server.Services.ListenServices;

public sealed class ListenService(
    OnGakiDbContext _db,
    TrackAvailabilityService _availability,
    TimeProvider _clock
)
{
    private const int MaxGapMs = 12_000;
    private const int NetworkToleranceMs = 750;

    private sealed record HeardRange(int From, int To);

    public async Task<int> ApplyAsync(
        Guid userId,
        Guid trackId,
        Guid sessionId,
        ListenEventModel evt,
        CancellationToken ct
    )
    {
        if (sessionId == Guid.Empty || evt.Sequence < 1 ||
            evt.PositionMs < 0 || !Enum.IsDefined(evt.Kind))
            return StatusCodes.Status400BadRequest;

        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        
        await _db.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT pg_advisory_xact_lock(hashtextextended({sessionId.ToString()}, 0))", ct
        );

        var state = await _db.ListenSessionStates.FindAsync([sessionId], ct);
        var now = _clock.GetUtcNow().UtcDateTime;

        if (state is null)
        {
            if (evt.Sequence != 1 || evt.Kind != ListenEventKind.Start)
                return StatusCodes.Status409Conflict;
            
            var user = await _db.Users.FindAsync([userId], ct);
            if (user is null)
                return StatusCodes.Status401Unauthorized;

            if (string.IsNullOrWhiteSpace(user.CountryCode))
                return StatusCodes.Status403Forbidden;

            var track = await _availability.Filter(_db.Tracks,
                user.CountryCode)
                .Where(t => t.Id == trackId)
                .Select(t => new {t.DurationMs})
                .SingleOrDefaultAsync(ct);

            if (track is null)
                return StatusCodes.Status404NotFound;

            state = new ListenSessionState
            {
                Id = sessionId,
                UserId = userId,
                TrackId = trackId,
                DurationMs = track.DurationMs is > 0 ? track.DurationMs : null,
                StartedAt = now,
                LastEventAt = now,
                RangesJson = "[]"
            };
            _db.ListenSessionStates.Add(state);
        }

        if (state.UserId != userId || state.TrackId != trackId)
            return StatusCodes.Status404NotFound;

        if (evt.Sequence <= state.LastSequence)
            return StatusCodes.Status204NoContent;

        if (state.Closed || evt.Sequence != state.LastSequence + 1)
            return StatusCodes.Status409Conflict;

        var ranges = JsonSerializer.Deserialize<List<HeardRange>>(state.RangesJson)!;

        int position = state.DurationMs is int duration 
            ? Math.Min(evt.PositionMs, duration)
            : evt.PositionMs;

        if (state.Playing && evt.Kind != ListenEventKind.Start)
            CreditProgress(state, ranges, position, now);

        state.Playing = evt.Kind switch
        {
            ListenEventKind.Start => true,
            ListenEventKind.Progress => state.Playing,
            _ => false
        };

        state.Closed = evt.Kind == ListenEventKind.Finish;
        state.PositionMs = position;
        state.LastSequence = evt.Sequence;
        state.LastEventAt = now;
        state.RangesJson = JsonSerializer.Serialize(ranges);

        int uniqueMs = ranges.Sum(r => r.To - r.From);
        bool eligible = state.DurationMs is int total &&
            (long)uniqueMs * 10 > (long)total * 7;

        if (state.ListenedMs > 15_000 || eligible)
            await SaveListenAsync(state, uniqueMs, eligible, ct);

        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return StatusCodes.Status204NoContent;
    }

    private static void CreditProgress(
        ListenSessionState state,
        List<HeardRange> ranges,
        int position,
        DateTime now
    )
    {
        long elapsed = (long)(now - state.LastEventAt).TotalMilliseconds;
        int advanced = position - state.PositionMs;

        if (elapsed <= 0 || elapsed > MaxGapMs || advanced <= 0 ||
            advanced > elapsed + NetworkToleranceMs)
            return;

        int credited = (int)Math.Min(advanced, elapsed);
        state.ListenedMs += credited;
        MergeRange(ranges, position - credited, position);
    }

    private static void MergeRange(List<HeardRange> ranges, int from, int to)
    {
        int i = 0;

        while (i < ranges.Count && ranges[i].To < from)
            i++;

        while (i < ranges.Count && ranges[i].From <= to)
        {
            from = Math.Min(from, ranges[i].From);
            to = Math.Max(to, ranges[i].To);
            ranges.RemoveAt(i);
        }

        ranges.Insert(i, new HeardRange(from, to));
    }

    private async Task SaveListenAsync(
        ListenSessionState state,
        int uniqueMs,
        bool eligible,
        CancellationToken ct
    )
    {
        var listen = await _db.UserTrackListens.FindAsync([state.Id], ct);

        if (listen is null)
        {
            listen = new UserTrackListen
            {
                Id = state.Id,
                UserId = state.UserId,
                TrackId = state.TrackId,
                StartedAt = state.StartedAt,
                TrackDurationMs = state.DurationMs
            };
            _db.UserTrackListens.Add(listen);
        }

        listen.ListenedMs = state.ListenedMs;
        listen.UniqueListenedMs = uniqueMs;
        listen.Completed = eligible;
        listen.RoyaltyEligible = eligible;
        listen.RoyaltyCheckedAt = state.LastEventAt;
        listen.EndedAt = state.Closed ? state.LastEventAt : null;
    }
}

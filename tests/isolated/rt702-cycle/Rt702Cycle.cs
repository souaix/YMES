// Isolated arithmetic candidate. Caller supplies the complete, authorized,
// already-filtered duration values for ONE product/name and operation group.
// This is not a repository, API, timestamp converter, or authorization check.
namespace Rt702Candidate;

public static class Rt702Cycle
{
    // Input is elapsed seconds, already converted using a confirmed provider
    // contract. Result is unrounded accumulated hours. No values => null, while
    // an actual zero sum => 0; presentation is intentionally not decided here.
    public static decimal? AccumulatedHours(IReadOnlyList<decimal> completeElapsedSeconds)
    {
        ArgumentNullException.ThrowIfNull(completeElapsedSeconds);
        if (completeElapsedSeconds.Count == 0) return null;
        decimal seconds = 0m;
        foreach (var value in completeElapsedSeconds) seconds = checked(seconds + value);
        return seconds / 3600m;
    }
}

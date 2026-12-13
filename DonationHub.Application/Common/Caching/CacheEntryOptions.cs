
namespace DonationHub.Application.Common.Caching;

public sealed class CacheEntryOptions
{
    public TimeSpan? AbsoluteExpirationRelativeToNow { get; init; }

    public TimeSpan? SlidingExpiration { get; init; }

    public IReadOnlyCollection<string> Tags { get; init; }
        = Array.Empty<string>();
}


using DonationHub.Application.Common.Caching;
using DonationHub.Application.Options;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace DonationHub.Infrastructure.Caching;

public sealed class MemoryCacheService : ICacheService
{
    private readonly IMemoryCache _memoryCache;
    private readonly CacheOptions _cacheOptions;

    private readonly object _sync = new();

    private const string TagVersionPrefix = "__cache_tag_version__:";
    private const string KeyVersionPrefix = "__cache_key_version__:";

    private const string InitialVersion = "0";

    public MemoryCacheService(
        IMemoryCache memoryCache,
        IOptions<CacheOptions> cacheOptions)
    {
        _memoryCache = memoryCache;
        _cacheOptions = cacheOptions.Value;
    }

    public async Task<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        CacheEntryOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(factory);

        options ??= new CacheEntryOptions();

        var tags = options.Tags
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string keyVersion;
            Dictionary<string, string> tagVersions;

            lock (_sync)
            {
                keyVersion = GetVersion(
                    $"{KeyVersionPrefix}{key}");

                tagVersions = GetTagVersions(tags);

                if (_memoryCache.TryGetValue(
                        key,
                        out CacheEntry? cachedEntry)
                    && cachedEntry is not null
                    && cachedEntry.KeyVersion == keyVersion
                    && HaveSameVersions(
                        cachedEntry.TagVersions,
                        tagVersions))
                {
                    return (T)cachedEntry.Value!;
                }
            }

            // Cache miss: execute the original query.
            var value = await factory(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            lock (_sync)
            {
                var currentKeyVersion = GetVersion(
                    $"{KeyVersionPrefix}{key}");

                var currentTagVersions = GetTagVersions(tags);

                // An invalidation happened while the factory was running.
                if (keyVersion != currentKeyVersion ||
                    !HaveSameVersions(
                        tagVersions,
                        currentTagVersions))
                {
                    continue;
                }

                var entry = new CacheEntry(
                    value,
                    keyVersion,
                    tagVersions);

                var cacheEntryOptions =
                    new MemoryCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow =
                            options.AbsoluteExpirationRelativeToNow
                            ?? TimeSpan.FromMinutes(
                                _cacheOptions.DefaultExpirationMinutes),

                        SlidingExpiration =
                            options.SlidingExpiration
                    };

                _memoryCache.Set(
                    key,
                    entry,
                    cacheEntryOptions);

                return value;
            }
        }
    }

    public Task RemoveAsync(
        string key,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        cancellationToken.ThrowIfCancellationRequested();

        lock (_sync)
        {
            var versionKey = $"{KeyVersionPrefix}{key}";

            _memoryCache.Set(
                versionKey,
                Guid.NewGuid().ToString("N"));

            _memoryCache.Remove(key);
        }

        return Task.CompletedTask;
    }

    public Task RemoveByTagAsync(
        string tag,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tag);

        cancellationToken.ThrowIfCancellationRequested();

        lock (_sync)
        {
            var versionKey = $"{TagVersionPrefix}{tag}";

            _memoryCache.Set(
                versionKey,
                Guid.NewGuid().ToString("N"));
        }

        return Task.CompletedTask;
    }

    private string GetVersion(string versionKey)
    {
        return _memoryCache.TryGetValue(
            versionKey,
            out string? version)
                ? version!
                : InitialVersion;
    }

    private Dictionary<string, string> GetTagVersions(
        IEnumerable<string> tags)
    {
        var versions = new Dictionary<string, string>(
            StringComparer.Ordinal);

        foreach (var tag in tags)
        {
            var versionKey = $"{TagVersionPrefix}{tag}";

            versions[tag] = GetVersion(versionKey);
        }

        return versions;
    }

    private static bool HaveSameVersions(
        IReadOnlyDictionary<string, string> first,
        IReadOnlyDictionary<string, string> second)
    {
        if (first.Count != second.Count)
            return false;

        return first.All(pair =>
            second.TryGetValue(pair.Key, out var version)
            && version == pair.Value);
    }

    private sealed record CacheEntry(
        object? Value,
        string KeyVersion,
        Dictionary<string, string> TagVersions);
}

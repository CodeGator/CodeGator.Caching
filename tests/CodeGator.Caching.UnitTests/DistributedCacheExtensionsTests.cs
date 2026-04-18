using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace CodeGator.Caching.UnitTests;

/// <summary>
/// This class contains unit tests for extension methods on
/// <see cref="T:Microsoft.Extensions.Caching.Distributed.IDistributedCache"/>.
/// </summary>
[TestClass]
public sealed class DistributedCacheExtensionsTests
{
    private static IDistributedCache CreateCache() =>
        new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));

    /// <summary>
    /// This method verifies <c>TryGetValue&lt;T&gt;</c> returns <c>false</c> when the key is absent.
    /// </summary>
    [TestMethod]
    public void TryGetValueT_MissingKey_ReturnsFalse()
    {
        var cache = CreateCache();
        var ok = cache.TryGetValue<Payload>("missing", out var value);
        Assert.IsFalse(ok);
        Assert.IsNull(value);
    }

    /// <summary>
    /// This method verifies <c>TryGetValue&lt;T&gt;</c> round-trips JSON stored by <c>Set</c>.
    /// </summary>
    [TestMethod]
    public void TryGetValueT_Hit_ReturnsDeserializedInstance()
    {
        var cache = CreateCache();
        const string key = "k1";
        var original = new Payload { Name = "alpha", Count = 3 };
        cache.Set(key, original);

        var ok = cache.TryGetValue<Payload>(key, out var value);

        Assert.IsTrue(ok);
        Assert.IsNotNull(value);
        Assert.AreEqual(original.Name, value.Name);
        Assert.AreEqual(original.Count, value.Count);
    }

    /// <summary>
    /// This method verifies invalid JSON in the cache causes <see cref="JsonException"/>.
    /// </summary>
    [TestMethod]
    public void TryGetValueT_InvalidJson_ThrowsJsonException()
    {
        var cache = CreateCache();
        const string key = "bad-json";
        cache.Set(key, Encoding.UTF8.GetBytes("not-json"));

        Assert.ThrowsExactly<JsonException>(() =>
            cache.TryGetValue<Payload>(key, out _));
    }

    /// <summary>
    /// This method verifies the string <c>TryGetValue</c> overload returns <c>false</c> when the key is absent.
    /// </summary>
    [TestMethod]
    public void TryGetValueString_MissingKey_ReturnsFalseAndNullOutValue()
    {
        var cache = CreateCache();
        var result = cache.TryGetValue("absent", out string? value);
        Assert.IsFalse(result);
        Assert.IsNull(value);
    }

    /// <summary>
    /// This method verifies the string <c>TryGetValue</c> overload returns <c>true</c> when a value exists.
    /// </summary>
    [TestMethod]
    public void TryGetValueString_WhenPresent_ReturnsTrueAndOutValue()
    {
        var cache = CreateCache();
        const string key = "s1";
        cache.Set(key, "hello");

        var result = cache.TryGetValue(key, out string? value);

        Assert.IsTrue(result);
        Assert.AreEqual("hello", value);
    }

    /// <summary>
    /// This method verifies an empty cached string is still reported as a successful lookup.
    /// </summary>
    [TestMethod]
    public void TryGetValueString_WhenPresentEmpty_ReturnsTrue()
    {
        var cache = CreateCache();
        const string key = "s-empty";
        cache.Set(key, "");

        var result = cache.TryGetValue(key, out string? value);

        Assert.IsTrue(result);
        Assert.AreEqual(string.Empty, value);
    }

    /// <summary>
    /// This method verifies the byte-array <c>TryGetValue</c> overload returns <c>false</c> when the key is absent.
    /// </summary>
    [TestMethod]
    public void TryGetValueBytes_MissingKey_ReturnsFalse()
    {
        var cache = CreateCache();
        var result = cache.TryGetValue("no-bytes", out byte[]? value);
        Assert.IsFalse(result);
        Assert.IsNull(value);
    }

    /// <summary>
    /// This method verifies an empty byte payload is treated the same as a missing key.
    /// </summary>
    [TestMethod]
    public void TryGetValueBytes_EmptyPayload_ReturnsFalse()
    {
        var cache = CreateCache();
        const string key = "b-empty";
        cache.Set(key, Array.Empty<byte>(), new DistributedCacheEntryOptions());

        var result = cache.TryGetValue(key, out byte[]? value);

        Assert.IsFalse(result);
        Assert.IsNull(value);
    }

    /// <summary>
    /// This method verifies the byte-array <c>TryGetValue</c> overload returns stored bytes.
    /// </summary>
    [TestMethod]
    public void TryGetValueBytes_Hit_ReturnsBytes()
    {
        var cache = CreateCache();
        const string key = "b1";
        var expected = new byte[] { 1, 2, 3 };
        cache.Set(key, expected);

        var result = cache.TryGetValue(key, out byte[]? value);

        Assert.IsTrue(result);
        Assert.IsNotNull(value);
        CollectionAssert.AreEqual(expected, value);
    }

    /// <summary>
    /// This method verifies <c>SetAsync</c> stores a string readable via <c>GetString</c>.
    /// </summary>
    [TestMethod]
    public async Task SetAsync_String_WritesUtf8Bytes()
    {
        var cache = CreateCache();
        const string key = "async-str";
        await cache.SetAsync(key, "payload");

        Assert.AreEqual("payload", cache.GetString(key));
    }

    /// <summary>
    /// This method verifies <c>SetAsync</c> with entry options stores data under the key.
    /// </summary>
    [TestMethod]
    public async Task SetAsync_StringWithOptions_Persists()
    {
        var cache = CreateCache();
        const string key = "async-str-opt";
        var options = new DistributedCacheEntryOptions();
        await cache.SetAsync(key, "x", options);

        Assert.AreEqual("x", cache.GetString(key));
    }

    /// <summary>
    /// This method verifies <c>SetAsync&lt;T&gt;</c> serializes and stores an object.
    /// </summary>
    [TestMethod]
    public async Task SetAsync_OfT_RoundTripsWithTryGetValueOfT()
    {
        var cache = CreateCache();
        const string key = "async-t";
        var payload = new Payload { Name = "n", Count = 7 };
        await cache.SetAsync(key, payload);

        var ok = cache.TryGetValue<Payload>(key, out var roundTrip);
        Assert.IsTrue(ok);
        Assert.AreEqual("n", roundTrip!.Name);
        Assert.AreEqual(7, roundTrip.Count);
    }

    /// <summary>
    /// This method verifies <c>SetAsync&lt;T&gt;</c> with options round-trips correctly.
    /// </summary>
    [TestMethod]
    public async Task SetAsync_OfTWithOptions_RoundTrips()
    {
        var cache = CreateCache();
        const string key = "async-t-opt";
        var options = new DistributedCacheEntryOptions();
        await cache.SetAsync(key, new Payload { Name = "q", Count = 2 }, options);

        var ok = cache.TryGetValue<Payload>(key, out var value);
        Assert.IsTrue(ok);
        Assert.AreEqual("q", value!.Name);
    }

    /// <summary>
    /// This method verifies synchronous <c>Set&lt;T&gt;</c> stores JSON for later reads.
    /// </summary>
    [TestMethod]
    public void Set_OfT_RoundTrips()
    {
        var cache = CreateCache();
        const string key = "sync-t";
        cache.Set(key, new Payload { Name = "sync", Count = 1 });

        Assert.IsTrue(cache.TryGetValue<Payload>(key, out var value));
        Assert.AreEqual("sync", value!.Name);
    }

    /// <summary>
    /// This method verifies synchronous <c>Set&lt;T&gt;</c> with cache options persists data.
    /// </summary>
    [TestMethod]
    public void Set_OfTWithOptions_RoundTrips()
    {
        var cache = CreateCache();
        const string key = "sync-t-opt";
        var options = new DistributedCacheEntryOptions();
        cache.Set(key, new Payload { Name = "o", Count = 9 }, options);

        Assert.IsTrue(cache.TryGetValue<Payload>(key, out var value));
        Assert.AreEqual("o", value!.Name);
    }

    /// <summary>
    /// This method verifies synchronous <c>Set</c> for strings stores UTF-8 bytes.
    /// </summary>
    [TestMethod]
    public void Set_String_RoundTrips()
    {
        var cache = CreateCache();
        const string key = "sync-s";
        cache.Set(key, "plain");

        Assert.AreEqual("plain", cache.GetString(key));
    }

    /// <summary>
    /// This method verifies <c>GetAsync&lt;T&gt;</c> returns <c>null</c> when the key is absent.
    /// </summary>
    [TestMethod]
    public async Task GetAsyncT_MissingKey_ReturnsNull()
    {
        var cache = CreateCache();
        var value = await cache.GetAsync<Payload>("none");
        Assert.IsNull(value);
    }

    /// <summary>
    /// This method verifies <c>GetAsync&lt;T&gt;</c> deserializes a cached JSON payload.
    /// </summary>
    [TestMethod]
    public async Task GetAsyncT_Hit_ReturnsObject()
    {
        var cache = CreateCache();
        const string key = "ga1";
        cache.Set(key, new Payload { Name = "async-get", Count = 5 });

        var value = await cache.GetAsync<Payload>(key);

        Assert.IsNotNull(value);
        Assert.AreEqual("async-get", value.Name);
        Assert.AreEqual(5, value.Count);
    }

    /// <summary>
    /// This method verifies corrupt JSON causes <see cref="JsonException"/> from <c>GetAsync&lt;T&gt;</c>.
    /// </summary>
    [TestMethod]
    public async Task GetAsyncT_InvalidJson_ThrowsJsonException()
    {
        var cache = CreateCache();
        const string key = "ga-bad";
        cache.Set(key, Encoding.UTF8.GetBytes("{"));

        await Assert.ThrowsExactlyAsync<JsonException>(() =>
            cache.GetAsync<Payload>(key).AsTask());
    }

    /// <summary>
    /// This method verifies <c>GetOrSetAsync</c> invokes the factory when bytes are missing.
    /// </summary>
    [TestMethod]
    public async Task GetOrSetAsync_Bytes_InvokesFactoryWhenMissing()
    {
        var cache = CreateCache();
        const string key = "gos-b";
        var factoryBytes = new byte[] { 9, 8 };

        var first = await cache.GetOrSetAsync(key, () => factoryBytes);
        var second = await cache.GetOrSetAsync(key, () => new byte[] { 1 });

        CollectionAssert.AreEqual(factoryBytes, first);
        CollectionAssert.AreEqual(factoryBytes, second);
    }

    /// <summary>
    /// This method verifies <c>GetOrSetAsync</c> with options and string factory caches the value.
    /// </summary>
    [TestMethod]
    public async Task GetOrSetAsync_StringWithOptions_UsesFactoryOnce()
    {
        var cache = CreateCache();
        const string key = "gos-s-opt";
        var options = new DistributedCacheEntryOptions();
        var calls = 0;

        var a = await cache.GetOrSetAsync(key, options, () =>
        {
            calls++;
            return "first";
        });
        var b = await cache.GetOrSetAsync(key, options, () => "second");

        Assert.AreEqual("first", a);
        Assert.AreEqual("first", b);
        Assert.AreEqual(1, calls);
    }

    /// <summary>
    /// This method verifies empty bytes from the factory produce <see cref="JsonException"/>.
    /// </summary>
    [TestMethod]
    public async Task GetOrSetAsync_BytesWithOptions_EmptyFactoryResult_ThrowsJsonException()
    {
        var cache = CreateCache();
        const string key = "gos-empty";
        var options = new DistributedCacheEntryOptions();

        await Assert.ThrowsExactlyAsync<JsonException>(() =>
            cache.GetOrSetAsync(key, options, () => Array.Empty<byte>()).AsTask());
    }

    /// <summary>
    /// This method verifies the string <c>GetOrSetAsync</c> overload without options.
    /// </summary>
    [TestMethod]
    public async Task GetOrSetAsync_String_NoOptions_UsesFactoryOnce()
    {
        var cache = CreateCache();
        const string key = "gos-s";
        var calls = 0;

        var a = await cache.GetOrSetAsync(key, () =>
        {
            calls++;
            return "v";
        });
        var b = await cache.GetOrSetAsync(key, () => "other");

        Assert.AreEqual("v", a);
        Assert.AreEqual("v", b);
        Assert.AreEqual(1, calls);
    }

    /// <summary>
    /// This method verifies <c>GetOrSetAsync&lt;T&gt;</c> throws when the factory returns <c>null</c>.
    /// </summary>
    [TestMethod]
    public async Task GetOrSetAsync_OfT_FactoryReturnsNull_ThrowsJsonException()
    {
        var cache = CreateCache();
        const string key = "gos-t-null";

        await Assert.ThrowsExactlyAsync<JsonException>(() =>
            cache.GetOrSetAsync<Payload>(key, () => null!).AsTask());
    }

    /// <summary>
    /// This method verifies <c>GetOrSetAsync&lt;T&gt;</c> with options caches the created instance.
    /// </summary>
    [TestMethod]
    public async Task GetOrSetAsync_OfTWithOptions_FactoryRunsOnce()
    {
        var cache = CreateCache();
        const string key = "gos-t-opt";
        var options = new DistributedCacheEntryOptions();
        var calls = 0;

        var a = await cache.GetOrSetAsync(key, options, () =>
        {
            calls++;
            return new Payload { Name = "one", Count = 1 };
        });
        var b = await cache.GetOrSetAsync(key, options, () => new Payload { Name = "two", Count = 2 });

        Assert.AreEqual("one", a!.Name);
        Assert.AreEqual("one", b!.Name);
        Assert.AreEqual(1, calls);
    }

    /// <summary>
    /// This method verifies a pre-cancelled token is passed through to the cache implementation.
    /// </summary>
    [TestMethod]
    public async Task SetAsync_PreCancelledToken_PropagatesToUnderlyingSetAsync()
    {
        IDistributedCache cache = new CancellationObservingCache();
        var token = new CancellationToken(true);

        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            cache.SetAsync("k", "v", token).AsTask());
    }

    private sealed class CancellationObservingCache : IDistributedCache
    {
        public byte[]? Get(string key) => null;

        public Task<byte[]?> GetAsync(string key, CancellationToken token = default) =>
            Task.FromResult<byte[]?>(null);

        public void Refresh(string key)
        {
        }

        public Task RefreshAsync(string key, CancellationToken token = default) =>
            Task.CompletedTask;

        public void Remove(string key)
        {
        }

        public Task RemoveAsync(string key, CancellationToken token = default) =>
            Task.CompletedTask;

        public void Set(string key, byte[] value, DistributedCacheEntryOptions options)
        {
        }

        public Task SetAsync(
            string key,
            byte[] value,
            DistributedCacheEntryOptions options,
            CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            return Task.CompletedTask;
        }
    }

    private sealed class Payload
    {
        public string? Name { get; set; }

        public int Count { get; set; }
    }
}

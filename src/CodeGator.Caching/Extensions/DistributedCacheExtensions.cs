
#pragma warning disable IDE0130 // Namespace does not match folder structure
using Microsoft.Extensions.Caching.Distributed;

namespace Microsoft.Extensions.Caching.Distributed;
#pragma warning restore IDE0130 // Namespace does not match folder structure

/// <summary>
/// This class provides extension methods for <see cref="IDistributedCache"/>.
/// </summary>
public static partial class DistributedCacheExtensions
{

    /// <summary>
    /// This field contains cached JSON serialization options.
    /// </summary>
    internal static readonly JsonSerializerOptions _jsonSerializationOptions =
        new()
        {
            AllowTrailingCommas = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };

    /// <summary>
    /// This method attempts to fetch the specified value from the cache.
    /// </summary>
    /// <typeparam name="T">The type of cached object.</typeparam>
    /// <param name="cache">The cache to use for the operation.</param>
    /// <param name="key">The key to use for the operation.</param>
    /// <param name="value">The value associated with the key, or <c>NULL</c>
    /// if no value was found in the cache.</param>
    /// <returns>
    /// <c>true</c> if the value is returned; <c>false</c> otherwise.
    /// </returns>
    /// <exception cref="JsonException">
    /// The cached payload is not valid JSON for <typeparamref name="T"/>.
    /// </exception>
    public static bool TryGetValue<T>(
        this IDistributedCache cache,
        string key,
        out T? value
        ) where T : class
    {
        value = default;
        var bytes = cache.Get(key);

        if (bytes is null || bytes.Length == 0)
        {
            return false; 
        }

        var json = Encoding.UTF8.GetString(
            bytes
            );

        value = JsonSerializer.Deserialize<T>(
            json,
            _jsonSerializationOptions
            );

        return value is not null;
    }

    /// <summary>
    /// This method attempts to fetch the specified value from the cache.
    /// </summary>
    /// <param name="cache">The cache to use for the operation.</param>
    /// <param name="key">The key to use for the operation.</param>
    /// <param name="value">The value associated with the key, or <c>NULL</c>
    /// when the key is missing.</param>
    /// <returns>
    /// <c>true</c> if the value is returned; <c>false</c> otherwise.
    /// </returns>
    public static bool TryGetValue(
        this IDistributedCache cache,
        string key, 
        out string? value
        )
    {
        var s = cache.GetString(key);
        if (s is null)
        {
            value = null;
            return false;
        }

        value = s;
        return true;
    }

    /// <summary>
    /// This method attempts to fetch the specified value from the cache.
    /// </summary>
    /// <param name="cache">The cache to use for the operation.</param>
    /// <param name="key">The key to use for the operation.</param>
    /// <param name="value">The value associated with the key, or <c>NULL</c>
    /// when the key is missing or the stored payload is empty.</param>
    /// <returns>
    /// <c>true</c> if the value is returned; <c>false</c> otherwise.
    /// </returns>
    public static bool TryGetValue(
        this IDistributedCache cache,
        string key,
        out byte[]? value
        )
    {
        var bytes = cache.Get(key);
        if (bytes is null || bytes.Length == 0)
        {
            value = null;
            return false;
        }

        value = bytes;
        return true;
    }

    /// <summary>
    /// This method sets the specified string into the cache.
    /// </summary>
    /// <param name="cache">The cache to use for the operation.</param>
    /// <param name="key">The key to use for the operation.</param>
    /// <param name="value">The string to use for the operation.</param>
    /// <param name="token">A cancellation token that is monitored throughout
    /// the lifetime of the method.</param>
    /// <returns>A value task that completes when the entry is written.</returns>
    /// <exception cref="OperationCanceledException">
    /// <paramref name="token"/> requests cancellation while the write is in progress.
    /// </exception>
    public static async ValueTask SetAsync(
        this IDistributedCache cache,
        string key,
        string value,
        CancellationToken token = default
        )
    {
        var bytes = Encoding.UTF8.GetBytes(
            value,
            0,
            value.Length
            );

        await cache.SetAsync(
            key,
            bytes,
            token
            ).ConfigureAwait(false);
    }

    /// <summary>
    /// This method sets the specified object into the cache.
    /// </summary>
    /// <typeparam name="T">The type of cached object.</typeparam>
    /// <param name="cache">The cache to use for the operation.</param>
    /// <param name="key">The key to use for the operation.</param>
    /// <param name="obj">The object reference to use for the operation.</param>
    /// <param name="token">A cancellation token that is monitored throughout
    /// the lifetime of the method.</param>
    /// <returns>A value task that completes when the entry is written.</returns>
    /// <exception cref="JsonException">
    /// <paramref name="obj"/> serialized to an empty string.
    /// </exception>
    /// <exception cref="OperationCanceledException">
    /// <paramref name="token"/> requests cancellation while the write is in progress.
    /// </exception>
    public static async ValueTask SetAsync<T>(
        this IDistributedCache cache,
        string key,
        T obj,
        CancellationToken token = default
        ) where T : class
    {
        var json = JsonSerializer.Serialize(
            obj,
            _jsonSerializationOptions
            );

        if (string.IsNullOrEmpty(json))
        {
            throw new JsonException(
                $"The object failed to serialize for key: '{key}'"
                );
        }

        var bytes = Encoding.UTF8.GetBytes(
            json,
            0,
            json.Length
            );

        await cache.SetAsync(
            key,
            bytes,
            token
            ).ConfigureAwait(false);
    }

    /// <summary>
    /// This method sets the specified string into the cache.
    /// </summary>
    /// <param name="cache">The cache to use for the operation.</param>
    /// <param name="key">The key to use for the operation.</param>
    /// <param name="value">The value to use for the operation.</param>
    /// <param name="entryOptions">The caching entry options to use for 
    /// the operation.</param>
    /// <param name="token">A cancellation token that is monitored throughout
    /// the lifetime of the method.</param>
    /// <returns>A value task that completes when the entry is written.</returns>
    /// <exception cref="OperationCanceledException">
    /// <paramref name="token"/> requests cancellation while the write is in progress.
    /// </exception>
    public static async ValueTask SetAsync(
        this IDistributedCache cache,
        string key,
        string value,
        DistributedCacheEntryOptions entryOptions,
        CancellationToken token = default
        )
    {
        var bytes = Encoding.UTF8.GetBytes(
            value,
            0,
            value.Length
            );

        await cache.SetAsync(
            key,
            bytes,
            entryOptions,
            token
            ).ConfigureAwait(false);
    }

    /// <summary>
    /// This method sets the specified object into the cache.
    /// </summary>
    /// <typeparam name="T">The type of cached object.</typeparam>
    /// <param name="cache">The cache to use for the operation.</param>
    /// <param name="key">The key to use for the operation.</param>
    /// <param name="obj">The object reference to use for the operation.</param>
    /// <param name="entryOptions">The caching entry options to use for 
    /// the operation.</param>
    /// <param name="token">A cancellation token that is monitored throughout
    /// the lifetime of the method.</param>
    /// <returns>A value task that completes when the entry is written.</returns>
    /// <exception cref="JsonException">
    /// <paramref name="obj"/> serialized to an empty string.
    /// </exception>
    /// <exception cref="OperationCanceledException">
    /// <paramref name="token"/> requests cancellation while the write is in progress.
    /// </exception>
    public static async ValueTask SetAsync<T>(
        this IDistributedCache cache,
        string key,
        T obj,
        DistributedCacheEntryOptions entryOptions,
        CancellationToken token = default
        ) where T : class
    {
        var json = JsonSerializer.Serialize(
            obj,
            _jsonSerializationOptions
            );

        if (string.IsNullOrEmpty(json))
        {
            throw new JsonException(
                $"The object failed to serialize for key: '{key}'"
                );
        }

        var bytes = Encoding.UTF8.GetBytes(
            json, 
            0, 
            json.Length
            );

        await cache.SetAsync(
            key,
            bytes,
            entryOptions,
            token
            ).ConfigureAwait(false);
    }

    /// <summary>
    /// This method sets the specified object into the cache.
    /// </summary>
    /// <typeparam name="T">The type of cached object.</typeparam>
    /// <param name="cache">The cache to use for the operation.</param>
    /// <param name="key">The key to use for the operation.</param>
    /// <param name="obj">The object reference to use for the operation.</param>
    /// <exception cref="JsonException">
    /// <paramref name="obj"/> serialized to an empty string.
    /// </exception>
    public static void Set<T>(
        this IDistributedCache cache,
        string key,
        T obj
        ) where T : class
    {
        var json = JsonSerializer.Serialize(
            obj,
            _jsonSerializationOptions
            );

        if (string.IsNullOrEmpty(json))
        {
            throw new JsonException(
                $"The object failed to serialize for key: '{key}'"
                );
        }

        var bytes = Encoding.UTF8.GetBytes(
            json,
            0,
            json.Length
            );

        cache.Set(key, bytes);
    }

    /// <summary>
    /// This method sets the specified object into the cache.
    /// </summary>
    /// <typeparam name="T">The type of cached object.</typeparam>
    /// <param name="cache">The cache to use for the operation.</param>
    /// <param name="key">The key to use for the operation.</param>
    /// <param name="obj">The object reference to use for the operation.</param>
    /// <param name="options">The cache options to use for the operation.</param>
    /// <exception cref="JsonException">
    /// <paramref name="obj"/> serialized to an empty string.
    /// </exception>
    public static void Set<T>(
        this IDistributedCache cache,
        string key,
        T obj,
        DistributedCacheEntryOptions options
        ) where T : class
    {
        var json = JsonSerializer.Serialize(
            obj,
            _jsonSerializationOptions
            );

        if (string.IsNullOrEmpty(json))
        {
            throw new JsonException(
                $"The object failed to serialize for key: '{key}'"
                );
        }

        var bytes = Encoding.UTF8.GetBytes(
            json,
            0,
            json.Length
            );

        cache.Set(key, bytes, options);
    }

    /// <summary>
    /// This method sets the specified object into the cache.
    /// </summary>
    /// <param name="cache">The cache to use for the operation.</param>
    /// <param name="key">The key to use for the operation.</param>
    /// <param name="value">The value to use for the operation.</param>
    public static void Set(
        this IDistributedCache cache,
        string key,
        string value
        ) 
    {
        var bytes = Encoding.UTF8.GetBytes(
            value,
            0,
            value.Length
            );

        cache.Set(key, bytes);
    }

    /// <summary>
    /// This method gets the specified object from the cache.
    /// </summary>
    /// <typeparam name="T">The type of object to use for the operation.</typeparam>
    /// <param name="cache">The cache to use for the operation.</param>
    /// <param name="key">The key to use for the operation.</param>
    /// <param name="token">A cancellation token that is monitored throughout
    /// the lifetime of the method.</param>
    /// <returns>
    /// The deserialized value, or <c>null</c> when the key is missing or empty.
    /// </returns>
    /// <exception cref="JsonException">
    /// The cached payload is not valid JSON for <typeparamref name="T"/>.
    /// </exception>
    /// <exception cref="OperationCanceledException">
    /// <paramref name="token"/> requests cancellation while the read is in progress.
    /// </exception>
    public static async ValueTask<T?> GetAsync<T>(
        this IDistributedCache cache,
        string key,
        CancellationToken token = default
        ) where T : class
    {
        var bytes = await cache.GetAsync(
            key,
            token
            ).ConfigureAwait(false);

        if (bytes is null || bytes.Length == 0)
        {
            return default; // Wasn't in the cache.
        }

        var json = Encoding.UTF8.GetString(
            bytes
            );

        var obj = JsonSerializer.Deserialize<T>(
            json,
            _jsonSerializationOptions
            );

        return obj;
    }

    /// <summary>
    /// This method attempts to get the object associated with the given
    /// key. If the key is not found, the <paramref name="setDelegate"/>
    /// is called to create the object, which is then set in the cache using
    /// the <paramref name="key"/> value.
    /// </summary>
    /// <param name="cache">The cache to use for the operation.</param>
    /// <param name="key">The key to use for the operation.</param>
    /// <param name="setDelegate">The delegate to call in the event the
    /// key does not belong to the cache.</param>
    /// <param name="token">A cancellation token that is monitored throughout
    /// the lifetime of the method.</param>
    /// <returns>The value of the object associated with the given key.</returns>
    /// <exception cref="OperationCanceledException">
    /// <paramref name="token"/> requests cancellation while the operation is in progress.
    /// </exception>
    public static async ValueTask<byte[]> GetOrSetAsync(
        this IDistributedCache cache,
        string key,
        Func<byte[]> setDelegate,
        CancellationToken token = default
        ) 
    {
        var bytes = await cache.GetAsync(
            key,
            token
            ).ConfigureAwait(false);

        if (bytes is null || bytes.Length == 0)
        {
            bytes = setDelegate.Invoke();

            await cache.SetAsync(
                key, 
                bytes,
                token
                ).ConfigureAwait(false);  
        }

        return bytes;
    }

    /// <summary>
    /// This method attempts to get the string associated with the given
    /// key. If the key is not found, the <paramref name="setDelegate"/>
    /// is called to create the string, which is then set in the cache using
    /// the <paramref name="key"/> value.
    /// </summary>
    /// <param name="cache">The cache to use for the operation.</param>
    /// <param name="key">The key to use for the operation.</param>
    /// <param name="options">The cache options to use for the operation.</param>
    /// <param name="setDelegate">The delegate to call in the event the
    /// key does not belong to the cache.</param>
    /// <param name="token">A cancellation token that is monitored throughout
    /// the lifetime of the method.</param>
    /// <returns>The value of the string associated with the given key.</returns>
    /// <exception cref="OperationCanceledException">
    /// <paramref name="token"/> requests cancellation while the operation is in progress.
    /// </exception>
    public static async ValueTask<string> GetOrSetAsync(
        this IDistributedCache cache,
        string key,
        DistributedCacheEntryOptions options,
        Func<string> setDelegate,
        CancellationToken token = default
        )
    {
        var bytes = await cache.GetAsync(
            key,
            token
            ).ConfigureAwait(false);

        var value = "";

        if (bytes is null || bytes.Length == 0)
        {
            value = setDelegate.Invoke();
            bytes = Encoding.UTF8.GetBytes(value);

            await cache.SetAsync(
                key,
                bytes,
                options,
                token
                ).ConfigureAwait(false);
        }
        else
        {
            value = Encoding.UTF8.GetString(bytes);
        }

        return value;
    }

    /// <summary>
    /// This method attempts to get the bytes associated with the given
    /// key. If the key is not found, the <paramref name="setDelegate"/>
    /// is called to create the object, which is then set in the cache using
    /// the <paramref name="key"/> value.
    /// </summary>
    /// <param name="cache">The cache to use for the operation.</param>
    /// <param name="key">The key to use for the operation.</param>
    /// <param name="options">The cache options to use for the operation.</param>
    /// <param name="setDelegate">The delegate to call in the event the
    /// key does not belong to the cache.</param>
    /// <param name="token">A cancellation token that is monitored throughout
    /// the lifetime of the method.</param>
    /// <returns>The value of the bytes associated with the given key.</returns>
    /// <exception cref="JsonException">
    /// <paramref name="setDelegate"/> produced an empty result for a missing key.
    /// </exception>
    /// <exception cref="OperationCanceledException">
    /// <paramref name="token"/> requests cancellation while the operation is in progress.
    /// </exception>
    public static async ValueTask<byte[]> GetOrSetAsync(
        this IDistributedCache cache,
        string key,
        DistributedCacheEntryOptions options,
        Func<byte[]> setDelegate,
        CancellationToken token = default
        )
    {
        var bytes = await cache.GetAsync(
            key,
            token
            ).ConfigureAwait(false);

        if (bytes is null || bytes.Length == 0)
        {
            bytes = setDelegate.Invoke();
            if (bytes is null || bytes.Length == 0)
            {
                throw new JsonException(
                    $"The delegate failed to return data for key: '{key}'"
                    );
            }

            await cache.SetAsync(
                key,
                bytes,
                options,
                token
                ).ConfigureAwait(false);
        }

        return bytes;
    }

    /// <summary>
    /// This method attempts to get the string associated with the given
    /// key. If the key is not found, the <paramref name="setDelegate"/>
    /// is called to create the string, which is then set in the cache using
    /// the <paramref name="key"/> value.
    /// </summary>
    /// <param name="cache">The cache to use for the operation.</param>
    /// <param name="key">The key to use for the operation.</param>
    /// <param name="setDelegate">The delegate to call in the event the
    /// key does not belong to the cache.</param>
    /// <param name="token">A cancellation token that is monitored throughout
    /// the lifetime of the method.</param>
    /// <returns>The value of the string associated with the given key.</returns>
    /// <exception cref="OperationCanceledException">
    /// <paramref name="token"/> requests cancellation while the operation is in progress.
    /// </exception>
    public static async ValueTask<string> GetOrSetAsync(
        this IDistributedCache cache,
        string key,
        Func<string> setDelegate,
        CancellationToken token = default
        ) 
    {
        var bytes = await cache.GetAsync(
            key,
            token
            ).ConfigureAwait(false);

        var value = "";

        if (bytes is null || bytes.Length == 0)
        {
            value = setDelegate.Invoke();
            bytes = Encoding.UTF8.GetBytes(value);

            await cache.SetAsync(
                key,
                bytes,
                token
                ).ConfigureAwait(false);
        }
        else
        {
            value = Encoding.UTF8.GetString(bytes);
        }            

        return value;
    }

    /// <summary>
    /// This method attempts to get the object associated with the given
    /// key. If the key is not found, the <paramref name="setDelegate"/>
    /// is called to create the object, which is then set in the cache using
    /// the <paramref name="key"/> value.
    /// </summary>
    /// <typeparam name="T">The type of associated object.</typeparam>
    /// <param name="cache">The cache to use for the operation.</param>
    /// <param name="key">The key to use for the operation.</param>
    /// <param name="setDelegate">The delegate to call in the event the
    /// key does not belong to the cache.</param>
    /// <param name="token">A cancellation token that is monitored throughout
    /// the lifetime of the method.</param>
    /// <returns>The value of the object associated with the given key.</returns>
    /// <exception cref="JsonException">
    /// <paramref name="setDelegate"/> returned <c>null</c> for a missing key.
    /// </exception>
    /// <exception cref="OperationCanceledException">
    /// <paramref name="token"/> requests cancellation while the operation is in progress.
    /// </exception>
    public static async ValueTask<T?> GetOrSetAsync<T>(
        this IDistributedCache cache,
        string key,
        Func<T> setDelegate,
        CancellationToken token = default
        ) where T : class
    {
        var obj = await cache.GetAsync<T>(
            key,
            token
            ).ConfigureAwait(false);

        if (obj is null)
        {
            obj = setDelegate.Invoke();
            if (obj is null)
            {
                throw new JsonException(
                    $"The delegate returned NULL for key: '{key}'"
                    );
            }

            await cache.SetAsync(
                key,
                obj,
                token
                ).ConfigureAwait(false);
        }

        return obj;
    }

    /// <summary>
    /// This method attempts to get the object associated with the given
    /// key. If the key is not found, the <paramref name="setDelegate"/>
    /// is called to create the object, which is then set in the cache using
    /// the <paramref name="key"/> value.
    /// </summary>
    /// <typeparam name="T">The type of associated object.</typeparam>
    /// <param name="cache">The cache to use for the operation.</param>
    /// <param name="key">The key to use for the operation.</param>
    /// <param name="options">The cache options to use for the operation.</param>
    /// <param name="setDelegate">The delegate to call in the event the
    /// key does not belong to the cache.</param>
    /// <param name="token">A cancellation token that is monitored throughout
    /// the lifetime of the method.</param>
    /// <returns>The value of the object associated with the given key.</returns>
    /// <exception cref="JsonException">
    /// <paramref name="setDelegate"/> returned <c>null</c> for a missing key.
    /// </exception>
    /// <exception cref="OperationCanceledException">
    /// <paramref name="token"/> requests cancellation while the operation is in progress.
    /// </exception>
    public static async ValueTask<T?> GetOrSetAsync<T>(
        this IDistributedCache cache,
        string key,
        DistributedCacheEntryOptions options,
        Func<T> setDelegate,
        CancellationToken token = default
        ) where T : class
    {
        var obj = await cache.GetAsync<T>(
            key,
            token
            ).ConfigureAwait(false);

        if (obj is null)
        {
            obj = setDelegate.Invoke();
            if (obj is null)
            {
                throw new JsonException(
                    $"The delegate returned NULL for key: '{key}'"
                    );
            }

            await cache.SetAsync(
                key,
                obj,
                options,
                token
                ).ConfigureAwait(false);
        }

        return obj;
    }

}

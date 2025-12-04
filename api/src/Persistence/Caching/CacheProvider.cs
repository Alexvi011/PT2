// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Caching.Memory;

namespace Persistence.Caching;

internal sealed class CacheProvider : ICacheProvider
{
    private readonly MemoryCache _cache;

    public CacheProvider()
    {
        MemoryCacheOptions memoryCacheOptions = new()
        {
            ExpirationScanFrequency = TimeSpan.FromSeconds(10)
        };

        _cache = new MemoryCache(memoryCacheOptions);
    }

    public T? GetData<T>(string key)
    {
        _cache.TryGetValue(key, out T? data);

        return data;
    }

    public void SetData<T>(string key, T data, int expiration)
    {
        if (string.IsNullOrEmpty(key) || expiration <= 0)
            return;

        _cache.Remove(key);

        MemoryCacheEntryOptions memoryCacheEntryOptions = new()
        {
            Priority = CacheItemPriority.Normal,
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(expiration)
        };

        _cache.Set(key, data, memoryCacheEntryOptions);
    }

    public string GetKey(string entity, string action, params object[] filters)
    {
        if (string.IsNullOrWhiteSpace(entity) || string.IsNullOrWhiteSpace(action) || entity.Contains(' ') || action.Contains(' '))
            return string.Empty;

        StringBuilder stringBuilder = new($"{entity}:{action}");

        if (filters.Length <= 0)
            return GenerateHash(stringBuilder.ToString().ToLowerInvariant());

        foreach (object item in filters)
        {
            stringBuilder.Append(':');

            switch (item.GetType().Name)
            {
                default:
                    stringBuilder.Append(item);
                    break;
            }
        }

        return GenerateHash(stringBuilder.ToString());
    }

    private static string GenerateHash(string? input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        byte[] bytes = Encoding.UTF8.GetBytes(input);

        byte[] hashBytes = SHA256.HashData(bytes);

        return Convert.ToBase64String(hashBytes);
    }
}

using System.Collections.Generic;
using System.Linq;
using UnityEngine;
internal class AssetCache
{
    private readonly Dictionary<string, CachedAsset> cache = new();

    public bool TryGet(string key, out Object asset)
    {
        if (cache.TryGetValue(key, out var entry))
        {
            asset = entry.Asset;
            return true;
        }
        asset = null;
        return false;
    }

    public void Add(string key, Object asset, string providerId)
    {
        if (cache.ContainsKey(key))
            return;
        cache[key] = new CachedAsset { Asset = asset, RefCount = 0, ProviderId = providerId };
    }

    public void Retain(string key)
    {
        if (cache.TryGetValue(key, out var entry))
            entry.RefCount++;
    }

    public void Release(string key)
    {
        if (cache.TryGetValue(key, out var entry))
        {
            entry.RefCount--;
            if (entry.RefCount <= 0)
            {
                if (entry.Asset != null && !(entry.Asset is GameObject))
                    Resources.UnloadAsset(entry.Asset);
                cache.Remove(key);
            }
        }
    }

    public void ClearUnused()
    {
        var toRemove = cache.Where(kvp => kvp.Value.RefCount <= 0).Select(kvp => kvp.Key).ToList();
        foreach (var key in toRemove)
        {
            if (cache[key].Asset != null)
                Resources.UnloadAsset(cache[key].Asset);
            cache.Remove(key);
        }
    }
}
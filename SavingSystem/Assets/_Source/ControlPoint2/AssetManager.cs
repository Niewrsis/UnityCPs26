using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;

public class AssetManager : MonoBehaviour, IAssetService
{
    public static AssetManager Instance { get; private set; }

    [SerializeField] private bool useMockProvider = false;

    private readonly List<IAssetProvider> providers = new();
    private readonly AssetCache cache = new();
    private readonly Dictionary<string, List<object>> pendingRequests = new();

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (useMockProvider)
            providers.Add(new MockAssetProvider());
        else
            providers.Add(new ResourcesAssetProvider());
    }

    public AssetHandle<T> LoadAsync<T>(string key, CancellationToken cancellationToken = default) where T : UnityEngine.Object
    {
        var handle = new AssetHandle<T>(
            onCompletedCallback: h => { },
            onDisposeCallback: () => Release(key)
        );

        if (cache.TryGet(key, out var cachedAsset))
        {
            cache.Retain(key);
            handle.Complete(cachedAsset as T);
            return handle;
        }

        if (pendingRequests.TryGetValue(key, out var handles))
        {
            handles.Add(handle);
            return handle;
        }

        var provider = providers.FirstOrDefault(p => p.CanProvide(key));
        if (provider == null)
        {
            handle.Fail($"No provider can handle key '{key}'");
            return handle;
        }

        pendingRequests[key] = new List<object> { handle };
        provider.LoadAsync<T>(
            key,
            onSuccess: asset =>
            {
                if (!pendingRequests.ContainsKey(key)) return;

                cache.Add(key, asset, provider.Id);
                var handlesList = pendingRequests[key];
                foreach (var h in handlesList.OfType<AssetHandle<T>>())
                {
                    cache.Retain(key);
                    h.Complete(asset);
                }
                pendingRequests.Remove(key);
            },
            onError: error =>
            {
                if (!pendingRequests.ContainsKey(key)) return;
                var handlesList = pendingRequests[key];
                foreach (var h in handlesList.OfType<AssetHandle<T>>())
                    h.Fail(error);
                pendingRequests.Remove(key);
            },
            onProgress: progress =>
            {
                if (pendingRequests.TryGetValue(key, out var handlesList))
                    foreach (var h in handlesList.OfType<AssetHandle<T>>())
                        h.SetProgress(progress);
            },
            cancellationToken
        );

        return handle;
    }

    public AssetHandle<T> Load<T>(string key) where T : UnityEngine.Object
    {
        throw new NotImplementedException("Sync didn't used.");
    }

    public void Preload(string[] keys, Action<float> onProgress = null)
    {

    }

    public void ReleaseUnused()
    {
        cache.ClearUnused();
    }

    private void Release(string key)
    {
        cache.Release(key);
    }
}
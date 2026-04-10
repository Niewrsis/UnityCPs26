using System;
using System.Threading;
using UnityEngine;

public class ResourcesAssetProvider : IAssetProvider
{
    public string Id => "Resources";

    public bool CanProvide(string key) => true;

    public void LoadAsync<T>(string key, Action<T> onSuccess, Action<string> onError, Action<float> onProgress, CancellationToken ct) where T : UnityEngine.Object
    {
        var request = Resources.LoadAsync<T>(key);
        request.completed += _ =>
        {
            if (ct.IsCancellationRequested)
            {
                onError?.Invoke("Cancelled");
                return;
            }
            var asset = request.asset as T;
            if (asset != null)
                onSuccess?.Invoke(asset);
            else
                onError?.Invoke($"Asset of type {typeof(T)} not found at key '{key}' in Resources.");
        };
    }

    public T Load<T>(string key) where T : UnityEngine.Object => Resources.Load<T>(key);
}
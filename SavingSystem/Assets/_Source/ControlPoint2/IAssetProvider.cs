using System;
using System.Threading;

public interface IAssetProvider
{
    string Id { get; }
    bool CanProvide(string key);
    void LoadAsync<T>(string key, Action<T> onSuccess, Action<string> onError, Action<float> onProgress, CancellationToken ct) where T : UnityEngine.Object;
    T Load<T>(string key) where T : UnityEngine.Object;
}
using System;
using System.Threading;
using UnityEngine;

public interface IAssetService
{
    AssetHandle<T> LoadAsync<T>(string key, CancellationToken cancellationToken = default) where T : UnityEngine.Object;
    AssetHandle<T> Load<T>(string key) where T : UnityEngine.Object;
    void Preload(string[] keys, Action<float> onProgress = null);
    void ReleaseUnused();
}
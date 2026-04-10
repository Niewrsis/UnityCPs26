using System;
using System.Threading;
using UnityEngine;

public class MockAssetProvider : IAssetProvider
{
    public string Id => "Mock";

    public bool CanProvide(string key) => true;

    public void LoadAsync<T>(string key, Action<T> onSuccess, Action<string> onError, Action<float> onProgress, CancellationToken ct) where T : UnityEngine.Object
    {
        if (typeof(T) == typeof(Sprite))
        {
            var tex = new Texture2D(64, 64);
            var sprite = Sprite.Create(tex, new Rect(0, 0, 64, 64), Vector2.one * 0.5f);
            onSuccess?.Invoke(sprite as T);
        }
        else if (typeof(T) == typeof(AudioClip))
        {
            var clip = AudioClip.Create("mock", 44100, 1, 44100, false);
            onSuccess?.Invoke(clip as T);
        }
        else
        {
            onError?.Invoke($"Mock provider cannot create type {typeof(T)}");
        }
    }

    public T Load<T>(string key) where T : UnityEngine.Object => null;
}
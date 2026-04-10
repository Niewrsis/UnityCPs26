using System;

public sealed class AssetHandle<T> : IDisposable where T : UnityEngine.Object
{
    public T Asset { get; private set; }
    public bool IsDone { get; private set; }
    public bool IsSuccess { get; private set; }
    public string Error { get; private set; }
    public float Progress { get; private set; }

    private readonly Action<AssetHandle<T>> onCompletedCallback;
    private readonly Action onDisposeCallback;
    private bool disposed;

    public AssetHandle(Action<AssetHandle<T>> onCompletedCallback, Action onDisposeCallback)
    {
        this.onCompletedCallback = onCompletedCallback;
        this.onDisposeCallback = onDisposeCallback;
    }

    internal void Complete(T asset)
    {
        Asset = asset;
        IsSuccess = asset != null;
        IsDone = true;
        Progress = 1f;
        onCompletedCallback?.Invoke(this);
    }

    internal void Fail(string error)
    {
        Error = error;
        IsSuccess = false;
        IsDone = true;
        Progress = 1f;
        onCompletedCallback?.Invoke(this);
    }

    internal void SetProgress(float progress) => Progress = progress;

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        onDisposeCallback?.Invoke();
    }
}
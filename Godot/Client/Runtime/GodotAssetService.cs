using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Godot;

namespace Lemon.Client
{
    public static class GodotAssetService
    {
        private sealed class PendingLoad
        {
            public string Path;
            public List<UniTaskCompletionSource<Resource>> Waiters = new();
        }

        private static readonly Dictionary<string, PendingLoad> Pending = new();
        private static readonly List<PendingLoad> PendingList = new();

        public static UniTask<T> LoadAsync<T>(string path) where T : Resource
        {
            UniTask<Resource> resourceTask = LoadResourceAsync(path);
            return CastAsync<T>(resourceTask);
        }

        private static async UniTask<T> CastAsync<T>(UniTask<Resource> task) where T : Resource
        {
            Resource resource = await task;
            return resource as T;
        }

        public static UniTask<Resource> LoadResourceAsync(string path)
        {
            UniTaskCompletionSource<Resource> task = new();
            if (string.IsNullOrEmpty(path))
            {
                task.TrySetException(new ArgumentException("godot resource path is empty"));
                return task.Task;
            }

            if (Pending.TryGetValue(path, out PendingLoad existing))
            {
                existing.Waiters.Add(task);
                return task.Task;
            }

            if (!ResourceLoader.Exists(path))
            {
                task.TrySetException(new System.IO.FileNotFoundException($"godot resource not found: {path}"));
                return task.Task;
            }

            Error error = ResourceLoader.LoadThreadedRequest(path, "", true, ResourceLoader.CacheMode.Reuse);
            if (error != Error.Ok)
            {
                task.TrySetException(new InvalidOperationException($"godot resource request failed: {path}, error={error}"));
                return task.Task;
            }

            PendingLoad pending = new PendingLoad { Path = path };
            pending.Waiters.Add(task);
            Pending[path] = pending;
            PendingList.Add(pending);
            return task.Task;
        }

        public static void Poll()
        {
            if (PendingList.Count == 0)
            {
                return;
            }

            for (int i = PendingList.Count - 1; i >= 0; i--)
            {
                PendingLoad pending = PendingList[i];
                Godot.Collections.Array progress = new Godot.Collections.Array();
                ResourceLoader.ThreadLoadStatus status = ResourceLoader.LoadThreadedGetStatus(pending.Path, progress);
                if (status == ResourceLoader.ThreadLoadStatus.InProgress)
                {
                    continue;
                }

                PendingList.RemoveAt(i);
                Pending.Remove(pending.Path);

                if (status == ResourceLoader.ThreadLoadStatus.Loaded)
                {
                    Resource resource = ResourceLoader.LoadThreadedGet(pending.Path);
                    foreach (UniTaskCompletionSource<Resource> waiter in pending.Waiters)
                    {
                        waiter.TrySetResult(resource);
                    }
                }
                else
                {
                    Exception exception = new InvalidOperationException($"godot resource load failed: {pending.Path}, status={status}");
                    foreach (UniTaskCompletionSource<Resource> waiter in pending.Waiters)
                    {
                        waiter.TrySetException(exception);
                    }
                }
            }
        }
    }
}

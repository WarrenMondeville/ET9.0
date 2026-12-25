using System;
using System.Collections.Generic;
using Godot;

namespace ET.GodotClient
{
    public static class GodotAssetService
    {
        private sealed class PendingLoad
        {
            public string Path;
            public List<ETTask<Resource>> Waiters = new();
        }

        private static readonly Dictionary<string, PendingLoad> Pending = new();
        private static readonly List<PendingLoad> PendingList = new();

        public static ETTask<T> LoadAsync<T>(string path) where T : Resource
        {
            ETTask<Resource> resourceTask = LoadResourceAsync(path);
            return CastAsync<T>(resourceTask);
        }

        private static async ETTask<T> CastAsync<T>(ETTask<Resource> task) where T : Resource
        {
            Resource resource = await task;
            return resource as T;
        }

        public static ETTask<Resource> LoadResourceAsync(string path)
        {
            ETTask<Resource> task = ETTask<Resource>.Create();
            if (string.IsNullOrEmpty(path))
            {
                task.SetException(new ArgumentException("godot resource path is empty"));
                return task;
            }

            if (Pending.TryGetValue(path, out PendingLoad existing))
            {
                existing.Waiters.Add(task);
                return task;
            }

            if (!ResourceLoader.Exists(path))
            {
                task.SetException(new System.IO.FileNotFoundException($"godot resource not found: {path}"));
                return task;
            }

            Error error = ResourceLoader.LoadThreadedRequest(path, "", true, ResourceLoader.CacheMode.Reuse);
            if (error != Error.Ok)
            {
                task.SetException(new InvalidOperationException($"godot resource request failed: {path}, error={error}"));
                return task;
            }

            PendingLoad pending = new PendingLoad { Path = path };
            pending.Waiters.Add(task);
            Pending[path] = pending;
            PendingList.Add(pending);
            return task;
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
                    foreach (ETTask<Resource> waiter in pending.Waiters)
                    {
                        waiter.SetResult(resource);
                    }
                }
                else
                {
                    Exception exception = new InvalidOperationException($"godot resource load failed: {pending.Path}, status={status}");
                    foreach (ETTask<Resource> waiter in pending.Waiters)
                    {
                        waiter.SetException(exception);
                    }
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;

namespace Lemon
{
    public class NavmeshNode: Singleton<NavmeshNode>, ISingletonAwake
    {
        public struct RecastFileLoader
        {
            public string Name { get; set; }
        }

        private readonly Dictionary<string, byte[]> navmeshs = new();
        
        public void Awake()
        {
        }
        
        public byte[] Get(string name)
        {
            lock (this)
            {
                if (this.navmeshs.TryGetValue(name, out byte[] bytes))
                {
                    return bytes;
                }

                byte[] buffer =
                        EventSystem.Instance.Invoke<NavmeshNode.RecastFileLoader, byte[]>(
                            new NavmeshNode.RecastFileLoader() { Name = name });
                if (buffer.Length == 0)
                {
                    throw new Exception($"no nav data: {name}");
                }

                this.navmeshs[name] = buffer;
                return buffer;
            }
        }
    }
}
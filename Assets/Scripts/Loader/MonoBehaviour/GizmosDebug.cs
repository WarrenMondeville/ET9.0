using System.Collections.Generic;
using UnityEngine;

namespace ET
{
    /// <summary>
    /// 寻路调试可视化：把 Path 里的点连成线画在 Scene 视图。
    /// demores/Scenes/Map1、Map2 里的 World 节点挂着它（guid 必须保持不变，否则场景会变成 Missing Script）。
    /// </summary>
    public class GizmosDebug: MonoBehaviour
    {
        public static GizmosDebug Instance { get; private set; }

        public List<Vector3> Path = new();

        private void Awake()
        {
            Instance = this;
        }

        private void OnDrawGizmos()
        {
            if (this.Path == null || this.Path.Count < 2)
            {
                return;
            }
            for (int i = 0; i < Path.Count - 1; ++i)
            {
                Gizmos.DrawLine(Path[i], Path[i + 1]);
            }
        }
    }
}

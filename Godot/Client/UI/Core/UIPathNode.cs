using System;
using System.Collections.Generic;

namespace Lemon.Client
{
    public partial class UIPathNode : Entity, IAwake, IDestroy
    {
        public static UIPathNode Instance { get; set; }

        public Dictionary<int, string> WindowPrefabPath = new Dictionary<int, string>();
        public Dictionary<string, int> WindowTypeIdDict = new Dictionary<string, int>();

        public void Awake()
        {
            UIPathNode.Instance = this;
            foreach (WindowID windowID in Enum.GetValues(typeof (WindowID)))
            {
                string dlgName = "Dlg" + windowID.ToString().Split('_')[1];
                this.WindowPrefabPath[(int)windowID] = dlgName;
                this.WindowTypeIdDict[dlgName] = (int)windowID;
            }
        }

        public void Destroy()
        {
            this.WindowPrefabPath.Clear();
            this.WindowTypeIdDict.Clear();
            UIPathNode.Instance = null;
        }

        public static string GetScenePath(WindowID id)
        {
            if (Instance == null || !Instance.WindowPrefabPath.TryGetValue((int)id, out string dlgName))
            {
                return null;
            }
            return $"res://Assets/UI/Dlg/{dlgName}.tscn";
        }
    }
}

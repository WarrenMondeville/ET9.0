using System;
using System.Collections.Generic;

namespace ET.Client
{
    public partial class UIPathComponent : Entity, IAwake, IDestroy
    {
        public static UIPathComponent Instance { get; set; }

        public Dictionary<int, string> WindowPrefabPath = new Dictionary<int, string>();
        public Dictionary<string, int> WindowTypeIdDict = new Dictionary<string, int>();

        public void Awake()
        {
            UIPathComponent.Instance = this;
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
            UIPathComponent.Instance = null;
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

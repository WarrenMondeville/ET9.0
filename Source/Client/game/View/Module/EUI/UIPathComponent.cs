using System.Collections.Generic;
using System;

namespace ET.Client
{
    public partial class UIPathComponent : Entity,IAwake,IDestroy
    {
        public static UIPathComponent Instance { get; set; }

        public  Dictionary<int, string> WindowPrefabPath = new Dictionary<int, string>();
        
        public  Dictionary<string,int> WindowTypeIdDict = new Dictionary<string, int>();

        public void Awake()
        {
            UIPathComponent.Instance = this;
            this.AwakeCore();
        }

        public void Destroy()
        {
            this.WindowPrefabPath.Clear();
            this.WindowTypeIdDict.Clear();
            UIPathComponent.Instance = null;
        }

        public void AwakeCore()
        {
            foreach (WindowID windowID in Enum.GetValues(typeof(WindowID)))
            {
                string dlgName = "Dlg" + windowID.ToString().Split('_')[1];
                this.WindowPrefabPath.Add((int)windowID , dlgName);
                this.WindowTypeIdDict.Add(dlgName, (int)windowID );
            }
        }


    }
}
using System.Collections.Generic;
using System;

namespace ET.Client
{
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class UIPathComponent : Entity,IAwake,IDestroy
    {
        [StaticField]
        public static UIPathComponent Instance { get; set; }

        public  Dictionary<int, string> WindowPrefabPath = new Dictionary<int, string>();
        
        public  Dictionary<string,int> WindowTypeIdDict = new Dictionary<string, int>();

        private void Awake()
        {
            UIPathComponent.Instance = this;
            this.AwakeCore();
        }

        private void Destroy()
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

        public class UIPathComponent_AwakeSystem: AwakeSystem<UIPathComponent>
        {
            protected override void Awake(UIPathComponent self)
            {
                self.Awake();
            }
        }

        public class UIPathComponent_DestroySystem: DestroySystem<UIPathComponent>
        {
            protected override void Destroy(UIPathComponent self)
            {
                self.Destroy();
            }
        }
    }
}
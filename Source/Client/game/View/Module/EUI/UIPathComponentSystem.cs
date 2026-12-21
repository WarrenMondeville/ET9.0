using System;

namespace ET.Client
{
    
    [FriendOf(typeof(UIPathComponent))]
    public class UIPathComponentAwakeSystem : AwakeSystem<UIPathComponent>
    {
        protected override void Awake(UIPathComponent self)
        {
            UIPathComponent.Instance = self;
            self.Awake();
        }
    }
    
    [FriendOf(typeof(UIPathComponent))]
    public class UIPathComponentDestroySystem : DestroySystem<UIPathComponent>
    {
        protected override void Destroy(UIPathComponent self)
        {
            self.WindowPrefabPath.Clear();
            self.WindowTypeIdDict.Clear();
            UIPathComponent.Instance = null;
        }
    }
    
    [FriendOf(typeof(UIPathComponent))]
    public static class UIPathComponentSystem
    {
        public static void Awake(this UIPathComponent self)
        {
            foreach (WindowID windowID in Enum.GetValues(typeof(WindowID)))
            {
                string dlgName = "Dlg" + windowID.ToString().Split('_')[1];
                self.WindowPrefabPath.Add((int)windowID , dlgName);
                self.WindowTypeIdDict.Add(dlgName, (int)windowID );
            }
        }
    }
}
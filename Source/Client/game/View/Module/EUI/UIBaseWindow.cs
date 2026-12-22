using UnityEngine;

namespace ET.Client
{
    //[ChildType(typeof(WindowCoreData))]
    [EnableMethod]
    [ChildOf(typeof(UIComponent))]
    public partial class UIBaseWindow : Entity,IAwake
    {
        public bool IsPreLoad
        {
            get
            {
                return this.UIPrefabGameObject != null ;
            }
        }
        
        public Transform uiTransform
        {
            get
            {
                if (null != this.UIPrefabGameObject)
                {
                    return this.UIPrefabGameObject.transform;
                }
                return null;
            }
        }
        
        public WindowID WindowID
        {
            get
            {
                if (this.m_windowID == WindowID.WindowID_Invaild)
                {
                    Debug.LogError("window id is " + WindowID.WindowID_Invaild);
                }
                return m_windowID;
            }
            set { m_windowID = value; }
        }
        public WindowID PreWindowID
        {
            get { return m_preWindowID; }
            set { m_preWindowID = value; }
        }

        
        public WindowID m_preWindowID = WindowID.WindowID_Invaild;
        public WindowID m_windowID = WindowID.WindowID_Invaild;
        
        public GameObject UIPrefabGameObject = null;
        public WindowCoreData WindowData { get; set; }

        private void Awake()
        {
            this.WindowData = this.AddChild<WindowCoreData>();
        }

        public void SetRoot(Transform rootTransform)
        {
            if(this.uiTransform == null)
            {
                Log.Error($"uibaseWindows {this.WindowID} uiTransform is null!!!");
                return;
            }
            if(rootTransform == null)
            {
                Log.Error($"uibaseWindows {this.WindowID} rootTransform is null!!!");
                return;
            }
            this.uiTransform.SetParent(rootTransform, false);
            this.uiTransform.transform.localScale = Vector3.one;
        }

        public class UIBaseWindow_AwakeSystem: AwakeSystem<UIBaseWindow>
        {
            protected override void Awake(UIBaseWindow self)
            {
                self.Awake();
            }
        }
    }
}
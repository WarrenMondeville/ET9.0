using System.Collections.Generic;
using YooAsset;

namespace ET.Client
{
    public interface IUILogic
    {
        
    }

    public interface IUIScrollItem
    {
        
    }
    
    //[ChildType(typeof(UIBaseWindow))]
    [ComponentOf(typeof(Scene))]
    public class UIComponent : Entity,IAwake,IDestroy
    {
        public HashSet<WindowID> LoadingWindows                = new HashSet<WindowID>();
        public List<WindowID> VisibleWindowsQueue              = new List<WindowID>();
        public Dictionary<int, UIBaseWindow> AllWindowsDic { get; set; } = new Dictionary<int, UIBaseWindow>();
        public List<WindowID> UIBaseWindowlistCached           = new List<WindowID>();
        public Dictionary<int, UIBaseWindow> VisibleWindowsDic { get; set; } = new Dictionary<int, UIBaseWindow>();
        public Stack<WindowID> HideWindowsStack                = new Stack<WindowID>();
        public readonly Dictionary<string, HandleBase> AssetHandles = new Dictionary<string, HandleBase>();
    }
}

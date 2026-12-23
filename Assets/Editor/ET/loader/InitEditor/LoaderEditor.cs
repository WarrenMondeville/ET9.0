using UnityEditor;

namespace ET
{
    public static class LoaderEditor
    {
        [MenuItem("ET/Loader/Init")]
        public static void Init()
        {
#if INITED
            UnityEngine.Debug.LogError("Your project are already inited, if you want to reinit, please remove INITED define in unity!");
#else
            // 设置GlobalConfig中的SceneName字段
            SceneNameSetHelper.Run();
            
            LinkSlnHelper.Run();
            
            // 旧 Package 布局的 asmdef 引用刷新已移除（ScriptsReferencesHelper 已删除）
            
            CodeModeChangeHelper.ChangeToCodeMode("ClientServer");
            
            InitScriptHelper.Run();
            
            DefineHelper.EnableDefineSymbols("INITED", true);
#endif
        }
    }
}

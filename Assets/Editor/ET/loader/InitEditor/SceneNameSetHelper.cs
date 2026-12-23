using System;
using System.IO;
using UnityEditor;

namespace ET
{
    public static class SceneNameSetHelper
    {
        public static void Run()
        {
            GlobalConfig globalConfig = AssetDatabase.LoadAssetAtPath<GlobalConfig>("Assets/Res/loader/Resources/GlobalConfig.asset");
            //globalConfig.SceneName = packageGit.Name;
            AssetDatabase.SaveAssets();
        }
    }
}
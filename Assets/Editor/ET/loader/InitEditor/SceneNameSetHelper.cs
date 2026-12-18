using System;
using System.IO;
using UnityEditor;

namespace ET
{
    public static class SceneNameSetHelper
    {
        public static void Run()
        {
            PackageGit packageGit = PackageGitHelper.Load("Source/Tools/_package_meta/statesync/packagegit.json");
            if (packageGit == null)
            {
                throw new Exception("not found packagegit.json in Source/Tools/_package_meta/statesync");
            }
            
            GlobalConfig globalConfig = AssetDatabase.LoadAssetAtPath<GlobalConfig>("Assets/Res/loader/Resources/GlobalConfig.asset");
            globalConfig.SceneName = packageGit.Name;
            AssetDatabase.SaveAssets();
        }
    }
}
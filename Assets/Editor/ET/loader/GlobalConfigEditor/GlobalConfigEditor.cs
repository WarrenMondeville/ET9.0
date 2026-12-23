using UnityEditor;
using UnityEngine;

namespace ET
{
    [CustomEditor(typeof(GlobalConfig))]
    public class GlobalConfigEditor : Editor
    {
        private void OnEnable()
        {
            GlobalConfig globalConfig = (GlobalConfig)this.target;
            EditorResHelper.SaveAssets(globalConfig);
        }

        public override void OnInspectorGUI()
        {
            GlobalConfig globalConfig = (GlobalConfig)this.target;
            CodeMode codeMode = (CodeMode)EditorGUILayout.EnumPopup("CodeMode", globalConfig.CodeMode);
            if (codeMode != globalConfig.CodeMode)
            {
                globalConfig.CodeMode = codeMode;

                EditorResHelper.SaveAssets(globalConfig);
                AssetDatabase.Refresh();
            }

            string sceneName = EditorGUILayout.TextField($"SceneName", globalConfig.SceneName);
            if (sceneName != globalConfig.SceneName)
            {
                globalConfig.SceneName = sceneName;
                EditorResHelper.SaveAssets(globalConfig);
                AssetDatabase.Refresh();
            }

            string address = EditorGUILayout.TextField($"Address", globalConfig.Address);
            if (address != globalConfig.Address)
            {
                globalConfig.Address = address;
                EditorResHelper.SaveAssets(globalConfig);
                AssetDatabase.Refresh();
            }
        }
    }
}

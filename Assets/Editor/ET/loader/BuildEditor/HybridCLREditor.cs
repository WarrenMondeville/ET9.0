using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using HybridCLR;
using HybridCLR.Settings;
using UnityEditor;

namespace ET
{
    public static class HybridCLREditor
    {
        /// <summary>
        /// Copy stripped AOT dlls listed in the generated AOTGenericReferences.PatchedAOTAssemblyList
        /// into the YooAsset AotDlls folder consumed by CodeLoader (Assets/Res/loader/Bundles/AotDlls).
        /// </summary>
        [MenuItem("ET/HybridCLR/CopyAotDlls")]
        public static void CopyAotDll()
        {
            BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
            string fromDir = SettingsUtil.GetAssembliesPostIl2CppStripDir(target);
            if (!Directory.Exists(fromDir))
            {
                throw new DirectoryNotFoundException($"stripped AOT dll dir not found: {fromDir}. Please run HybridCLR/Generate/AotDlls or build the player first.");
            }

            List<string> aotDlls = GetPatchedAOTAssemblyList();
            const string toDir = "Assets/Res/loader/Bundles/AotDlls";
            if (Directory.Exists(toDir))
            {
                Directory.Delete(toDir, true);
            }
            Directory.CreateDirectory(toDir);

            foreach (string aotDll in aotDlls)
            {
                string src = Path.Combine(fromDir, aotDll);
                if (!File.Exists(src))
                {
                    throw new FileNotFoundException($"AOT dll not found: {src}");
                }
                File.Copy(src, Path.Combine(toDir, $"{aotDll}.bytes"), true);
            }
            UnityEngine.Debug.Log($"CopyAotDll Finish! count={aotDlls.Count}");
            AssetDatabase.Refresh();
        }

        private static List<string> GetPatchedAOTAssemblyList()
        {
            string aotRefFile = Path.Combine(UnityEngine.Application.dataPath, HybridCLRSettings.instance.outputAOTGenericReferenceFile);
            if (!File.Exists(aotRefFile))
            {
                throw new FileNotFoundException($"not found {aotRefFile}. Please run HybridCLR/Generate/AOTGenericReference first.");
            }
            string text = File.ReadAllText(aotRefFile);
            Match match = Regex.Match(text, @"PatchedAOTAssemblyList\s*=\s*new\s+List<string>\s*\{(?<body>[^}]*)\}", RegexOptions.Singleline);
            if (!match.Success)
            {
                throw new Exception($"PatchedAOTAssemblyList not found in {aotRefFile}");
            }
            List<string> result = new List<string>();
            foreach (Match item in Regex.Matches(match.Groups["body"].Value, "\"([^\"]+)\""))
            {
                result.Add(item.Groups[1].Value);
            }
            if (result.Count == 0)
            {
                throw new Exception($"PatchedAOTAssemblyList is empty in {aotRefFile}");
            }
            return result;
        }

        [MenuItem("ET/HybridCLR/Init")]
        public static void Init()
        {
            // HybridCLR itself is installed from the official package (HybridCLR/Installer...).
            // Keep the generated-files root folder for ET's build helpers.
            const string toDir = "Assets/HybridCLR";
            if (!Directory.Exists(toDir))
            {
                Directory.CreateDirectory(toDir);
            }
        }
    }
}

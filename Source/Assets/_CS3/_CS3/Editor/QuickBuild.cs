using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine.UI;

namespace CS3.Editor
{
    public class QuickBuild
    {
        [MenuItem("CS3/Quick Build - Simple Menu + Build")]
        public static void RunQuickBuild()
        {
            Debug.Log("=== Quick Build Started ===");
            
            // Build simple menu
            QuickUIBuilder.BuildSimpleMenu();
            
            Debug.Log("=== Quick Build Complete ===");
            EditorUtility.DisplayDialog("Quick Build", "Simple menu built successfully!", "OK");
        }
        
        [MenuItem("CS3/Build V3 Final")]
        public static void BuildV3Final()
        {
            Debug.Log("=== Building V3 Final ===");
            
            var buildPath = "E:\\cs3\\New Unity Project\\Builds\\CS3-V3\\CS3.exe";
            
            var scenes = new[]
            {
                "Assets/_CS3/Scenes/Bootstrap/Bootstrap.unity",
                "Assets/_CS3/Scenes/Menu/MainMenu.unity",
                "Assets/_CS3/Scenes/Gameplay/CompetitiveMap.unity"
            };
            
            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = buildPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            
            var report = BuildPipeline.BuildPlayer(options);
            
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log("=== Build Successful ===");
                EditorUtility.DisplayDialog("Build V3", "Build successful!", "OK");
            }
            else
            {
                Debug.LogError($"Build failed: {report.summary.result}");
                EditorUtility.DisplayDialog("Build V3", $"Build failed: {report.summary.result}", "OK");
            }
        }
    }
}

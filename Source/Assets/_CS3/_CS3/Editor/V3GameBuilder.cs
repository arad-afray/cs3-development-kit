using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace CS3.Editor
{
    public class V3GameBuilder
    {
        [MenuItem("CS3/Build V3 Windows x64")]
        public static void BuildV3()
        {
            Debug.Log("=== Building CS3 V3 for Windows x64 ===");
            
            // Set build settings
            PlayerSettings.productName = "CS3";
            PlayerSettings.bundleVersion = "3.0.0";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Standalone, "com.cs3.game");
            
            // Set scenes
            var scenes = new string[]
            {
                "Assets/_CS3/Scenes/Bootstrap/Bootstrap.unity",
                "Assets/_CS3/Scenes/Menu/MainMenu.unity",
                "Assets/_CS3/Scenes/Gameplay/CompetitiveMap.unity"
            };
            
            // Build player
            var buildPath = "E:/cs3/New Unity Project/Builds/CS3-V3/CS3.exe";
            var buildOptions = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = buildPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            
            var report = BuildPipeline.BuildPlayer(buildOptions);
            
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"=== Build Succeeded! ===");
                Debug.Log($"Build Path: {buildPath}");
                Debug.Log($"Build Size: {report.summary.totalSize / (1024 * 1024)} MB");
                EditorUtility.DisplayDialog("Build Success", 
                    $"CS3 V3 built successfully!\n\nPath: {buildPath}", "OK");
            }
            else
            {
                Debug.LogError($"=== Build Failed! ===");
                Debug.LogError($"Result: {report.summary.result}");
                foreach (var step in report.steps)
                {
                    if (step.messages.Length > 0)
                    {
                        foreach (var msg in step.messages)
                        {
                            Debug.LogError($"{msg.type}: {msg.content}");
                        }
                    }
                }
                EditorUtility.DisplayDialog("Build Failed", 
                    "Build failed. Check console for details.", "OK");
            }
        }
    }
}

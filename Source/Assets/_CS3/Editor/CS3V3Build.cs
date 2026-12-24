using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace CS3.Editor
{
    public class CS3V3Build
    {
        [MenuItem("CS3/Build V3 Windows x64")]
        public static void BuildV3Windows64()
        {
            string[] scenes = new string[]
            {
                "Assets/_CS3/Scenes/Bootstrap/Bootstrap.unity",
                "Assets/_CS3/Scenes/Menu/MainMenu.unity",
                "Assets/_CS3/Scenes/Gameplay/CompetitiveMap.unity"
            };
            
            string buildPath = "Builds/CS3-V3/CS3.exe";
            
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = buildPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            
            BuildReport report = BuildPipeline.BuildPlayer(options);
            
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log("Build succeeded: " + buildPath);
                Debug.Log("Build size: " + (report.summary.totalSize / (1024 * 1024)) + " MB");
            }
            else
            {
                Debug.LogError("Build failed: " + report.summary.result);
                foreach (var step in report.steps)
                {
                    if (step.messages.Length > 0)
                    {
                        foreach (var msg in step.messages)
                        {
                            Debug.LogError($"[{step.name}] {msg.content}");
                        }
                    }
                }
            }
        }
        
        [MenuItem("CS3/Build V3 and Run")]
        public static void BuildV3AndRun()
        {
            string[] scenes = new string[]
            {
                "Assets/_CS3/Scenes/Bootstrap/Bootstrap.unity",
                "Assets/_CS3/Scenes/Menu/MainMenu.unity",
                "Assets/_CS3/Scenes/Gameplay/CompetitiveMap.unity"
            };
            
            string buildPath = "Builds/CS3-V3/CS3.exe";
            
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = buildPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.AutoRunPlayer
            };
            
            BuildPipeline.BuildPlayer(options);
        }
    }
}

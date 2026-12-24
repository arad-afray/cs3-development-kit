using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;

namespace CS3.Editor
{
    public class CS3V3FinalBuild
    {
        [MenuItem("CS3/Build V3 Final (Complete)")]
        public static void BuildV3Final()
        {
            Debug.Log("=== CS3 V3 Final Build Started ===");
            
            // Build settings
            string buildPath = "Builds/CS3-V3-Final/CS3.exe";
            string[] scenes = {
                "Assets/_CS3/Scenes/Bootstrap/Bootstrap.unity",
                "Assets/_CS3/Scenes/Menu/MainMenu.unity",
                "Assets/_CS3/Scenes/Gameplay/CompetitiveMap.unity"
            };
            
            // Ensure directory exists
            string buildDir = Path.GetDirectoryName(buildPath);
            if (!Directory.Exists(buildDir))
            {
                Directory.CreateDirectory(buildDir);
            }
            
            // Build options
            BuildPlayerOptions buildOptions = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = buildPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            
            // Build
            Debug.Log("Starting build process...");
            BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
            
            // Check result
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"=== BUILD SUCCESS ===");
                Debug.Log($"Build location: {buildPath}");
                Debug.Log($"Build size: {(report.summary.totalSize / (1024f * 1024f)):F2} MB");
                Debug.Log($"Total errors: {report.summary.totalErrors}");
                Debug.Log($"Total warnings: {report.summary.totalWarnings}");
            }
            else
            {
                Debug.LogError($"=== BUILD FAILED ===");
                Debug.LogError($"Result: {report.summary.result}");
                Debug.LogError($"Total errors: {report.summary.totalErrors}");
                
                foreach (BuildStep step in report.steps)
                {
                    if (step.messages.Length > 0)
                    {
                        foreach (BuildStepMessage msg in step.messages)
                        {
                            Debug.LogError($"[{msg.type}] {msg.content}");
                        }
                    }
                }
            }
        }
        
        [MenuItem("CS3/Build and Run V3")]
        public static void BuildAndRunV3()
        {
            BuildV3Final();
            
            string buildPath = "Builds/CS3-V3-Final/CS3.exe";
            if (File.Exists(buildPath))
            {
                System.Diagnostics.Process.Start(buildPath);
                Debug.Log("Game launched successfully!");
            }
            else
            {
                Debug.LogError("Build file not found: " + buildPath);
            }
        }
    }
}

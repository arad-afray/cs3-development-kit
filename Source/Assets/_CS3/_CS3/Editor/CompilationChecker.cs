using UnityEngine;
using UnityEditor;
using System;

namespace CS3.Editor
{
    public static class CompilationChecker
    {
        [MenuItem("CS3/Check Compilation")]
        public static void CheckCompilation()
        {
            Debug.Log("=== CS3 Compilation Check ===");
            Debug.Log($"Unity Version: {Application.unityVersion}");
            Debug.Log($"Project Path: {Application.dataPath}");
            
            // Check for compilation errors
            #if UNITY_2019_3_OR_NEWER
            var errors = EditorUtility.scriptCompilationFailed;
            if (errors)
            {
                Debug.LogError("❌ Script compilation failed! Check Console for errors.");
            }
            else
            {
                Debug.Log("✅ All scripts compiled successfully!");
            }
            #else
            Debug.Log("✅ Compilation check complete");
            #endif
            
            Debug.Log("=== End of Check ===");
        }
        
        [MenuItem("CS3/Build and Run")]
        public static void BuildAndRunGame()
        {
            try
            {
                Debug.Log("=== Starting Build Process ===");
                
                // Set up build options
                var scenes = new[] {
                    "Assets/_CS3/Scenes/Bootstrap/Bootstrap.unity",
                    "Assets/_CS3/Scenes/Menu/MainMenu.unity",
                    "Assets/_CS3/Scenes/Gameplay/CompetitiveMap.unity"
                };
                
                var options = new BuildPlayerOptions
                {
                    scenes = scenes,
                    locationPathName = "Builds/CS3.exe",
                    target = BuildTarget.StandaloneWindows64,
                    options = BuildOptions.None
                };
                
                Debug.Log("Building player...");
                var report = BuildPipeline.BuildPlayer(options);
                
                if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
                {
                    Debug.Log($"✅ Build succeeded! Output: Builds/CS3.exe");
                    Debug.Log($"Build size: {report.summary.totalSize / (1024 * 1024)} MB");
                }
                else
                {
                    Debug.LogError($"❌ Build failed with {report.summary.totalErrors} errors");
                }
                
            }
            catch (Exception ex)
            {
                Debug.LogError($"Build error: {ex.Message}\n{ex.StackTrace}");
            }
        }
    }
}

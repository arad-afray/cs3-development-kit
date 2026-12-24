using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace CS3.Editor
{
    public class CS3PrototypeBuild
    {
        [MenuItem("CS3/Create Prototype Scene")]
        public static void Create()
        {
            string scenePath = "Assets/_CS3/Scenes/Testing/CS3Prototype.unity";
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            
            // Add basic elements
            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.tag = "Player";
            player.transform.position = Vector3.zero;
            
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(10, 1, 10);
            
            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log("Prototype scene created");
        }
        
        [MenuItem("CS3/Build Prototype")]
        public static void Build()
        {
            string[] scenes = new string[] { "Assets/_CS3/Scenes/Testing/CS3Prototype.unity" };
            string buildPath = "Builds/CS3Prototype/CS3.exe";
            
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = buildPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            
            BuildPipeline.BuildPlayer(options);
        }
    }
}
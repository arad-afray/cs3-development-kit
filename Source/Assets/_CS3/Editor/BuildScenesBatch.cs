using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

namespace CS3.Editor
{
    public static class BuildScenesBatch
    {
        // This method can be called from command line with -executeMethod
        public static void BuildAllScenesFromCommandLine()
        {
            Debug.Log("=== Building All Scenes from Command Line ===");
            
            try
            {
                // Build Main Menu Scene
                BuildMainMenuScene();
                
                // Build Competitive Map Scene
                BuildCompetitiveMapScene();
                
                // Build Bootstrap Scene
                BuildBootstrapScene();
                
                // Add scenes to build settings
                SetupBuildSettings();
                
                Debug.Log("=== All Scenes Built Successfully ===");
                
                // Exit Unity after successful build
                EditorApplication.Exit(0);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error building scenes: {e.Message}");
                Debug.LogError(e.StackTrace);
                EditorApplication.Exit(1);
            }
        }

        private static void BuildMainMenuScene()
        {
            Debug.Log("Building Main Menu Scene...");
            
            // Create new scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            
            // Create Main Camera
            var cameraGO = new GameObject("MainCamera");
            cameraGO.tag = "MainCamera";
            var camera = cameraGO.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.Skybox;
            camera.backgroundColor = new Color(0.1f, 0.1f, 0.15f);
            camera.transform.position = new Vector3(0, 2, -10);
            cameraGO.AddComponent<AudioListener>();
            
            // Create Directional Light
            var lightGO = new GameObject("DirectionalLight");
            var light = lightGO.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.95f, 0.9f);
            light.intensity = 1.0f;
            light.shadows = LightShadows.Soft;
            lightGO.transform.rotation = Quaternion.Euler(50, -30, 0);
            
            // Create Canvas for UI
            var canvasGO = new GameObject("UICanvas");
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = canvasGO.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasGO.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            
            // Add EventSystem
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            
            // Create Main Menu UI Manager
            var menuManagerGO = new GameObject("MainMenuManager");
            menuManagerGO.AddComponent<CS3.UI.MainMenu.MainMenuUI>();
            
            // Save scene
            string scenePath = "Assets/_CS3/Scenes/Menu/MainMenu.unity";
            Directory.CreateDirectory(Path.GetDirectoryName(scenePath));
            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log($"Main Menu Scene saved to: {scenePath}");
        }

        private static void BuildCompetitiveMapScene()
        {
            Debug.Log("Building Competitive Map Scene...");
            
            // Create new scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            
            // Create GameManager
            var gameManagerGO = new GameObject("GameManager");
            var gameManager = gameManagerGO.AddComponent<CS3.Core.GameManager>();
            gameManagerGO.AddComponent<CS3.Gameplay.Economy.EconomyManager>();
            
            // Create Player Controller
            var playerGO = CreatePlayerController();
            playerGO.transform.position = new Vector3(0, 1, -20);
            
            // Create Map Environment
            CreateMapEnvironment();
            
            // Create Spawn Points
            CreateSpawnPoints();
            
            // Create Bot Manager
            var botManagerGO = new GameObject("BotManager");
            botManagerGO.AddComponent<CS3.AI.Bots.BotAI>();
            
            // Create UI Canvas
            var canvasGO = new GameObject("GameCanvas");
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = canvasGO.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasGO.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            
            // Add HUD Manager
            var hudGO = new GameObject("HUDManager");
            hudGO.AddComponent<CS3.UI.HUD.HUDManager>();
            
            // Add EventSystem
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            
            // Save scene
            string scenePath = "Assets/_CS3/Scenes/Gameplay/CompetitiveMap.unity";
            Directory.CreateDirectory(Path.GetDirectoryName(scenePath));
            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log($"Competitive Map Scene saved to: {scenePath}");
        }

        private static GameObject CreatePlayerController()
        {
            var playerGO = new GameObject("PlayerController");
            playerGO.tag = "Player";
            playerGO.layer = LayerMask.NameToLayer("Default");
            
            // Add Character Controller
            var cc = playerGO.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.4f;
            cc.center = new Vector3(0, 0.9f, 0);
            cc.slopeLimit = 45f;
            cc.stepOffset = 0.3f;
            
            // Add Player Movement
            var movement = playerGO.AddComponent<CS3.Gameplay.Movement.PlayerMovement>();
            
            // Add Mouse Look
            var mouseLook = playerGO.AddComponent<CS3.Gameplay.Movement.MouseLook>();
            
            // Create Camera
            var cameraHolder = new GameObject("CameraHolder");
            cameraHolder.transform.SetParent(playerGO.transform);
            cameraHolder.transform.localPosition = new Vector3(0, 1.6f, 0);
            
            var cameraGO = new GameObject("PlayerCamera");
            cameraGO.transform.SetParent(cameraHolder.transform);
            cameraGO.transform.localPosition = Vector3.zero;
            cameraGO.transform.localRotation = Quaternion.identity;
            
            var camera = cameraGO.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.fieldOfView = 90f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 1000f;
            cameraGO.AddComponent<AudioListener>();
            
            // Add Weapon System
            var weaponSystem = playerGO.AddComponent<CS3.Gameplay.Combat.WeaponSystem>();
            
            // Add Health System
            var healthSystem = playerGO.AddComponent<CS3.Gameplay.Combat.HealthSystem>();
            
            return playerGO;
        }

        private static void CreateMapEnvironment()
        {
            var mapRoot = new GameObject("MapEnvironment");
            
            // Create Ground
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.SetParent(mapRoot.transform);
            ground.transform.localScale = new Vector3(10, 1, 10);
            ground.transform.position = Vector3.zero;
            
            // Add ground material
            var groundRenderer = ground.GetComponent<Renderer>();
            var groundMat = new Material(Shader.Find("Standard"));
            groundMat.color = new Color(0.8f, 0.7f, 0.5f);
            groundMat.SetFloat("_Glossiness", 0.1f);
            groundRenderer.material = groundMat;
            
            // Create Bombsite A
            CreateBombsite(mapRoot.transform, "BombsiteA", new Vector3(40, 0, 30));
            
            // Create Bombsite B
            CreateBombsite(mapRoot.transform, "BombsiteB", new Vector3(-40, 0, 30));
            
            // Create Mid Area
            CreateMidArea(mapRoot.transform);
            
            // Create T Spawn
            CreateSpawnArea(mapRoot.transform, "TSpawn", new Vector3(0, 0, -50));
            
            // Create CT Spawn
            CreateSpawnArea(mapRoot.transform, "CTSpawn", new Vector3(0, 0, 60));
            
            // Create Walls and Structures
            CreateStructures(mapRoot.transform);
            
            // Create Props
            CreateProps(mapRoot.transform);
        }

        private static void CreateBombsite(Transform parent, string name, Vector3 position)
        {
            var bombsite = new GameObject(name);
            bombsite.transform.SetParent(parent);
            bombsite.transform.position = position;
            
            // Create platform
            var platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
            platform.name = "Platform";
            platform.transform.SetParent(bombsite.transform);
            platform.transform.localPosition = Vector3.zero;
            platform.transform.localScale = new Vector3(15, 0.2f, 15);
            
            var renderer = platform.GetComponent<Renderer>();
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.9f, 0.8f, 0.6f);
            renderer.material = mat;
            
            // Add bombsite marker
            var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            marker.name = "BombsiteMarker";
            marker.transform.SetParent(bombsite.transform);
            marker.transform.localPosition = new Vector3(0, 0.5f, 0);
            marker.transform.localScale = new Vector3(3, 0.1f, 3);
            
            var markerRenderer = marker.GetComponent<Renderer>();
            var markerMat = new Material(Shader.Find("Standard"));
            markerMat.color = Color.red;
            markerRenderer.material = markerMat;
            
            // Remove collider from marker
            Object.DestroyImmediate(marker.GetComponent<Collider>());
        }

        private static void CreateMidArea(Transform parent)
        {
            var mid = new GameObject("MidArea");
            mid.transform.SetParent(parent);
            mid.transform.position = new Vector3(0, 0, 10);
            
            // Create mid corridor
            var corridor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            corridor.name = "MidCorridor";
            corridor.transform.SetParent(mid.transform);
            corridor.transform.localPosition = Vector3.zero;
            corridor.transform.localScale = new Vector3(8, 0.2f, 20);
            
            var renderer = corridor.GetComponent<Renderer>();
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.7f, 0.6f, 0.5f);
            renderer.material = mat;
            
            // Add walls on sides
            CreateWall(mid.transform, "MidWallLeft", new Vector3(-5, 2, 0), new Vector3(0.5f, 4, 20));
            CreateWall(mid.transform, "MidWallRight", new Vector3(5, 2, 0), new Vector3(0.5f, 4, 20));
        }

        private static void CreateSpawnArea(Transform parent, string name, Vector3 position)
        {
            var spawnArea = new GameObject(name);
            spawnArea.transform.SetParent(parent);
            spawnArea.transform.position = position;
            
            // Create spawn platform
            var platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
            platform.name = "Platform";
            platform.transform.SetParent(spawnArea.transform);
            platform.transform.localPosition = Vector3.zero;
            platform.transform.localScale = new Vector3(20, 0.2f, 15);
            
            var renderer = platform.GetComponent<Renderer>();
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.7f, 0.6f, 0.5f);
            renderer.material = mat;
        }

        private static void CreateWall(Transform parent, string name, Vector3 position, Vector3 scale)
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.SetParent(parent);
            wall.transform.localPosition = position;
            wall.transform.localScale = scale;
            
            var renderer = wall.GetComponent<Renderer>();
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.6f, 0.55f, 0.5f);
            mat.SetFloat("_Glossiness", 0.2f);
            renderer.material = mat;
        }

        private static void CreateStructures(Transform parent)
        {
            var structures = new GameObject("Structures");
            structures.transform.SetParent(parent);
            
            // Create buildings
            CreateBuilding(structures.transform, "BuildingA1", new Vector3(35, 3, 40), new Vector3(10, 6, 10));
            CreateBuilding(structures.transform, "BuildingA2", new Vector3(45, 3, 40), new Vector3(10, 6, 10));
            CreateBuilding(structures.transform, "BuildingB1", new Vector3(-35, 3, 40), new Vector3(10, 6, 10));
            CreateBuilding(structures.transform, "BuildingB2", new Vector3(-45, 3, 40), new Vector3(10, 6, 10));
            
            // Create walls and barriers
            CreateWall(structures.transform, "Wall1", new Vector3(20, 2, 15), new Vector3(10, 4, 0.5f));
            CreateWall(structures.transform, "Wall2", new Vector3(-20, 2, 15), new Vector3(10, 4, 0.5f));
            CreateWall(structures.transform, "Wall3", new Vector3(0, 2, 25), new Vector3(15, 4, 0.5f));
        }

        private static void CreateBuilding(Transform parent, string name, Vector3 position, Vector3 size)
        {
            var building = new GameObject(name);
            building.transform.SetParent(parent);
            building.transform.position = position;
            
            // Main structure
            var structure = GameObject.CreatePrimitive(PrimitiveType.Cube);
            structure.name = "Structure";
            structure.transform.SetParent(building.transform);
            structure.transform.localPosition = Vector3.zero;
            structure.transform.localScale = size;
            
            var renderer = structure.GetComponent<Renderer>();
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.7f, 0.65f, 0.6f);
            mat.SetFloat("_Glossiness", 0.3f);
            renderer.material = mat;
        }

        private static void CreateProps(Transform parent)
        {
            var props = new GameObject("Props");
            props.transform.SetParent(parent);
            
            // Create crates
            CreateCrate(props.transform, new Vector3(10, 0.5f, 5));
            CreateCrate(props.transform, new Vector3(12, 0.5f, 5));
            CreateCrate(props.transform, new Vector3(11, 1.5f, 5));
            
            CreateCrate(props.transform, new Vector3(-10, 0.5f, 5));
            CreateCrate(props.transform, new Vector3(-12, 0.5f, 5));
            
            // Create barrels
            CreateBarrel(props.transform, new Vector3(25, 0.6f, 20));
            CreateBarrel(props.transform, new Vector3(26, 0.6f, 20));
            CreateBarrel(props.transform, new Vector3(-25, 0.6f, 20));
        }

        private static void CreateCrate(Transform parent, Vector3 position)
        {
            var crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crate.name = "Crate";
            crate.transform.SetParent(parent);
            crate.transform.position = position;
            crate.transform.localScale = new Vector3(1, 1, 1);
            
            var renderer = crate.GetComponent<Renderer>();
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.6f, 0.5f, 0.3f);
            mat.SetFloat("_Glossiness", 0.2f);
            renderer.material = mat;
        }

        private static void CreateBarrel(Transform parent, Vector3 position)
        {
            var barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            barrel.name = "Barrel";
            barrel.transform.SetParent(parent);
            barrel.transform.position = position;
            barrel.transform.localScale = new Vector3(0.8f, 1.2f, 0.8f);
            
            var renderer = barrel.GetComponent<Renderer>();
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.3f, 0.5f, 0.3f);
            mat.SetFloat("_Glossiness", 0.4f);
            renderer.material = mat;
        }

        private static void CreateSpawnPoints()
        {
            // T Spawn Points
            CreateSpawnPoint("TSpawn1", new Vector3(-5, 0.1f, -50), Quaternion.identity);
            CreateSpawnPoint("TSpawn2", new Vector3(0, 0.1f, -50), Quaternion.identity);
            CreateSpawnPoint("TSpawn3", new Vector3(5, 0.1f, -50), Quaternion.identity);
            CreateSpawnPoint("TSpawn4", new Vector3(-3, 0.1f, -48), Quaternion.identity);
            CreateSpawnPoint("TSpawn5", new Vector3(3, 0.1f, -48), Quaternion.identity);
            
            // CT Spawn Points
            CreateSpawnPoint("CTSpawn1", new Vector3(-5, 0.1f, 60), Quaternion.Euler(0, 180, 0));
            CreateSpawnPoint("CTSpawn2", new Vector3(0, 0.1f, 60), Quaternion.Euler(0, 180, 0));
            CreateSpawnPoint("CTSpawn3", new Vector3(5, 0.1f, 60), Quaternion.Euler(0, 180, 0));
            CreateSpawnPoint("CTSpawn4", new Vector3(-3, 0.1f, 58), Quaternion.Euler(0, 180, 0));
            CreateSpawnPoint("CTSpawn5", new Vector3(3, 0.1f, 58), Quaternion.Euler(0, 180, 0));
        }

        private static void CreateSpawnPoint(string name, Vector3 position, Quaternion rotation)
        {
            var spawnPoint = new GameObject(name);
            spawnPoint.transform.position = position;
            spawnPoint.transform.rotation = rotation;
            
            var sp = spawnPoint.AddComponent<CS3.Gameplay.SpawnPoint>();
            sp.team = name.StartsWith("T") ? CS3.Core.Team.Terrorist : CS3.Core.Team.CounterTerrorist;
        }

        private static void BuildBootstrapScene()
        {
            Debug.Log("Building Bootstrap Scene...");
            
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            
            // Create Bootstrap Manager
            var bootstrapGO = new GameObject("GameBootstrap");
            bootstrapGO.AddComponent<CS3.Core.GameBootstrap>();
            
            // Save scene
            string scenePath = "Assets/_CS3/Scenes/Bootstrap/Bootstrap.unity";
            Directory.CreateDirectory(Path.GetDirectoryName(scenePath));
            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log($"Bootstrap Scene saved to: {scenePath}");
        }

        private static void SetupBuildSettings()
        {
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>();
            
            scenes.Add(new EditorBuildSettingsScene("Assets/_CS3/Scenes/Bootstrap/Bootstrap.unity", true));
            scenes.Add(new EditorBuildSettingsScene("Assets/_CS3/Scenes/Menu/MainMenu.unity", true));
            scenes.Add(new EditorBuildSettingsScene("Assets/_CS3/Scenes/Gameplay/CompetitiveMap.unity", true));
            
            EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log("Build settings updated");
        }
    }
}

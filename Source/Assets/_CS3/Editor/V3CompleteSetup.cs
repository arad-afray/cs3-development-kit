using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.IO;

namespace CS3.Editor
{
    public class V3CompleteSetup : EditorWindow
    {
        [MenuItem("CS3/V3 - Complete Setup")]
        public static void SetupAllScenes()
        {
            Debug.Log("=== CS3 V3 Complete Setup Started ===");
            
            try
            {
                // Build Main Menu
                BuildMainMenu();
                
                // Build Competitive Map
                BuildCompetitiveMap();
                
                // Build Bootstrap
                BuildBootstrap();
                
                Debug.Log("=== All scenes built successfully! ===");
                EditorUtility.DisplayDialog("CS3 V3", "All scenes built successfully!", "OK");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error during setup: {e.Message}\n{e.StackTrace}");
                EditorUtility.DisplayDialog("Error", $"Setup failed: {e.Message}", "OK");
            }
        }
        
        [MenuItem("CS3/V3 - Build Main Menu Only")]
        public static void BuildMainMenu()
        {
            Debug.Log("Building Main Menu Scene...");
            
            var scenePath = "Assets/_CS3/Scenes/Menu/MainMenu.unity";
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            
            // Clear existing UI
            var existingCanvas = GameObject.Find("MainCanvas");
            if (existingCanvas != null) DestroyImmediate(existingCanvas);
            
            // Create professional UI
            CreateProfessionalMainMenu();
            
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Main Menu scene built successfully");
        }
        
        [MenuItem("CS3/V3 - Build Map Only")]
        public static void BuildCompetitiveMap()
        {
            Debug.Log("Building Competitive Map Scene...");
            
            var scenePath = "Assets/_CS3/Scenes/Gameplay/CompetitiveMap.unity";
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            
            // Clear existing map
            var existingMap = GameObject.Find("MapGeometry");
            if (existingMap != null) DestroyImmediate(existingMap);
            
            // Create enhanced map
            CreateEnhancedMap();
            
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Competitive Map scene built successfully");
        }
        
        [MenuItem("CS3/V3 - Build Bootstrap Only")]
        public static void BuildBootstrap()
        {
            Debug.Log("Building Bootstrap Scene...");
            
            var scenePath = "Assets/_CS3/Scenes/Bootstrap/Bootstrap.unity";
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            
            // Ensure GameBootstrap exists
            var bootstrap = Object.FindObjectOfType<CS3.Core.GameBootstrap>();
            if (bootstrap == null)
            {
                var bootstrapObj = new GameObject("GameBootstrap");
                bootstrapObj.AddComponent<CS3.Core.GameBootstrap>();
            }
            
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Bootstrap scene built successfully");
        }
        
        private static void CreateProfessionalMainMenu()
        {
            // Create Canvas
            var canvasObj = new GameObject("MainCanvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            
            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            
            canvasObj.AddComponent<GraphicRaycaster>();
            
            // Create background gradient
            CreateBackgroundGradient(canvasObj.transform);
            
            // Create main panel
            var mainPanel = CreatePanel("MainPanel", canvasObj.transform);
            
            // Create title
            CreateTitle(mainPanel.transform);
            
            // Create menu buttons
            CreateMenuButtons(mainPanel.transform);
            
            // Create version info
            CreateVersionInfo(mainPanel.transform);
            
            // Add MainMenuUI component
            canvasObj.AddComponent<CS3.UI.MainMenu.MainMenuUI>();
            
            Debug.Log("Professional Main Menu created");
        }
        
        private static void CreateBackgroundGradient(Transform parent)
        {
            var bgObj = new GameObject("Background");
            bgObj.transform.SetParent(parent);
            var bgRect = bgObj.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
            
            var bgImage = bgObj.AddComponent<Image>();
            bgImage.color = new Color(0.05f, 0.08f, 0.12f);
            
            // Add gradient overlay
            var gradientObj = new GameObject("GradientOverlay");
            gradientObj.transform.SetParent(bgObj.transform);
            var gradRect = gradientObj.AddComponent<RectTransform>();
            gradRect.anchorMin = Vector2.zero;
            gradRect.anchorMax = Vector2.one;
            gradRect.sizeDelta = Vector2.zero;
            
            var gradImage = gradientObj.AddComponent<Image>();
            gradImage.color = new Color(0f, 0f, 0f, 0.3f);
        }
        
        private static GameObject CreatePanel(string name, Transform parent)
        {
            var panelObj = new GameObject(name);
            panelObj.transform.SetParent(parent);
            var panelRect = panelObj.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.1f, 0.1f);
            panelRect.anchorMax = new Vector2(0.9f, 0.9f);
            panelRect.sizeDelta = Vector2.zero;
            
            var panelImage = panelObj.AddComponent<Image>();
            panelImage.color = new Color(0.1f, 0.15f, 0.2f, 0.95f);
            
            return panelObj;
        }
        
        private static void CreateTitle(Transform parent)
        {
            var titleObj = new GameObject("Title");
            titleObj.transform.SetParent(parent);
            var titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.5f, 1);
            titleRect.anchorMax = new Vector2(0.5f, 1);
            titleRect.anchoredPosition = new Vector2(0, -100);
            titleRect.sizeDelta = new Vector2(800, 150);
            
            var titleText = titleObj.AddComponent<TextMeshProUGUI>();
            titleText.text = "CS3";
            titleText.fontSize = 120;
            titleText.color = new Color(1f, 0.6f, 0.2f);
            titleText.alignment = TextAlignmentOptions.Center;
            titleText.fontStyle = FontStyles.Bold;
            titleText.enableAutoSizing = true;
            titleText.fontSizeMin = 80;
            titleText.fontSizeMax = 120;
            
            // Add subtitle
            var subtitleObj = new GameObject("Subtitle");
            subtitleObj.transform.SetParent(parent);
            var subRect = subtitleObj.AddComponent<RectTransform>();
            subRect.anchorMin = new Vector2(0.5f, 1);
            subRect.anchorMax = new Vector2(0.5f, 1);
            subRect.anchoredPosition = new Vector2(0, -220);
            subRect.sizeDelta = new Vector2(600, 60);
            
            var subtitleText = subtitleObj.AddComponent<TextMeshProUGUI>();
            subtitleText.text = "COMPETITIVE TACTICAL SHOOTER";
            subtitleText.fontSize = 36;
            subtitleText.color = new Color(0.8f, 0.8f, 0.8f);
            subtitleText.alignment = TextAlignmentOptions.Center;
            subtitleText.fontStyle = FontStyles.UpperCase;
        }
        
        private static void CreateMenuButtons(Transform parent)
        {
            float startY = -50f;
            float spacing = 80f;
            
            // Play button
            CreateButton("PlayButton", "PLAY NOW", parent, startY, new Color(1f, 0.6f, 0.2f), 32, true);
            
            // Offline button
            CreateButton("OfflineButton", "OFFLINE MATCH", parent, startY - spacing, new Color(0.3f, 0.5f, 0.7f), 28);
            
            // Settings button
            CreateButton("SettingsButton", "SETTINGS", parent, startY - spacing * 2, new Color(0.3f, 0.5f, 0.7f), 28);
            
            // Quit button
            CreateButton("QuitButton", "EXIT GAME", parent, startY - spacing * 3, new Color(0.5f, 0.3f, 0.3f), 28);
        }
        
        private static void CreateButton(string name, string text, Transform parent, float yPos, Color color, int fontSize, bool isPrimary = false)
        {
            var btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent);
            var btnRect = btnObj.AddComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.5f, 0.5f);
            btnRect.anchorMax = new Vector2(0.5f, 0.5f);
            btnRect.anchoredPosition = new Vector2(0, yPos);
            btnRect.sizeDelta = new Vector2(isPrimary ? 400 : 300, isPrimary ? 80 : 60);
            
            var btnImage = btnObj.AddComponent<Image>();
            btnImage.color = color;
            
            var button = btnObj.AddComponent<Button>();
            
            // Add text
            var textObj = new GameObject("Text");
            textObj.transform.SetParent(btnObj.transform);
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            
            var tmpText = textObj.AddComponent<TextMeshProUGUI>();
            tmpText.text = text;
            tmpText.fontSize = fontSize;
            tmpText.color = Color.white;
            tmpText.alignment = TextAlignmentOptions.Center;
            tmpText.fontStyle = FontStyles.Bold;
        }
        
        private static void CreateVersionInfo(Transform parent)
        {
            var versionObj = new GameObject("VersionInfo");
            versionObj.transform.SetParent(parent);
            var versionRect = versionObj.AddComponent<RectTransform>();
            versionRect.anchorMin = new Vector2(0.5f, 0);
            versionRect.anchorMax = new Vector2(0.5f, 0);
            versionRect.anchoredPosition = new Vector2(0, 50);
            versionRect.sizeDelta = new Vector2(400, 40);
            
            var versionText = versionObj.AddComponent<TextMeshProUGUI>();
            versionText.text = "V3.0.0 | Build 2026.12.24";
            versionText.fontSize = 20;
            versionText.color = new Color(0.6f, 0.6f, 0.6f);
            versionText.alignment = TextAlignmentOptions.Center;
        }
        
        private static void CreateEnhancedMap()
        {
            var mapRoot = new GameObject("MapGeometry");
            
            // Create materials
            var sandMat = CreateMaterial("Sand", new Color(0.85f, 0.75f, 0.55f), 0f, 0.1f);
            var stoneMat = CreateMaterial("Stone", new Color(0.7f, 0.65f, 0.55f), 0.1f, 0.2f);
            var concreteMat = CreateMaterial("Concrete", new Color(0.6f, 0.58f, 0.52f), 0f, 0.15f);
            var darkMat = CreateMaterial("Dark", new Color(0.3f, 0.28f, 0.25f), 0.2f, 0.3f);
            
            // Create ground
            CreateArea(mapRoot.transform, "Ground", new Vector3(0, 0, 0), new Vector3(200, 0.1f, 200), sandMat);
            
            // Create walls (boundaries)
            CreateWall(mapRoot.transform, "Wall_North", new Vector3(0, 5, 100), new Vector3(200, 10, 1), stoneMat);
            CreateWall(mapRoot.transform, "Wall_South", new Vector3(0, 5, -100), new Vector3(200, 10, 1), stoneMat);
            CreateWall(mapRoot.transform, "Wall_East", new Vector3(100, 5, 0), new Vector3(1, 10, 200), stoneMat);
            CreateWall(mapRoot.transform, "Wall_West", new Vector3(-100, 5, 0), new Vector3(1, 10, 200), stoneMat);
            
            // Create bombsites
            CreateBombsite(mapRoot.transform, "BombsiteA", new Vector3(30, 0, -30));
            CreateBombsite(mapRoot.transform, "BombsiteB", new Vector3(-30, 0, 30));
            
            // Create spawn points
            CreateSpawnPoint(mapRoot.transform, "TSpawn1", new Vector3(-40, 0.5f, -40), CS3.Core.Team.Terrorist);
            CreateSpawnPoint(mapRoot.transform, "TSpawn2", new Vector3(-38, 0.5f, -40), CS3.Core.Team.Terrorist);
            CreateSpawnPoint(mapRoot.transform, "TSpawn3", new Vector3(-42, 0.5f, -40), CS3.Core.Team.Terrorist);
            CreateSpawnPoint(mapRoot.transform, "CTSpawn1", new Vector3(40, 0.5f, 40), CS3.Core.Team.CounterTerrorist);
            CreateSpawnPoint(mapRoot.transform, "CTSpawn2", new Vector3(38, 0.5f, 40), CS3.Core.Team.CounterTerrorist);
            CreateSpawnPoint(mapRoot.transform, "CTSpawn3", new Vector3(42, 0.5f, 40), CS3.Core.Team.CounterTerrorist);
            
            // Create cover objects
            for (int i = 0; i < 20; i++)
            {
                float x = Random.Range(-80f, 80f);
                float z = Random.Range(-80f, 80f);
                CreateCoverObject(mapRoot.transform, $"CoverBox_{i}", new Vector3(x, 0.75f, z), 
                    new Vector3(Random.Range(1.5f, 3f), Random.Range(1f, 2f), Random.Range(1.5f, 3f)), darkMat);
            }
            
            // Create buildings
            CreateBuilding(mapRoot.transform, "Building1", new Vector3(20, 3, -50), new Vector3(15, 6, 15), stoneMat);
            CreateBuilding(mapRoot.transform, "Building2", new Vector3(-20, 3, 50), new Vector3(15, 6, 15), stoneMat);
            CreateBuilding(mapRoot.transform, "Building3", new Vector3(50, 3, 20), new Vector3(10, 8, 10), stoneMat);
            CreateBuilding(mapRoot.transform, "Building4", new Vector3(-50, 3, -20), new Vector3(10, 8, 10), stoneMat);
            
            // Mark all as static
            foreach (Transform child in mapRoot.transform)
            {
                MarkStaticRecursive(child.gameObject);
            }
            
            Debug.Log("Enhanced map created");
        }
        
        private static Material CreateMaterial(string name, Color color, float metallic, float smoothness)
        {
            var mat = new Material(Shader.Find("Standard"));
            mat.name = name;
            mat.color = color;
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Glossiness", smoothness);
            return mat;
        }
        
        private static void CreateArea(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            var area = GameObject.CreatePrimitive(PrimitiveType.Cube);
            area.name = name;
            area.transform.SetParent(parent);
            area.transform.position = position;
            area.transform.localScale = scale;
            area.GetComponent<Renderer>().material = material;
            area.isStatic = true;
        }
        
        private static void CreateWall(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.SetParent(parent);
            wall.transform.position = position;
            wall.transform.localScale = scale;
            wall.GetComponent<Renderer>().material = material;
            wall.isStatic = true;
        }
        
        private static void CreateBombsite(Transform parent, string name, Vector3 position)
        {
            var bombsite = new GameObject(name);
            bombsite.transform.SetParent(parent);
            bombsite.transform.position = position;
            
            var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            marker.name = "Marker";
            marker.transform.SetParent(bombsite.transform);
            marker.transform.localPosition = Vector3.zero;
            marker.transform.localScale = new Vector3(4, 0.05f, 4);
            
            var markerMat = new Material(Shader.Find("Standard"));
            markerMat.color = new Color(1, 0.3f, 0.3f, 0.5f);
            marker.GetComponent<Renderer>().material = markerMat;
            Object.DestroyImmediate(marker.GetComponent<Collider>());
            marker.isStatic = true;
        }
        
        private static void CreateSpawnPoint(Transform parent, string name, Vector3 position, CS3.Core.Team team)
        {
            var spawnObj = new GameObject(name);
            spawnObj.transform.SetParent(parent);
            spawnObj.transform.position = position;
            
            var spawn = spawnObj.AddComponent<CS3.Gameplay.SpawnPoint>();
            spawn.team = team;
        }
        
        private static void CreateCoverObject(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            var cover = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cover.name = name;
            cover.transform.SetParent(parent);
            cover.transform.position = position;
            cover.transform.localScale = scale;
            cover.GetComponent<Renderer>().material = material;
            cover.isStatic = true;
        }
        
        private static void CreateBuilding(Transform parent, string name, Vector3 position, Vector3 size, Material material)
        {
            var building = new GameObject(name);
            building.transform.SetParent(parent);
            building.transform.position = position;
            
            var main = GameObject.CreatePrimitive(PrimitiveType.Cube);
            main.name = "Structure";
            main.transform.SetParent(building.transform);
            main.transform.localPosition = Vector3.zero;
            main.transform.localScale = size;
            main.GetComponent<Renderer>().material = material;
            main.isStatic = true;
            
            // Add windows
            int windowCount = (int)(size.x / 3);
            for (int i = 0; i < windowCount; i++)
            {
                var window = GameObject.CreatePrimitive(PrimitiveType.Cube);
                window.name = $"Window_{i}";
                window.transform.SetParent(building.transform);
                window.transform.localPosition = new Vector3(-size.x/2 + (i+1) * size.x/(windowCount+1), 0, -size.z/2 - 0.01f);
                window.transform.localScale = new Vector3(1.5f, 1f, 0.1f);
                
                var winMat = new Material(Shader.Find("Standard"));
                winMat.color = new Color(0.2f, 0.3f, 0.4f);
                winMat.SetFloat("_Metallic", 0.3f);
                winMat.SetFloat("_Glossiness", 0.8f);
                window.GetComponent<Renderer>().material = winMat;
                Object.DestroyImmediate(window.GetComponent<Collider>());
                window.isStatic = true;
            }
        }
        
        private static void MarkStaticRecursive(GameObject obj)
        {
            obj.isStatic = true;
            foreach (Transform child in obj.transform)
            {
                MarkStaticRecursive(child.gameObject);
            }
        }
    }
}

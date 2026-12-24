using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.IO;
using CS3.Core;

namespace CS3.Editor
{
    public class V3SceneSetup : EditorWindow
    {
        [MenuItem("CS3/V3 - Setup All Scenes")]
        public static void SetupAllScenes()
        {
            Debug.Log("=== CS3 V3 Scene Setup Started ===");
            
            SetupMainMenu();
            SetupCompetitiveMap();
            SetupBootstrap();
            
            Debug.Log("=== CS3 V3 Scene Setup Complete ===");
            EditorUtility.DisplayDialog("CS3 V3", "Scene setup complete!", "OK");
        }
        
        [MenuItem("CS3/V3 - Setup Main Menu Only")]
        public static void SetupMainMenu()
        {
            string scenePath = "Assets/_CS3/Scenes/Menu/MainMenu.unity";
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            
            // Create professional UI
            CreateProfessionalMainMenu();
            
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Main Menu scene updated");
        }
        
        [MenuItem("CS3/V3 - Setup Competitive Map Only")]
        public static void SetupCompetitiveMap()
        {
            string scenePath = "Assets/_CS3/Scenes/Gameplay/CompetitiveMap.unity";
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            
            CreateImprovedMap();
            
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Competitive Map scene updated");
        }
        
        [MenuItem("CS3/V3 - Setup Bootstrap Only")]
        public static void SetupBootstrap()
        {
            string scenePath = "Assets/_CS3/Scenes/Bootstrap/Bootstrap.unity";
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            
            SetupBootstrapScene();
            
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Bootstrap scene updated");
        }
        
        static void CreateProfessionalMainMenu()
        {
            // Clear existing UI
            var existingCanvas = GameObject.Find("MainCanvas");
            if (existingCanvas != null) DestroyImmediate(existingCanvas);
            
            var existingCamera = GameObject.Find("UICamera");
            if (existingCamera != null) DestroyImmediate(existingCamera);
            
            // Create camera
            var cameraObj = new GameObject("UICamera");
            var camera = cameraObj.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.Skybox;
            camera.cullingMask = ~0;
            cameraObj.AddComponent<AudioListener>();
            
            // Create background environment
            CreateMenuEnvironment();
            
            // Create main canvas
            var canvasObj = new GameObject("MainCanvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            
            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            
            canvasObj.AddComponent<GraphicRaycaster>();
            
            // Create EventSystem if not exists
            if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
            
            // Create UI panels
            CreateMainMenuPanels(canvasObj.transform);
            
            // Add MainMenuUI script
            var manager = canvasObj.AddComponent<CS3.UI.MainMenu.MainMenuUI>();
            
            Debug.Log("Professional Main Menu created");
        }
        
        static void CreateMenuEnvironment()
        {
            var envRoot = new GameObject("MenuEnvironment");
            
            // Directional light
            var lightObj = new GameObject("Directional Light");
            lightObj.transform.parent = envRoot.transform;
            var light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.95f, 0.85f);
            light.intensity = 1.2f;
            light.shadows = LightShadows.Soft;
            lightObj.transform.rotation = Quaternion.Euler(50, -30, 0);
            
            // Ground plane with texture
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.parent = envRoot.transform;
            ground.transform.localScale = new Vector3(10, 1, 10);
            ground.transform.position = new Vector3(0, -2, 5);
            
            var groundRenderer = ground.GetComponent<Renderer>();
            var groundMat = new Material(Shader.Find("Standard"));
            groundMat.color = new Color(0.3f, 0.25f, 0.2f);
            groundMat.SetFloat("_Metallic", 0f);
            groundMat.SetFloat("_Glossiness", 0.1f);
            groundRenderer.material = groundMat;
            
            // Background buildings
            CreateBuilding(envRoot.transform, new Vector3(-8, 0, 15), new Vector3(4, 8, 4), new Color(0.5f, 0.45f, 0.4f));
            CreateBuilding(envRoot.transform, new Vector3(8, 0, 18), new Vector3(5, 10, 5), new Color(0.55f, 0.5f, 0.45f));
            CreateBuilding(envRoot.transform, new Vector3(0, 0, 20), new Vector3(6, 6, 4), new Color(0.45f, 0.4f, 0.35f));
            CreateBuilding(envRoot.transform, new Vector3(-12, 0, 22), new Vector3(3, 12, 3), new Color(0.6f, 0.55f, 0.5f));
            CreateBuilding(envRoot.transform, new Vector3(14, 0, 16), new Vector3(4, 7, 4), new Color(0.5f, 0.48f, 0.42f));
            
            // Character showcase platform
            var platform = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            platform.name = "ShowcasePlatform";
            platform.transform.parent = envRoot.transform;
            platform.transform.position = new Vector3(5, -1.5f, 3);
            platform.transform.localScale = new Vector3(2, 0.1f, 2);
            
            var platRenderer = platform.GetComponent<Renderer>();
            var platMat = new Material(Shader.Find("Standard"));
            platMat.color = new Color(0.2f, 0.2f, 0.25f);
            platMat.SetFloat("_Metallic", 0.8f);
            platMat.SetFloat("_Glossiness", 0.6f);
            platRenderer.material = platMat;
            
            // Create showcase character
            CreateShowcaseCharacter(envRoot.transform);
        }
        
        static void CreateBuilding(Transform parent, Vector3 position, Vector3 size, Color color)
        {
            var building = GameObject.CreatePrimitive(PrimitiveType.Cube);
            building.name = "Building";
            building.transform.parent = parent;
            building.transform.position = position + new Vector3(0, size.y / 2, 0);
            building.transform.localScale = size;
            
            var renderer = building.GetComponent<Renderer>();
            var mat = new Material(Shader.Find("Standard"));
            mat.color = color;
            mat.SetFloat("_Metallic", 0.1f);
            mat.SetFloat("_Glossiness", 0.2f);
            renderer.material = mat;
            
            // Add windows
            int windowRows = (int)(size.y / 2);
            int windowCols = (int)(size.x / 1.5f);
            
            for (int row = 0; row < windowRows; row++)
            {
                for (int col = 0; col < windowCols; col++)
                {
                    var window = GameObject.CreatePrimitive(PrimitiveType.Quad);
                    window.name = "Window";
                    window.transform.parent = building.transform;
                    
                    float x = (col - windowCols / 2f + 0.5f) * 1.5f / size.x;
                    float y = (row - windowRows / 2f + 0.5f) * 2f / size.y;
                    
                    window.transform.localPosition = new Vector3(x, y, -0.51f);
                    window.transform.localScale = new Vector3(0.8f / size.x, 1.2f / size.y, 1);
                    
                    var winRenderer = window.GetComponent<Renderer>();
                    var winMat = new Material(Shader.Find("Standard"));
                    winMat.color = new Color(0.9f, 0.85f, 0.6f);
                    winMat.SetFloat("_Metallic", 0f);
                    winMat.SetFloat("_Glossiness", 0.8f);
                    winMat.EnableKeyword("_EMISSION");
                    winMat.SetColor("_EmissionColor", new Color(0.5f, 0.45f, 0.3f));
                    winRenderer.material = winMat;
                    
                    // Remove collider from window
                    var collider = window.GetComponent<Collider>();
                    if (collider != null) DestroyImmediate(collider);
                }
            }
            
            // Remove collider from building for menu
            var buildCollider = building.GetComponent<Collider>();
            if (buildCollider != null) DestroyImmediate(buildCollider);
        }
        
        static void CreateShowcaseCharacter(Transform parent)
        {
            var character = new GameObject("ShowcaseCharacter");
            character.transform.parent = parent;
            character.transform.position = new Vector3(5, 0, 3);
            
            // Body
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.transform.parent = character.transform;
            body.transform.localPosition = new Vector3(0, 1, 0);
            body.transform.localScale = new Vector3(0.6f, 1, 0.4f);
            
            var bodyRenderer = body.GetComponent<Renderer>();
            var bodyMat = new Material(Shader.Find("Standard"));
            bodyMat.color = new Color(0.25f, 0.3f, 0.2f); // Military green
            bodyMat.SetFloat("_Metallic", 0.1f);
            bodyMat.SetFloat("_Glossiness", 0.3f);
            bodyRenderer.material = bodyMat;
            
            // Head
            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            head.transform.parent = character.transform;
            head.transform.localPosition = new Vector3(0, 1.8f, 0);
            head.transform.localScale = new Vector3(0.35f, 0.4f, 0.35f);
            
            var headRenderer = head.GetComponent<Renderer>();
            var headMat = new Material(Shader.Find("Standard"));
            headMat.color = new Color(0.8f, 0.7f, 0.6f);
            headRenderer.material = headMat;
            
            // Helmet
            var helmet = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            helmet.name = "Helmet";
            helmet.transform.parent = character.transform;
            helmet.transform.localPosition = new Vector3(0, 1.95f, 0);
            helmet.transform.localScale = new Vector3(0.4f, 0.3f, 0.4f);
            
            var helmetRenderer = helmet.GetComponent<Renderer>();
            var helmetMat = new Material(Shader.Find("Standard"));
            helmetMat.color = new Color(0.2f, 0.25f, 0.2f);
            helmetMat.SetFloat("_Metallic", 0.3f);
            helmetMat.SetFloat("_Glossiness", 0.4f);
            helmetRenderer.material = helmetMat;
            
            // Vest
            var vest = GameObject.CreatePrimitive(PrimitiveType.Cube);
            vest.name = "Vest";
            vest.transform.parent = character.transform;
            vest.transform.localPosition = new Vector3(0, 1.2f, 0.05f);
            vest.transform.localScale = new Vector3(0.5f, 0.6f, 0.3f);
            
            var vestRenderer = vest.GetComponent<Renderer>();
            var vestMat = new Material(Shader.Find("Standard"));
            vestMat.color = new Color(0.3f, 0.35f, 0.25f);
            vestMat.SetFloat("_Metallic", 0.2f);
            vestMat.SetFloat("_Glossiness", 0.2f);
            vestRenderer.material = vestMat;
            
            // Arms
            for (int side = -1; side <= 1; side += 2)
            {
                var arm = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                arm.name = side == -1 ? "LeftArm" : "RightArm";
                arm.transform.parent = character.transform;
                arm.transform.localPosition = new Vector3(side * 0.4f, 1.1f, 0);
                arm.transform.localScale = new Vector3(0.15f, 0.5f, 0.15f);
                arm.transform.localRotation = Quaternion.Euler(0, 0, side * 10);
                
                var armRenderer = arm.GetComponent<Renderer>();
                armRenderer.material = bodyMat;
            }
            
            // Legs
            for (int side = -1; side <= 1; side += 2)
            {
                var leg = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                leg.name = side == -1 ? "LeftLeg" : "RightLeg";
                leg.transform.parent = character.transform;
                leg.transform.localPosition = new Vector3(side * 0.15f, 0.3f, 0);
                leg.transform.localScale = new Vector3(0.18f, 0.5f, 0.18f);
                
                var legRenderer = leg.GetComponent<Renderer>();
                legRenderer.material = bodyMat;
            }
            
            // Weapon
            CreateWeaponModel(character.transform, new Vector3(0.3f, 1f, 0.3f));
            
            // Add idle animation script
            character.AddComponent<CharacterIdleAnimation>();
            
            // Remove colliders from character parts
            foreach (var col in character.GetComponentsInChildren<Collider>())
            {
                DestroyImmediate(col);
            }
        }
        
        static void CreateWeaponModel(Transform parent, Vector3 localPosition)
        {
            var weapon = new GameObject("Weapon");
            weapon.transform.parent = parent;
            weapon.transform.localPosition = localPosition;
            weapon.transform.localRotation = Quaternion.Euler(-10, 0, 0);
            
            // Gun body
            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "GunBody";
            body.transform.parent = weapon.transform;
            body.transform.localPosition = Vector3.zero;
            body.transform.localScale = new Vector3(0.08f, 0.12f, 0.6f);
            
            var bodyRenderer = body.GetComponent<Renderer>();
            var bodyMat = new Material(Shader.Find("Standard"));
            bodyMat.color = new Color(0.15f, 0.15f, 0.15f);
            bodyMat.SetFloat("_Metallic", 0.8f);
            bodyMat.SetFloat("_Glossiness", 0.6f);
            bodyRenderer.material = bodyMat;
            
            // Barrel
            var barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            barrel.name = "Barrel";
            barrel.transform.parent = weapon.transform;
            barrel.transform.localPosition = new Vector3(0, 0.02f, 0.35f);
            barrel.transform.localRotation = Quaternion.Euler(90, 0, 0);
            barrel.transform.localScale = new Vector3(0.04f, 0.15f, 0.04f);
            
            var barrelRenderer = barrel.GetComponent<Renderer>();
            barrelRenderer.material = bodyMat;
            
            // Magazine
            var mag = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mag.name = "Magazine";
            mag.transform.parent = weapon.transform;
            mag.transform.localPosition = new Vector3(0, -0.12f, -0.05f);
            mag.transform.localScale = new Vector3(0.06f, 0.15f, 0.08f);
            
            var magRenderer = mag.GetComponent<Renderer>();
            magRenderer.material = bodyMat;
            
            // Stock
            var stock = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stock.name = "Stock";
            stock.transform.parent = weapon.transform;
            stock.transform.localPosition = new Vector3(0, 0.02f, -0.35f);
            stock.transform.localScale = new Vector3(0.06f, 0.1f, 0.15f);
            
            var stockRenderer = stock.GetComponent<Renderer>();
            stockRenderer.material = bodyMat;
            
            // Remove colliders
            foreach (var col in weapon.GetComponentsInChildren<Collider>())
            {
                DestroyImmediate(col);
            }
        }
        
        static void CreateMainMenuPanels(Transform canvasTransform)
        {
            // Color definitions
            Color bgColor = new Color(9f/255f, 13f/255f, 18f/255f, 0.95f);
            Color primarySurface = new Color(17f/255f, 24f/255f, 32f/255f);
            Color accentColor = new Color(255f/255f, 157f/255f, 53f/255f);
            Color textColor = new Color(244f/255f, 246f/255f, 248f/255f);
            Color secondaryText = new Color(141f/255f, 153f/255f, 166f/255f);
            
            // Background overlay
            var bgOverlay = CreateUIElement("BackgroundOverlay", canvasTransform);
            var bgImage = bgOverlay.AddComponent<Image>();
            bgImage.color = bgColor;
            SetAnchors(bgOverlay, new Vector2(0, 0), new Vector2(1, 1));
            
            // Main panel
            var mainPanel = CreateUIElement("MainPanel", canvasTransform);
            SetAnchors(mainPanel, new Vector2(0, 0), new Vector2(1, 1));
            
            // Left side content
            var leftContent = CreateUIElement("LeftContent", mainPanel.transform);
            SetAnchors(leftContent, new Vector2(0, 0.5f), new Vector2(0.45f, 0.5f));
            var leftRect = leftContent.GetComponent<RectTransform>();
            leftRect.offsetMin = new Vector2(96, -300);
            leftRect.offsetMax = new Vector2(0, 200);
            
            // Game title
            var titleObj = CreateTextElement("GameTitle", leftContent.transform, "CS3", 80, textColor, TextAlignmentOptions.Left);
            SetAnchors(titleObj, new Vector2(0, 1), new Vector2(1, 1));
            var titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.offsetMin = new Vector2(0, -100);
            titleRect.offsetMax = new Vector2(0, 0);
            
            // Subtitle
            var subtitleObj = CreateTextElement("Subtitle", leftContent.transform, "COMPETITIVE TACTICAL SHOOTER", 24, accentColor, TextAlignmentOptions.Left);
            SetAnchors(subtitleObj, new Vector2(0, 1), new Vector2(1, 1));
            var subRect = subtitleObj.GetComponent<RectTransform>();
            subRect.anchoredPosition = new Vector2(0, -110);
            subRect.sizeDelta = new Vector2(0, 40);
            
            // Description
            var descObj = CreateTextElement("Description", leftContent.transform, "Experience tactical warfare in a new competitive environment.\nChoose your team, master your weapons, dominate the battlefield.", 18, secondaryText, TextAlignmentOptions.Left);
            SetAnchors(descObj, new Vector2(0, 1), new Vector2(1, 1));
            var descRect = descObj.GetComponent<RectTransform>();
            descRect.anchoredPosition = new Vector2(0, -170);
            descRect.sizeDelta = new Vector2(0, 80);
            
            // Version
            var versionObj = CreateTextElement("Version", leftContent.transform, "V3.0.0 | Build 2026.12", 14, secondaryText, TextAlignmentOptions.Left);
            SetAnchors(versionObj, new Vector2(0, 1), new Vector2(1, 1));
            var verRect = versionObj.GetComponent<RectTransform>();
            verRect.anchoredPosition = new Vector2(0, -260);
            verRect.sizeDelta = new Vector2(0, 30);
            
            // PLAY NOW button
            var playBtn = CreateButton("PlayNowButton", leftContent.transform, "PLAY NOW", accentColor, new Color(9f/255f, 13f/255f, 18f/255f), 30);
            SetAnchors(playBtn, new Vector2(0, 0), new Vector2(0, 0));
            var playRect = playBtn.GetComponent<RectTransform>();
            playRect.sizeDelta = new Vector2(380, 76);
            playRect.anchoredPosition = new Vector2(190, 150);
            
            // Secondary buttons
            float btnY = 60;
            var offlineBtn = CreateButton("OfflineButton", leftContent.transform, "OFFLINE MATCH", primarySurface, textColor, 20, accentColor);
            SetAnchors(offlineBtn, new Vector2(0, 0), new Vector2(0, 0));
            offlineBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(280, 50);
            offlineBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(140, btnY);
            
            btnY -= 60;
            var settingsBtn = CreateButton("SettingsButton", leftContent.transform, "SETTINGS", primarySurface, textColor, 20, accentColor);
            SetAnchors(settingsBtn, new Vector2(0, 0), new Vector2(0, 0));
            settingsBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(280, 50);
            settingsBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(140, btnY);
            
            btnY -= 60;
            var quitBtn = CreateButton("QuitButton", leftContent.transform, "EXIT GAME", primarySurface, textColor, 20, accentColor);
            SetAnchors(quitBtn, new Vector2(0, 0), new Vector2(0, 0));
            quitBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(280, 50);
            quitBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(140, btnY);
            
            // Top navigation bar
            var topNav = CreateUIElement("TopNavigation", mainPanel.transform);
            var navImage = topNav.AddComponent<Image>();
            navImage.color = new Color(17f/255f, 24f/255f, 32f/255f, 0.9f);
            SetAnchors(topNav, new Vector2(0, 1), new Vector2(1, 1));
            var navRect = topNav.GetComponent<RectTransform>();
            navRect.offsetMin = new Vector2(0, -88);
            navRect.offsetMax = new Vector2(0, 0);
            
            // Logo in top nav
            var logoText = CreateTextElement("Logo", topNav.transform, "CS3", 36, accentColor, TextAlignmentOptions.Center);
            var logoRect = logoText.GetComponent<RectTransform>();
            logoRect.anchorMin = new Vector2(0, 0.5f);
            logoRect.anchorMax = new Vector2(0, 0.5f);
            logoRect.sizeDelta = new Vector2(120, 50);
            logoRect.anchoredPosition = new Vector2(80, 0);
            
            // Navigation items
            string[] navItems = { "HOME", "PLAY", "INVENTORY", "OPERATORS", "SETTINGS" };
            float navX = 400;
            foreach (var item in navItems)
            {
                var navItem = CreateTextElement("Nav_" + item, topNav.transform, item, 18, textColor, TextAlignmentOptions.Center);
                var itemRect = navItem.GetComponent<RectTransform>();
                itemRect.anchorMin = new Vector2(0, 0.5f);
                itemRect.anchorMax = new Vector2(0, 0.5f);
                itemRect.sizeDelta = new Vector2(120, 40);
                itemRect.anchoredPosition = new Vector2(navX, 0);
                navX += 130;
            }
            
            // Bottom status bar
            var bottomBar = CreateUIElement("BottomBar", mainPanel.transform);
            var barImage = bottomBar.AddComponent<Image>();
            barImage.color = new Color(17f/255f, 24f/255f, 32f/255f, 0.9f);
            SetAnchors(bottomBar, new Vector2(0, 0), new Vector2(1, 0));
            var barRect = bottomBar.GetComponent<RectTransform>();
            barRect.offsetMin = new Vector2(0, 0);
            barRect.offsetMax = new Vector2(0, 56);
            
            var statusText = CreateTextElement("StatusText", bottomBar.transform, "CS3 V3.0.0 | OFFLINE | READY", 14, secondaryText, TextAlignmentOptions.Left);
            var statRect = statusText.GetComponent<RectTransform>();
            statRect.anchorMin = new Vector2(0, 0.5f);
            statRect.anchorMax = new Vector2(0, 0.5f);
            statRect.sizeDelta = new Vector2(400, 30);
            statRect.anchoredPosition = new Vector2(100, 0);
            
            var copyText = CreateTextElement("Copyright", bottomBar.transform, "© 2026 CS3 Team", 12, secondaryText, TextAlignmentOptions.Right);
            var copyRect = copyText.GetComponent<RectTransform>();
            copyRect.anchorMin = new Vector2(1, 0.5f);
            copyRect.anchorMax = new Vector2(1, 0.5f);
            copyRect.sizeDelta = new Vector2(200, 30);
            copyRect.anchoredPosition = new Vector2(-100, 0);
            
            // Settings panel (hidden by default)
            var settingsPanel = CreateUIElement("SettingsPanel", canvasTransform);
            settingsPanel.SetActive(false);
            SetAnchors(settingsPanel, new Vector2(0, 0), new Vector2(1, 1));
            var settingsBg = settingsPanel.AddComponent<Image>();
            settingsBg.color = bgColor;
            
            // Create settings content
            CreateSettingsContent(settingsPanel.transform);
            
            // Team selection panel (hidden by default)
            var teamPanel = CreateUIElement("TeamSelectPanel", canvasTransform);
            teamPanel.SetActive(false);
            SetAnchors(teamPanel, new Vector2(0, 0), new Vector2(1, 1));
            var teamBg = teamPanel.AddComponent<Image>();
            teamBg.color = bgColor;
            
            CreateTeamSelectionContent(teamPanel.transform);
        }
        
        static void CreateSettingsContent(Transform parent)
        {
            var title = CreateTextElement("SettingsTitle", parent, "SETTINGS", 40, Color.white, TextAlignmentOptions.Center);
            SetAnchors(title, new Vector2(0.5f, 1), new Vector2(0.5f, 1));
            title.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -80);
            title.GetComponent<RectTransform>().sizeDelta = new Vector2(400, 60);
            
            // Graphics settings
            var graphicsLabel = CreateTextElement("GraphicsLabel", parent, "Graphics Quality", 20, Color.white, TextAlignmentOptions.Left);
            SetAnchors(graphicsLabel, new Vector2(0.3f, 0.7f), new Vector2(0.3f, 0.7f));
            graphicsLabel.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
            graphicsLabel.GetComponent<RectTransform>().sizeDelta = new Vector2(200, 40);
            
            // Back button
            var backBtn = CreateButton("BackButton", parent, "BACK", new Color(255f/255f, 157f/255f, 53f/255f), Color.black, 24);
            SetAnchors(backBtn, new Vector2(0.5f, 0), new Vector2(0.5f, 0));
            backBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 80);
            backBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(200, 50);
        }
        
        static void CreateTeamSelectionContent(Transform parent)
        {
            var title = CreateTextElement("TeamTitle", parent, "SELECT TEAM", 40, Color.white, TextAlignmentOptions.Center);
            SetAnchors(title, new Vector2(0.5f, 1), new Vector2(0.5f, 1));
            title.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -80);
            title.GetComponent<RectTransform>().sizeDelta = new Vector2(400, 60);
            
            // Terrorist button
            var tBtn = CreateButton("TerroristButton", parent, "TERRORISTS", new Color(0.6f, 0.2f, 0.2f), Color.white, 28);
            SetAnchors(tBtn, new Vector2(0.25f, 0.5f), new Vector2(0.25f, 0.5f));
            tBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
            tBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(300, 200);
            
            // CT button
            var ctBtn = CreateButton("CounterTerroristButton", parent, "COUNTER-TERRORISTS", new Color(0.2f, 0.4f, 0.6f), Color.white, 28);
            SetAnchors(ctBtn, new Vector2(0.75f, 0.5f), new Vector2(0.75f, 0.5f));
            ctBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
            ctBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(300, 200);
            
            // Back button
            var backBtn = CreateButton("BackButton", parent, "BACK", new Color(255f/255f, 157f/255f, 53f/255f), Color.black, 24);
            SetAnchors(backBtn, new Vector2(0.5f, 0), new Vector2(0.5f, 0));
            backBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 80);
            backBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(200, 50);
        }
        
        static void CreateImprovedMap()
        {
            // Clear existing map objects except essential ones
            var existingMap = GameObject.Find("MapGeometry");
            if (existingMap != null) DestroyImmediate(existingMap);
            
            var mapRoot = new GameObject("MapGeometry");
            
            // Create Dust II inspired layout
            CreateDustIILayout(mapRoot.transform);
            
            // Add lighting
            var existingLight = Object.FindObjectOfType<Light>();
            if (existingLight == null)
            {
                var lightObj = new GameObject("Sun");
                var light = lightObj.AddComponent<Light>();
                light.type = LightType.Directional;
                light.color = new Color(1f, 0.95f, 0.85f);
                light.intensity = 1.3f;
                light.shadows = LightShadows.Soft;
                lightObj.transform.rotation = Quaternion.Euler(55, -35, 0);
            }
            
            // Setup NavMesh
            SetupNavMesh();
            
            Debug.Log("Improved map created");
        }
        
        static void CreateDustIILayout(Transform parent)
        {
            // Materials
            var sandMat = new Material(Shader.Find("Standard"));
            sandMat.color = new Color(0.85f, 0.75f, 0.55f);
            sandMat.SetFloat("_Metallic", 0f);
            sandMat.SetFloat("_Glossiness", 0.1f);
            
            var stoneMat = new Material(Shader.Find("Standard"));
            stoneMat.color = new Color(0.7f, 0.65f, 0.55f);
            stoneMat.SetFloat("_Metallic", 0.1f);
            stoneMat.SetFloat("_Glossiness", 0.2f);
            
            var concreteMat = new Material(Shader.Find("Standard"));
            concreteMat.color = new Color(0.6f, 0.58f, 0.52f);
            concreteMat.SetFloat("_Metallic", 0f);
            concreteMat.SetFloat("_Glossiness", 0.15f);
            
            var darkMat = new Material(Shader.Find("Standard"));
            darkMat.color = new Color(0.3f, 0.28f, 0.25f);
            darkMat.SetFloat("_Metallic", 0.2f);
            darkMat.SetFloat("_Glossiness", 0.3f);
            
            // Ground
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.parent = parent;
            ground.transform.localScale = new Vector3(20, 1, 20);
            ground.transform.position = Vector3.zero;
            ground.GetComponent<Renderer>().material = sandMat;
            ground.isStatic = true;
            
            // T Spawn area
            CreateArea(parent, "TSpawn", new Vector3(-40, 0, -40), new Vector3(20, 0.1f, 20), sandMat);
            CreateWall(parent, "TSpawnWall1", new Vector3(-50, 2, -40), new Vector3(0.5f, 4, 20), stoneMat);
            CreateWall(parent, "TSpawnWall2", new Vector3(-40, 2, -50), new Vector3(20, 4, 0.5f), stoneMat);
            
            // CT Spawn area
            CreateArea(parent, "CTSpawn", new Vector3(40, 0, 40), new Vector3(20, 0.1f, 20), sandMat);
            CreateWall(parent, "CTSpawnWall1", new Vector3(50, 2, 40), new Vector3(0.5f, 4, 20), stoneMat);
            CreateWall(parent, "CTSpawnWall2", new Vector3(40, 2, 50), new Vector3(20, 4, 0.5f), stoneMat);
            
            // Bombsite A
            CreateArea(parent, "BombsiteA", new Vector3(30, 0, -30), new Vector3(25, 0.1f, 25), concreteMat);
            CreateBuilding(parent, "ABuilding1", new Vector3(35, 3, -35), new Vector3(8, 6, 8), stoneMat);
            CreateBuilding(parent, "ABuilding2", new Vector3(25, 2, -25), new Vector3(6, 4, 6), stoneMat);
            
            // Create bombsite marker
            var bombsiteA = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            bombsiteA.name = "BombsiteA_Marker";
            bombsiteA.transform.parent = parent;
            bombsiteA.transform.position = new Vector3(30, 0.1f, -30);
            bombsiteA.transform.localScale = new Vector3(4, 0.05f, 4);
            var markerMat = new Material(Shader.Find("Standard"));
            markerMat.color = new Color(1, 0.3f, 0.3f, 0.5f);
            markerMat.SetFloat("_Mode", 3); // Transparent
            bombsiteA.GetComponent<Renderer>().material = markerMat;
            DestroyImmediate(bombsiteA.GetComponent<Collider>());
            bombsiteA.isStatic = true;
            
            // Bombsite B
            CreateArea(parent, "BombsiteB", new Vector3(-30, 0, 30), new Vector3(25, 0.1f, 25), concreteMat);
            CreateBuilding(parent, "BBuilding1", new Vector3(-35, 3, 35), new Vector3(8, 6, 8), stoneMat);
            CreateBuilding(parent, "BBuilding2", new Vector3(-25, 2, 25), new Vector3(6, 4, 6), stoneMat);
            
            var bombsiteB = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            bombsiteB.name = "BombsiteB_Marker";
            bombsiteB.transform.parent = parent;
            bombsiteB.transform.position = new Vector3(-30, 0.1f, 30);
            bombsiteB.transform.localScale = new Vector3(4, 0.05f, 4);
            bombsiteB.GetComponent<Renderer>().material = markerMat;
            DestroyImmediate(bombsiteB.GetComponent<Collider>());
            bombsiteB.isStatic = true;
            
            // Mid area
            CreateArea(parent, "Mid", new Vector3(0, 0, 0), new Vector3(30, 0.1f, 15), sandMat);
            CreateWall(parent, "MidWall1", new Vector3(0, 2, -7.5f), new Vector3(30, 4, 0.5f), stoneMat);
            CreateWall(parent, "MidWall2", new Vector3(0, 2, 7.5f), new Vector3(30, 4, 0.5f), stoneMat);
            
            // Long A
            CreateArea(parent, "LongA", new Vector3(20, 0, -10), new Vector3(15, 0.1f, 8), sandMat);
            CreateWall(parent, "LongWall1", new Vector3(20, 2, -14), new Vector3(15, 4, 0.5f), stoneMat);
            CreateWall(parent, "LongWall2", new Vector3(20, 2, -6), new Vector3(15, 4, 0.5f), stoneMat);
            
            // Tunnels to B
            CreateTunnel(parent, "UpperTunnel", new Vector3(-15, 0, -10), new Vector3(12, 3, 4), darkMat);
            CreateTunnel(parent, "LowerTunnel", new Vector3(-20, 0, 10), new Vector3(12, 3, 4), darkMat);
            
            // Double doors (mid to B)
            CreateDoubleDoors(parent, new Vector3(-10, 0, 5));
            
            // Cover boxes throughout the map
            CreateCoverBox(parent, "CoverBox1", new Vector3(-5, 0.75f, -3), new Vector3(2, 1.5f, 2), darkMat);
            CreateCoverBox(parent, "CoverBox2", new Vector3(5, 0.75f, 3), new Vector3(2, 1.5f, 2), darkMat);
            CreateCoverBox(parent, "CoverBox3", new Vector3(25, 0.75f, -28), new Vector3(2, 1.5f, 2), darkMat);
            CreateCoverBox(parent, "CoverBox4", new Vector3(-25, 0.75f, 28), new Vector3(2, 1.5f, 2), darkMat);
            CreateCoverBox(parent, "CoverBox5", new Vector3(10, 0.75f, 0), new Vector3(1.5f, 1.5f, 1.5f), darkMat);
            CreateCoverBox(parent, "CoverBox6", new Vector3(-10, 0.75f, 0), new Vector3(1.5f, 1.5f, 1.5f), darkMat);
            CreateCoverBox(parent, "CoverBox7", new Vector3(30, 0.75f, -25), new Vector3(1, 1, 1), darkMat);
            CreateCoverBox(parent, "CoverBox8", new Vector3(-30, 0.75f, 25), new Vector3(1, 1, 1), darkMat);
            
            // Elevated positions
            CreateElevatedPlatform(parent, "Platform1", new Vector3(15, 2, -20), new Vector3(6, 0.3f, 4), concreteMat);
            CreateRamp(parent, "Ramp1", new Vector3(12, 1, -20), new Vector3(3, 0.3f, 4), 30, concreteMat);
            
            CreateElevatedPlatform(parent, "Platform2", new Vector3(-15, 2, 20), new Vector3(6, 0.3f, 4), concreteMat);
            CreateRamp(parent, "Ramp2", new Vector3(-12, 1, 20), new Vector3(3, 0.3f, 4), -30, concreteMat);
            
            // Stairs
            CreateStairs(parent, "Stairs1", new Vector3(35, 0, -20), 4, 0.5f, 1f, concreteMat);
            CreateStairs(parent, "Stairs2", new Vector3(-35, 0, 20), 4, 0.5f, 1f, concreteMat);
            
            // Spawn points
            CreateSpawnPoint(parent, "TSpawn1", new Vector3(-38, 0.5f, -38), Team.Terrorist);
            CreateSpawnPoint(parent, "TSpawn2", new Vector3(-42, 0.5f, -38), Team.Terrorist);
            CreateSpawnPoint(parent, "TSpawn3", new Vector3(-38, 0.5f, -42), Team.Terrorist);
            CreateSpawnPoint(parent, "TSpawn4", new Vector3(-42, 0.5f, -42), Team.Terrorist);
            CreateSpawnPoint(parent, "TSpawn5", new Vector3(-40, 0.5f, -40), Team.Terrorist);
            
            CreateSpawnPoint(parent, "CTSpawn1", new Vector3(38, 0.5f, 38), Team.CounterTerrorist);
            CreateSpawnPoint(parent, "CTSpawn2", new Vector3(42, 0.5f, 38), Team.CounterTerrorist);
            CreateSpawnPoint(parent, "CTSpawn3", new Vector3(38, 0.5f, 42), Team.CounterTerrorist);
            CreateSpawnPoint(parent, "CTSpawn4", new Vector3(42, 0.5f, 42), Team.CounterTerrorist);
            CreateSpawnPoint(parent, "CTSpawn5", new Vector3(40, 0.5f, 40), Team.CounterTerrorist);
            
            // Map boundaries
            CreateWall(parent, "BoundaryN", new Vector3(0, 5, -60), new Vector3(120, 10, 1), stoneMat);
            CreateWall(parent, "BoundaryS", new Vector3(0, 5, 60), new Vector3(120, 10, 1), stoneMat);
            CreateWall(parent, "BoundaryE", new Vector3(60, 5, 0), new Vector3(1, 10, 120), stoneMat);
            CreateWall(parent, "BoundaryW", new Vector3(-60, 5, 0), new Vector3(1, 10, 120), stoneMat);
            
            // Mark all as static for batching
            foreach (Transform child in parent)
            {
                MarkStaticRecursive(child.gameObject);
            }
        }
        
        static void CreateArea(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            var area = GameObject.CreatePrimitive(PrimitiveType.Cube);
            area.name = name;
            area.transform.parent = parent;
            area.transform.position = position;
            area.transform.localScale = scale;
            area.GetComponent<Renderer>().material = material;
            area.isStatic = true;
            
            // Flatten collider for ground areas
            if (scale.y < 0.5f)
            {
                var collider = area.GetComponent<BoxCollider>();
                if (collider != null)
                {
                    collider.size = new Vector3(1, 0.1f, 1);
                }
            }
        }
        
        static void CreateWall(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.parent = parent;
            wall.transform.position = position;
            wall.transform.localScale = scale;
            wall.GetComponent<Renderer>().material = material;
            wall.isStatic = true;
        }
        
        static void CreateBuilding(Transform parent, string name, Vector3 position, Vector3 size, Material material)
        {
            var building = new GameObject(name);
            building.transform.parent = parent;
            building.transform.position = position;
            
            // Main structure
            var main = GameObject.CreatePrimitive(PrimitiveType.Cube);
            main.name = "Structure";
            main.transform.parent = building.transform;
            main.transform.localPosition = Vector3.zero;
            main.transform.localScale = size;
            main.GetComponent<Renderer>().material = material;
            main.isStatic = true;
            
            // Add roof detail
            var roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.name = "Roof";
            roof.transform.parent = building.transform;
            roof.transform.localPosition = new Vector3(0, size.y / 2 + 0.15f, 0);
            roof.transform.localScale = new Vector3(size.x + 0.5f, 0.3f, size.z + 0.5f);
            
            var roofMat = new Material(Shader.Find("Standard"));
            roofMat.color = new Color(0.5f, 0.45f, 0.4f);
            roof.GetComponent<Renderer>().material = roofMat;
            roof.isStatic = true;
            
            // Add windows
            AddWindowsToBuilding(building.transform, size, material);
            
            building.isStatic = true;
        }
        
        static void AddWindowsToBuilding(Transform building, Vector3 size, Material wallMat)
        {
            var windowMat = new Material(Shader.Find("Standard"));
            windowMat.color = new Color(0.2f, 0.3f, 0.4f);
            windowMat.SetFloat("_Metallic", 0.3f);
            windowMat.SetFloat("_Glossiness", 0.8f);
            
            int windowsPerSide = Mathf.Max(1, (int)(size.x / 2.5f));
            
            for (int i = 0; i < windowsPerSide; i++)
            {
                for (int side = 0; side < 4; side++)
                {
                    var window = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    window.name = "Window";
                    window.transform.parent = building;
                    
                    float x = 0, z = 0;
                    float rotY = 0;
                    
                    float windowSpacing = (side % 2 == 0 ? size.x : size.z) / (windowsPerSide + 1);
                    float offset = (i + 1) * windowSpacing - (side % 2 == 0 ? size.x : size.z) / 2;
                    
                    switch (side)
                    {
                        case 0: // Front
                            x = offset;
                            z = -size.z / 2 - 0.01f;
                            rotY = 0;
                            break;
                        case 1: // Back
                            x = offset;
                            z = size.z / 2 + 0.01f;
                            rotY = 180;
                            break;
                        case 2: // Left
                            x = -size.x / 2 - 0.01f;
                            z = offset;
                            rotY = 90;
                            break;
                        case 3: // Right
                            x = size.x / 2 + 0.01f;
                            z = offset;
                            rotY = -90;
                            break;
                    }
                    
                    window.transform.localPosition = new Vector3(x, 0, z);
                    window.transform.localRotation = Quaternion.Euler(0, rotY, 0);
                    window.transform.localScale = new Vector3(1.2f, 1.5f, 0.1f);
                    window.GetComponent<Renderer>().material = windowMat;
                    
                    DestroyImmediate(window.GetComponent<Collider>());
                    window.isStatic = true;
                }
            }
        }
        
        static void CreateTunnel(Transform parent, string name, Vector3 position, Vector3 size, Material material)
        {
            var tunnel = new GameObject(name);
            tunnel.transform.parent = parent;
            tunnel.transform.position = position;
            
            // Floor
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Floor";
            floor.transform.parent = tunnel.transform;
            floor.transform.localPosition = Vector3.zero;
            floor.transform.localScale = new Vector3(size.x, 0.2f, size.z);
            floor.GetComponent<Renderer>().material = material;
            floor.isStatic = true;
            
            // Ceiling
            var ceiling = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ceiling.name = "Ceiling";
            ceiling.transform.parent = tunnel.transform;
            ceiling.transform.localPosition = new Vector3(0, size.y, 0);
            ceiling.transform.localScale = new Vector3(size.x, 0.3f, size.z);
            ceiling.GetComponent<Renderer>().material = material;
            ceiling.isStatic = true;
            
            // Walls
            var leftWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leftWall.name = "LeftWall";
            leftWall.transform.parent = tunnel.transform;
            leftWall.transform.localPosition = new Vector3(-size.x / 2, size.y / 2, 0);
            leftWall.transform.localScale = new Vector3(0.3f, size.y, size.z);
            leftWall.GetComponent<Renderer>().material = material;
            leftWall.isStatic = true;
            
            var rightWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rightWall.name = "RightWall";
            rightWall.transform.parent = tunnel.transform;
            rightWall.transform.localPosition = new Vector3(size.x / 2, size.y / 2, 0);
            rightWall.transform.localScale = new Vector3(0.3f, size.y, size.z);
            rightWall.GetComponent<Renderer>().material = material;
            rightWall.isStatic = true;
            
            tunnel.isStatic = true;
        }
        
        static void CreateDoubleDoors(Transform parent, Vector3 position)
        {
            var doors = new GameObject("DoubleDoors");
            doors.transform.parent = parent;
            doors.transform.position = position;
            
            var doorMat = new Material(Shader.Find("Standard"));
            doorMat.color = new Color(0.4f, 0.25f, 0.15f);
            doorMat.SetFloat("_Metallic", 0.1f);
            doorMat.SetFloat("_Glossiness", 0.3f);
            
            var doorFrame = GameObject.CreatePrimitive(PrimitiveType.Cube);
            doorFrame.name = "Frame";
            doorFrame.transform.parent = doors.transform;
            doorFrame.transform.localPosition = new Vector3(0, 2, 0);
            doorFrame.transform.localScale = new Vector3(4, 4, 0.3f);
            doorFrame.GetComponent<Renderer>().material = doorMat;
            doorFrame.isStatic = true;
            
            // Left door
            var leftDoor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leftDoor.name = "LeftDoor";
            leftDoor.transform.parent = doors.transform;
            leftDoor.transform.localPosition = new Vector3(-1, 2, 0.2f);
            leftDoor.transform.localScale = new Vector3(1.8f, 3.5f, 0.15f);
            leftDoor.GetComponent<Renderer>().material = doorMat;
            leftDoor.isStatic = true;
            
            // Right door
            var rightDoor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rightDoor.name = "RightDoor";
            rightDoor.transform.parent = doors.transform;
            rightDoor.transform.localPosition = new Vector3(1, 2, 0.2f);
            rightDoor.transform.localScale = new Vector3(1.8f, 3.5f, 0.15f);
            rightDoor.GetComponent<Renderer>().material = doorMat;
            rightDoor.isStatic = true;
            
            doors.isStatic = true;
        }
        
        static void CreateCoverBox(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.parent = parent;
            box.transform.position = position;
            box.transform.localScale = scale;
            box.GetComponent<Renderer>().material = material;
            box.isStatic = true;
        }
        
        static void CreateElevatedPlatform(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            var platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
            platform.name = name;
            platform.transform.parent = parent;
            platform.transform.position = position;
            platform.transform.localScale = scale;
            platform.GetComponent<Renderer>().material = material;
            platform.isStatic = true;
        }
        
        static void CreateRamp(Transform parent, string name, Vector3 position, Vector3 scale, float angle, Material material)
        {
            var ramp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ramp.name = name;
            ramp.transform.parent = parent;
            ramp.transform.position = position;
            ramp.transform.localScale = scale;
            ramp.transform.rotation = Quaternion.Euler(0, 0, angle);
            ramp.GetComponent<Renderer>().material = material;
            ramp.isStatic = true;
        }
        
        static void CreateStairs(Transform parent, string name, Vector3 position, int steps, float stepHeight, float stepDepth, Material material)
        {
            var stairs = new GameObject(name);
            stairs.transform.parent = parent;
            stairs.transform.position = position;
            
            for (int i = 0; i < steps; i++)
            {
                var step = GameObject.CreatePrimitive(PrimitiveType.Cube);
                step.name = "Step" + i;
                step.transform.parent = stairs.transform;
                step.transform.localPosition = new Vector3(0, (i + 0.5f) * stepHeight, i * stepDepth);
                step.transform.localScale = new Vector3(3, stepHeight, stepDepth);
                step.GetComponent<Renderer>().material = material;
                step.isStatic = true;
            }
            
            stairs.isStatic = true;
        }
        
        static void CreateSpawnPoint(Transform parent, string name, Vector3 position, Team team)
        {
            var spawnObj = new GameObject(name);
            spawnObj.transform.parent = parent;
            spawnObj.transform.position = position;
            
            var spawn = spawnObj.AddComponent<CS3.Gameplay.SpawnPoint>();
            spawn.team = team;
            
            // Visual marker
            var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            marker.name = "Marker";
            marker.transform.parent = spawnObj.transform;
            marker.transform.localPosition = new Vector3(0, -0.4f, 0);
            marker.transform.localScale = new Vector3(1, 0.02f, 1);
            
            var markerMat = new Material(Shader.Find("Standard"));
            markerMat.color = team == Team.Terrorist ? new Color(1, 0.5f, 0.3f, 0.5f) : new Color(0.3f, 0.5f, 1, 0.5f);
            marker.GetComponent<Renderer>().material = markerMat;
            DestroyImmediate(marker.GetComponent<Collider>());
        }
        
        static void MarkStaticRecursive(GameObject obj)
        {
            obj.isStatic = true;
            foreach (Transform child in obj.transform)
            {
                MarkStaticRecursive(child.gameObject);
            }
        }
        
        static void SetupNavMesh()
        {
            // This would normally use UnityEditor.AI.NavMeshBuilder
            // For now, just mark surfaces as NavigationStatic
            Debug.Log("NavMesh setup requires Unity AI package - mark surfaces manually in Navigation window");
        }
        
        static void SetupBootstrapScene()
        {
            // Ensure GameBootstrap exists
            var bootstrap = Object.FindObjectOfType<CS3.Core.GameBootstrap>();
            if (bootstrap == null)
            {
                var bootstrapObj = new GameObject("GameBootstrap");
                bootstrapObj.AddComponent<CS3.Core.GameBootstrap>();
            }
        }
        
        // Helper methods
        static GameObject CreateUIElement(string name, Transform parent)
        {
            var obj = new GameObject(name);
            obj.transform.parent = parent;
            obj.AddComponent<RectTransform>();
            return obj;
        }
        
        static GameObject CreateTextElement(string name, Transform parent, string text, int fontSize, Color color, TextAlignmentOptions alignment)
        {
            var obj = new GameObject(name);
            obj.transform.parent = parent;
            obj.AddComponent<RectTransform>();
            
            var tmp = obj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = alignment;
            
            // Try to find a default TMP font
            var fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (fontAsset != null)
            {
                tmp.font = fontAsset;
            }
            
            return obj;
        }
        
        static GameObject CreateButton(string name, Transform parent, string text, Color bgColor, Color textColor, int fontSize, Color? borderColor = null)
        {
            var btnObj = new GameObject(name);
            btnObj.transform.parent = parent;
            btnObj.AddComponent<RectTransform>();
            
            var image = btnObj.AddComponent<Image>();
            image.color = bgColor;
            
            if (borderColor.HasValue)
            {
                // Create border effect with outline
                var outline = btnObj.AddComponent<Outline>();
                outline.effectColor = borderColor.Value;
                outline.effectDistance = new Vector2(2, -2);
            }
            
            var button = btnObj.AddComponent<Button>();
            
            // Set transition colors
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.1f, 1.1f, 1.1f);
            colors.pressedColor = new Color(0.9f, 0.9f, 0.9f);
            colors.fadeDuration = 0.1f;
            button.colors = colors;
            
            // Add text
            var textObj = new GameObject("Text");
            textObj.transform.parent = btnObj.transform;
            textObj.AddComponent<RectTransform>();
            
            var textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            var tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = textColor;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontStyle = FontStyles.Bold;
            
            var fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (fontAsset != null)
            {
                tmp.font = fontAsset;
            }
            
            return btnObj;
        }
        
        static void SetAnchors(GameObject obj, Vector2 min, Vector2 max)
        {
            var rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
        }
    }
    
    // Simple idle animation for showcase character
    public class CharacterIdleAnimation : MonoBehaviour
    {
        private float breathSpeed = 1.5f;
        private float breathAmount = 0.02f;
        private float swaySpeed = 0.5f;
        private float swayAmount = 0.5f;
        private Vector3 originalPosition;
        
        void Start()
        {
            originalPosition = transform.position;
        }
        
        void Update()
        {
            // Breathing effect
            float breathOffset = Mathf.Sin(Time.time * breathSpeed) * breathAmount;
            
            // Subtle sway
            float swayOffset = Mathf.Sin(Time.time * swaySpeed) * swayAmount;
            
            transform.position = originalPosition + new Vector3(0, breathOffset, 0);
            transform.rotation = Quaternion.Euler(0, swayOffset, 0);
        }
    }
}

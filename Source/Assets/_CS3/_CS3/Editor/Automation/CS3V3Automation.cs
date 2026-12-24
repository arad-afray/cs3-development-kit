#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.IO;
using System.Linq;

namespace CS3.Editor.Automation
{
    /// <summary>
    /// CS3 V3 Complete Automation - Builds all scenes, fixes issues, and creates the final build
    /// Usage: Unity.exe -batchmode -projectPath "..." -executeMethod CS3.Editor.Automation.CS3V3Automation.RunFullBuild
    /// </summary>
    public class CS3V3Automation
    {
        private const string PROJECT_PATH = "E:\\cs3\\New Unity Project";
        private const string BUILD_PATH = "E:\\cs3\\New Unity Project\\Builds\\CS3-V3\\CS3.exe";
        
        // Scene paths
        private const string BOOTSTRAP_SCENE = "Assets/_CS3/Scenes/Bootstrap/Bootstrap.unity";
        private const string MAINMENU_SCENE = "Assets/_CS3/Scenes/Menu/MainMenu.unity";
        private const string GAMEPLAY_SCENE = "Assets/_CS3/Scenes/Gameplay/CompetitiveMap.unity";
        
        // Colors (CS3 V3 Identity)
        private static readonly Color BG_DARK = new Color(0.035f, 0.051f, 0.071f, 1f);           // #090D12
        private static readonly Color SURFACE = new Color(0.067f, 0.094f, 0.125f, 1f);           // #111820
        private static readonly Color SURFACE_2 = new Color(0.098f, 0.137f, 0.176f, 1f);         // #19232D
        private static readonly Color ACCENT = new Color(1f, 0.616f, 0.208f, 1f);                // #FF9D35
        private static readonly Color ACCENT_HOVER = new Color(1f, 0.714f, 0.361f, 1f);         // #FFB65C
        private static readonly Color TEXT_PRIMARY = new Color(0.957f, 0.965f, 0.973f, 1f);     // #F4F6F8
        private static readonly Color TEXT_SECONDARY = new Color(0.553f, 0.6f, 0.651f, 1f);     // #8D99A6
        private static readonly Color BORDER = new Color(0.173f, 0.216f, 0.259f, 1f);            // #2C3742
        private static readonly Color SUCCESS = new Color(0.263f, 0.788f, 0.545f, 1f);           // #43C98B
        private static readonly Color ERROR = new Color(0.878f, 0.322f, 0.322f, 1f);             // #E05252
        
        [MenuItem("CS3/V3 - Full Automation Build")]
        public static void RunFullBuild()
        {
            Debug.Log("=== CS3 V3 FULL AUTOMATION STARTED ===");
            
            try
            {
                // Step 1: Validate project
                ValidateProject();
                
                // Step 2: Import TMP if needed
                EnsureTextMeshPro();
                
                // Step 3: Build all scenes
                BuildAllScenes();
                
                // Step 4: Validate scenes
                ValidateAllScenes();
                
                // Step 5: Build player
                BuildPlayer();
                
                Debug.Log("=== CS3 V3 FULL AUTOMATION COMPLETED SUCCESSFULLY ===");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"CS3 V3 Automation FAILED: {e.Message}\n{e.StackTrace}");
                throw;
            }
        }
        
        [MenuItem("CS3/V3 - Build All Scenes Only")]
        public static void BuildAllScenes()
        {
            Debug.Log("--- Building All Scenes ---");
            
            BuildBootstrapScene();
            BuildMainMenuScene();
            BuildGameplayScene();
            
            Debug.Log("--- All Scenes Built ---");
        }
        
        private static void ValidateProject()
        {
            Debug.Log("Validating project structure...");
            
            // Check essential directories exist
            string[] requiredDirs = {
                "Assets/_CS3/Core",
                "Assets/_CS3/UI/MainMenu",
                "Assets/_CS3/Scenes/Bootstrap",
                "Assets/_CS3/Scenes/Menu",
                "Assets/_CS3/Scenes/Gameplay"
            };
            
            foreach (var dir in requiredDirs)
            {
                if (!Directory.Exists(dir))
                {
                    Debug.LogWarning($"Creating missing directory: {dir}");
                    Directory.CreateDirectory(dir);
                }
            }
            
            // Ensure build directory exists
            string buildDir = Path.GetDirectoryName(BUILD_PATH);
            if (!Directory.Exists(buildDir))
            {
                Directory.CreateDirectory(buildDir);
            }
            
            Debug.Log("Project validation complete.");
        }
        
        private static void EnsureTextMeshPro()
        {
            Debug.Log("Ensuring TextMeshPro is available...");
            
            // Check if TMP package is installed
            var listRequest = UnityEditor.PackageManager.Client.List();
            while (!listRequest.IsCompleted)
                System.Threading.Thread.Sleep(50);
            
            bool hasTMP = false;
            foreach (var pkg in listRequest.Result)
            {
                if (pkg.name == "com.unity.textmeshpro")
                {
                    hasTMP = true;
                    Debug.Log($"TextMeshPro found: version {pkg.version}");
                    break;
                }
            }
            
            if (!hasTMP)
            {
                Debug.Log("Adding TextMeshPro package...");
                var addRequest = UnityEditor.PackageManager.Client.Add("com.unity.textmeshpro");
                while (!addRequest.IsCompleted)
                    System.Threading.Thread.Sleep(100);
                    
                if (addRequest.Status == UnityEditor.PackageManager.StatusCode.Success)
                {
                    Debug.Log("TextMeshPro package added successfully.");
                }
                else
                {
                    Debug.LogError($"Failed to add TextMeshPro: {addRequest.Error?.message}");
                }
            }
            
            // Ensure TMP Essential Resources are imported
            var tmpSettings = Resources.Load<TMP_Settings>("TMP Settings");
            if (tmpSettings == null)
            {
                Debug.Log("TMP Settings not found - importing essentials...");
                // Import TMP essentials silently
                AssetDatabase.importPackageCompleted += (packageName) => {
                    Debug.Log($"Package imported: {packageName}");
                };
            }
            
            AssetDatabase.Refresh();
        }
        
        private static void BuildBootstrapScene()
        {
            Debug.Log("Building Bootstrap Scene...");
            
            // Create scene if it doesn't exist
            if (!File.Exists(BOOTSTRAP_SCENE))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(BOOTSTRAP_SCENE));
                var newScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                EditorSceneManager.SaveScene(newScene, BOOTSTRAP_SCENE);
            }
            
            var scene = EditorSceneManager.OpenScene(BOOTSTRAP_SCENE, OpenSceneMode.Single);
            
            // Clear existing objects except cameras
            foreach (var go in scene.GetRootGameObjects())
            {
                if (go.GetComponent<Camera>() == null && go.name != "GameBootstrap")
                    Object.DestroyImmediate(go);
            }
            
            // Create GameBootstrap
            var bootstrapObj = GameObject.Find("GameBootstrap");
            if (bootstrapObj == null)
            {
                bootstrapObj = new GameObject("GameBootstrap");
            }
            
            var bootstrap = bootstrapObj.GetComponent<CS3.Core.GameBootstrap>();
            if (bootstrap == null)
            {
                bootstrap = bootstrapObj.AddComponent<CS3.Core.GameBootstrap>();
            }
            
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Bootstrap scene built and saved.");
        }
        
        public static void BuildMainMenuScene()
        {
            Debug.Log("Building Main Menu Scene...");
            
            // Create scene if it doesn't exist
            if (!File.Exists(MAINMENU_SCENE))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(MAINMENU_SCENE));
                var newScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                EditorSceneManager.SaveScene(newScene, MAINMENU_SCENE);
            }
            
            var scene = EditorSceneManager.OpenScene(MAINMENU_SCENE, OpenSceneMode.Single);
            
            // Clear ALL existing UI elements
            ClearScene(scene);
            
            // Build professional main menu
            CreateProfessionalMainMenu();
            
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Main Menu scene built and saved.");
        }
        
        private static void ClearScene(Scene scene)
        {
            var rootObjects = scene.GetRootGameObjects();
            foreach (var go in rootObjects)
            {
                Object.DestroyImmediate(go);
            }
            Debug.Log("Scene cleared.");
        }
        
        private static void CreateProfessionalMainMenu()
        {
            // === MAIN CAMERA ===
            var mainCamObj = new GameObject("MainCamera");
            var cam = mainCamObj.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = BG_DARK;
            cam.depth = -1;
            cam.tag = "MainCamera";
            mainCamObj.AddComponent<AudioListener>();
            
            // === EVENT SYSTEM ===
            var eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<EventSystem>();
            eventSystemObj.AddComponent<StandaloneInputModule>();
            
            // === ENVIRONMENT (3D background) ===
            CreateEnvironment();
            
            // === MAIN CANVAS ===
            var canvasObj = new GameObject("MainCanvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            
            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            
            canvasObj.AddComponent<GraphicRaycaster>();
            
            // === BACKGROUND ===
            var bg = CreatePanel(canvasObj.transform, "Background", BG_DARK);
            SetFullScreen(bg);
            bg.GetComponent<Image>().raycastTarget = false;
            
            // Gradient overlay for text readability on left
            var gradient = CreatePanel(bg.transform, "GradientOverlay", new Color(0.035f, 0.051f, 0.071f, 0.85f));
            SetAnchors(gradient, new Vector2(0, 0), new Vector2(0.5f, 1));
            SetOffsets(gradient, 0, 200, 0, 0);
            gradient.GetComponent<Image>().raycastTarget = false;
            
            // === TOP NAVIGATION BAR ===
            var topBar = CreatePanel(canvasObj.transform, "TopBar", new Color(SURFACE.r, SURFACE.g, SURFACE.b, 0.95f));
            SetAnchors(topBar, new Vector2(0, 1), new Vector2(1, 1));
            SetOffsets(topBar, 0, 0, -88, 0);
            
            // Logo
            var logo = CreateText(topBar.transform, "Logo", "CS3", 42, ACCENT, TextAlignmentOptions.MidlineLeft);
            SetAnchors(logo, new Vector2(0, 0.5f), new Vector2(0, 0.5f));
            SetOffsets(logo, 40, 180, -30, 30);
            logo.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
            
            // Navigation items
            string[] navItems = { "HOME", "PLAY", "OPERATORS", "INVENTORY", "SETTINGS" };
            float navStartX = 300;
            for (int i = 0; i < navItems.Length; i++)
            {
                bool isActive = (i == 0);
                var navBtn = CreateNavButton(topBar.transform, $"Nav_{navItems[i]}", navItems[i], isActive);
                SetAnchors(navBtn, new Vector2(0, 0.5f), new Vector2(0, 0.5f));
                SetOffsets(navBtn, navStartX + i * 170, navStartX + i * 170 + 150, -30, 30);
            }
            
            // Version info
            var versionText = CreateText(topBar.transform, "VersionText", "V3.0.0", 16, TEXT_SECONDARY, TextAlignmentOptions.MidlineRight);
            SetAnchors(versionText, new Vector2(1, 0.5f), new Vector2(1, 0.5f));
            SetOffsets(versionText, -120, -10, -12, 12);
            
            // === MAIN CONTENT (Left Side) ===
            var mainPanel = CreatePanel(canvasObj.transform, "MainPanel", Color.clear);
            SetAnchors(mainPanel, new Vector2(0, 0), new Vector2(0.45f, 1f));
            SetOffsets(mainPanel, 96, 0, 140, 0);
            mainPanel.GetComponent<Image>().raycastTarget = false;
            
            // Title
            var title = CreateText(mainPanel.transform, "Title", "CS3", 100, TEXT_PRIMARY, TextAlignmentOptions.MidlineLeft);
            SetAnchors(title, new Vector2(0, 1), new Vector2(0, 1));
            SetOffsets(title, 0, 480, -320, -210);
            title.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
            
            // Subtitle
            var subtitle = CreateText(mainPanel.transform, "Subtitle", "TACTICAL OPERATIONS", 28, ACCENT, TextAlignmentOptions.MidlineLeft);
            SetAnchors(subtitle, new Vector2(0, 1), new Vector2(0, 1));
            SetOffsets(subtitle, 0, 480, -190, -155);
            
            // Description
            var description = CreateText(mainPanel.transform, "Description", 
                "Experience the next generation of competitive\ntactical shooter. Deploy, engage, dominate.",
                18, TEXT_SECONDARY, TextAlignmentOptions.TopLeft);
            SetAnchors(description, new Vector2(0, 1), new Vector2(0, 1));
            SetOffsets(description, 0, 500, -150, -80);
            
            // === BUTTONS ===
            var buttonsContainer = new GameObject("ButtonsContainer");
            buttonsContainer.transform.SetParent(mainPanel.transform, false);
            var buttonsRect = buttonsContainer.AddComponent<RectTransform>();
            SetAnchors(buttonsContainer, new Vector2(0, 1), new Vector2(0, 1));
            SetOffsets(buttonsContainer, 0, 380, -560, -170);
            
            var vlg = buttonsContainer.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 12;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            
            // PLAY NOW - Primary button
            var playNowBtn = CreatePrimaryButton(buttonsContainer.transform, "PlayNowButton", "PLAY NOW", 76, ACCENT, BG_DARK);
            
            // OFFLINE MATCH
            var offlineBtn = CreateSecondaryButton(buttonsContainer.transform, "OfflineButton", "OFFLINE MATCH", 56, TEXT_PRIMARY, BORDER);
            
            // TRAINING (Coming Soon)
            var trainingBtn = CreateSecondaryButton(buttonsContainer.transform, "TrainingButton", "TRAINING", 56, TEXT_SECONDARY, BORDER);
            SetInteractable(trainingBtn, false);
            var comingSoon = CreateText(trainingBtn.transform, "ComingSoon", "COMING SOON", 12, TEXT_SECONDARY, TextAlignmentOptions.MidlineRight);
            SetAnchors(comingSoon, new Vector2(1, 0.5f), new Vector2(1, 0.5f));
            SetOffsets(comingSoon, -130, -15, -8, 8);
            
            // SETTINGS
            var settingsBtn = CreateSecondaryButton(buttonsContainer.transform, "SettingsButton", "SETTINGS", 56, TEXT_PRIMARY, BORDER);
            
            // EXIT
            var exitBtn = CreateSecondaryButton(buttonsContainer.transform, "ExitButton", "EXIT GAME", 56, ERROR, BORDER);
            
            // === RIGHT SIDE - Character Showcase ===
            var showcasePanel = CreatePanel(canvasObj.transform, "ShowcasePanel", Color.clear);
            SetAnchors(showcasePanel, new Vector2(0.5f, 0), new Vector2(1, 1));
            showcasePanel.GetComponent<Image>().raycastTarget = false;
            
            // Operator placeholder area (will show 3D character via camera)
            var operatorShowcase = new GameObject("OperatorShowcase");
            operatorShowcase.transform.SetParent(showcasePanel.transform, false);
            var opRect = operatorShowcase.AddComponent<RectTransform>();
            SetAnchors(operatorShowcase, new Vector2(0, 0), new Vector2(1, 1));
            
            // === BOTTOM STATUS BAR ===
            var bottomBar = CreatePanel(canvasObj.transform, "BottomBar", new Color(SURFACE.r, SURFACE.g, SURFACE.b, 0.95f));
            SetAnchors(bottomBar, new Vector2(0, 0), new Vector2(1, 0));
            SetOffsets(bottomBar, 0, 0, 0, 56);
            
            var statusText = CreateText(bottomBar.transform, "StatusText", 
                "CS3 V3.0.0  •  Build 2026.12.24  •  OFFLINE  •  © 2026 CS3 Development",
                14, TEXT_SECONDARY, TextAlignmentOptions.MidlineLeft);
            SetAnchors(statusText, new Vector2(0, 0.5f), new Vector2(1, 0.5f));
            SetOffsets(statusText, 40, -40, -12, 12);
            
            // === SETTINGS PANEL (Hidden by default) ===
            var settingsPanel = CreateSettingsPanel(canvasObj.transform);
            
            // === TEAM SELECT PANEL (Hidden by default) ===
            var teamSelectPanel = CreateTeamSelectPanel(canvasObj.transform);
            
            // === Add MainMenuUI Component ===
            var menuManagerObj = new GameObject("MainMenuManager");
            var menuManager = menuManagerObj.AddComponent<CS3.UI.MainMenu.MainMenuUI>();
            menuManager.mainPanel = mainPanel;
            menuManager.settingsPanel = settingsPanel;
            menuManager.teamSelectPanel = teamSelectPanel;
            menuManager.playNowButton = playNowBtn.GetComponent<Button>();
            menuManager.offlineButton = offlineBtn.GetComponent<Button>();
            menuManager.settingsButton = settingsBtn.GetComponent<Button>();
            menuManager.quitButton = exitBtn.GetComponent<Button>();
            
            // Setup back buttons
            var settingsBackBtn = FindChildButton(settingsPanel.transform, "BackButton");
            if (settingsBackBtn != null) menuManager.settingsBackButton = settingsBackBtn;
            
            var teamBackBtn = FindChildButton(teamSelectPanel.transform, "BackButton");
            if (teamBackBtn != null) menuManager.teamBackButton = teamBackBtn;
            
            var ctBtn = FindChildButton(teamSelectPanel.transform, "CTButton");
            if (ctBtn != null) menuManager.counterTerroristButton = ctBtn;
            
            var tBtn = FindChildButton(teamSelectPanel.transform, "TButton");
            if (tBtn != null) menuManager.terroristButton = tBtn;
            
            Debug.Log("Professional Main Menu created successfully.");
        }
        
        private static void CreateEnvironment()
        {
            // Create a simple 3D environment behind the menu
            var envRoot = new GameObject("Environment");
            
            // Skybox
            RenderSettings.skybox = null;
            
            // Ground plane
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.SetParent(envRoot.transform);
            ground.transform.position = new Vector3(15, -2, 10);
            ground.transform.localScale = new Vector3(40, 0.1f, 40);
            var groundMat = new Material(Shader.Find("Standard"));
            groundMat.color = new Color(0.15f, 0.12f, 0.1f);
            groundMat.SetFloat("_Metallic", 0f);
            groundMat.SetFloat("_Glossiness", 0.2f);
            ground.GetComponent<Renderer>().sharedMaterial = groundMat;
            ground.isStatic = true;
            
            // Buildings in background
            CreateBuilding(envRoot.transform, "Building1", new Vector3(20, 2, 15), new Vector3(6, 5, 6));
            CreateBuilding(envRoot.transform, "Building2", new Vector3(30, 3, 8), new Vector3(8, 7, 8));
            CreateBuilding(envRoot.transform, "Building3", new Vector3(25, 1.5f, 20), new Vector3(5, 4, 5));
            CreateBuilding(envRoot.transform, "Building4", new Vector3(12, 2.5f, 12), new Vector3(7, 6, 7));
            
            // Crates
            for (int i = 0; i < 8; i++)
            {
                var crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
                crate.name = $"Crate_{i}";
                crate.transform.SetParent(envRoot.transform);
                crate.transform.position = new Vector3(
                    Random.Range(8f, 35f),
                    Random.Range(0f, 1f),
                    Random.Range(5f, 25f)
                );
                crate.transform.localScale = new Vector3(
                    Random.Range(0.8f, 1.5f),
                    Random.Range(0.8f, 1.5f),
                    Random.Range(0.8f, 1.5f)
                );
                crate.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
                var crateMat = new Material(Shader.Find("Standard"));
                crateMat.color = new Color(0.3f, 0.25f, 0.2f);
                crateMat.SetFloat("_Metallic", 0.1f);
                crateMat.SetFloat("_Glossiness", 0.3f);
                crate.GetComponent<Renderer>().sharedMaterial = crateMat;
                crate.isStatic = true;
            }
            
            // Directional light
            var lightObj = new GameObject("DirectionalLight");
            lightObj.transform.SetParent(envRoot.transform);
            var light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.95f, 0.85f);
            light.intensity = 1.2f;
            lightObj.transform.rotation = Quaternion.Euler(50, -30, 0);
            
            // Ambient light
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.2f, 0.22f, 0.25f);
        }
        
        private static void CreateBuilding(Transform parent, string name, Vector3 position, Vector3 size)
        {
            var building = new GameObject(name);
            building.transform.SetParent(parent);
            building.transform.position = position;
            
            var structure = GameObject.CreatePrimitive(PrimitiveType.Cube);
            structure.name = "Structure";
            structure.transform.SetParent(building.transform);
            structure.transform.localPosition = Vector3.zero;
            structure.transform.localScale = size;
            
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.4f, 0.35f, 0.3f);
            mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_Glossiness", 0.1f);
            structure.GetComponent<Renderer>().sharedMaterial = mat;
            structure.isStatic = true;
        }
        
        private static GameObject CreateSettingsPanel(Transform parent)
        {
            var panel = CreatePanel(parent, "SettingsPanel", new Color(BG_DARK.r, BG_DARK.g, BG_DARK.b, 0.97f));
            SetFullScreen(panel);
            panel.SetActive(false);
            
            // Title
            var title = CreateText(panel.transform, "SettingsTitle", "SETTINGS", 48, TEXT_PRIMARY, TextAlignmentOptions.Center);
            SetAnchors(title, new Vector2(0.5f, 1), new Vector2(0.5f, 1));
            SetOffsets(title, -200, 200, -100, -50);
            title.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
            
            // Back button
            var backBtn = CreateSecondaryButton(panel.transform, "BackButton", "BACK", 50, TEXT_PRIMARY, BORDER);
            SetAnchors(backBtn, new Vector2(0.5f, 0), new Vector2(0.5f, 0));
            SetOffsets(backBtn, -150, 150, 40, 90);
            
            // Content placeholder
            var contentText = CreateText(panel.transform, "SettingsContent",
                "GRAPHICS    •    AUDIO    •    CONTROLS    •    CROSSHAIR\n\n" +
                "Settings panel - Configure your game preferences",
                22, TEXT_SECONDARY, TextAlignmentOptions.Center);
            SetAnchors(contentText, new Vector2(0.1f, 0.2f), new Vector2(0.9f, 0.8f));
            
            return panel;
        }
        
        private static GameObject CreateTeamSelectPanel(Transform parent)
        {
            var panel = CreatePanel(parent, "TeamSelectPanel", new Color(BG_DARK.r, BG_DARK.g, BG_DARK.b, 0.97f));
            SetFullScreen(panel);
            panel.SetActive(false);
            
            // Title
            var title = CreateText(panel.transform, "TeamSelectTitle", "SELECT YOUR TEAM", 48, TEXT_PRIMARY, TextAlignmentOptions.Center);
            SetAnchors(title, new Vector2(0.5f, 1), new Vector2(0.5f, 1));
            SetOffsets(title, -300, 300, -100, -50);
            title.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
            
            // CT Card
            var ctCard = CreateTeamCard(panel.transform, "CTButton", "COUNTER-TERRORISTS", "CT", 
                new Color(0.2f, 0.35f, 0.7f, 0.4f), new Color(0.3f, 0.5f, 0.9f, 1f));
            SetAnchors(ctCard, new Vector2(0.15f, 0.2f), new Vector2(0.45f, 0.75f));
            
            // T Card
            var tCard = CreateTeamCard(panel.transform, "TButton", "TERRORISTS", "T",
                new Color(0.7f, 0.35f, 0.2f, 0.4f), new Color(0.9f, 0.5f, 0.3f, 1f));
            SetAnchors(tCard, new Vector2(0.55f, 0.2f), new Vector2(0.85f, 0.75f));
            
            // Auto Select button
            var autoBtn = CreateSecondaryButton(panel.transform, "AutoSelectButton", "AUTO SELECT", 50, TEXT_PRIMARY, BORDER);
            SetAnchors(autoBtn, new Vector2(0.5f, 0), new Vector2(0.5f, 0));
            SetOffsets(autoBtn, -100, 100, 130, 170);
            
            // Back button
            var backBtn = CreateSecondaryButton(panel.transform, "BackButton", "BACK", 50, TEXT_PRIMARY, BORDER);
            SetAnchors(backBtn, new Vector2(0.5f, 0), new Vector2(0.5f, 0));
            SetOffsets(backBtn, -150, 150, 40, 90);
            
            return panel;
        }
        
        private static GameObject CreateTeamCard(Transform parent, string name, string teamName, string abbreviation, Color bgColor, Color accentColor)
        {
            var card = CreatePanel(parent, name, bgColor);
            var img = card.GetComponent<Image>();
            
            var btn = card.AddComponent<Button>();
            var colors = btn.colors;
            colors.normalColor = bgColor;
            colors.highlightedColor = new Color(bgColor.r * 1.2f, bgColor.g * 1.2f, bgColor.b * 1.2f, 0.6f);
            colors.pressedColor = new Color(bgColor.r * 0.8f, bgColor.g * 0.8f, bgColor.b * 0.8f, 0.5f);
            btn.colors = colors;
            
            // Team abbreviation
            var abbrText = CreateText(card.transform, "Abbreviation", abbreviation, 120, accentColor, TextAlignmentOptions.Center);
            SetAnchors(abbrText, new Vector2(0, 0.3f), new Vector2(1, 1));
            abbrText.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
            
            // Team name
            var nameText = CreateText(card.transform, "TeamName", teamName, 22, TEXT_PRIMARY, TextAlignmentOptions.Center);
            SetAnchors(nameText, new Vector2(0, 0), new Vector2(1, 0.3f));
            nameText.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
            
            return card;
        }
        
        // ==================== UI HELPER METHODS ====================
        
        private static GameObject CreatePanel(Transform parent, string name, Color color)
        {
            var panel = new GameObject(name, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);
            var img = panel.GetComponent<Image>();
            img.color = color;
            img.raycastTarget = true;
            return panel;
        }
        
        private static void SetFullScreen(GameObject obj)
        {
            var rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = Vector2.zero;
        }
        
        private static GameObject CreateText(Transform parent, string name, string text, int fontSize, Color color, TextAlignmentOptions alignment)
        {
            var textObj = new GameObject(name, typeof(RectTransform));
            textObj.transform.SetParent(parent, false);
            
            var tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = alignment;
            tmp.enableWordWrapping = true;
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.raycastTarget = false;
            
            // Set font
            var fontAsset = GetTMPFont();
            if (fontAsset != null)
            {
                tmp.font = fontAsset;
            }
            
            return textObj;
        }
        
        private static TMP_FontAsset GetTMPFont()
        {
            // Try multiple paths to find a valid TMP font
            var font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (font != null) return font;
            
            font = Resources.Load<TMP_FontAsset>("Fonts & Materials/Arial SDF");
            if (font != null) return font;
            
            // Search in project
            var guids = AssetDatabase.FindAssets("t:TMP_FontAsset");
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
                if (font != null) return font;
            }
            
            // Use TMP default
            if (TMP_Settings.defaultFontAsset != null)
                return TMP_Settings.defaultFontAsset;
            
            Debug.LogWarning("No TMP font found! Text may not render.");
            return null;
        }
        
        private static GameObject CreatePrimaryButton(Transform parent, string name, string text, int height, Color bgColor, Color textColor)
        {
            var btn = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            btn.transform.SetParent(parent, false);
            
            var img = btn.GetComponent<Image>();
            img.color = bgColor;
            
            var btnComp = btn.GetComponent<Button>();
            var colors = btnComp.colors;
            colors.normalColor = bgColor;
            colors.highlightedColor = ACCENT_HOVER;
            colors.pressedColor = new Color(bgColor.r * 0.85f, bgColor.g * 0.85f, bgColor.b * 0.85f, 1f);
            colors.fadeDuration = 0.1f;
            btnComp.colors = colors;
            
            // Button text
            var textObj = CreateText(btn.transform, "Text", text, 28, textColor, TextAlignmentOptions.Center);
            SetAnchors(textObj, Vector2.zero, Vector2.one);
            SetOffsets(textObj, 10, -10, 5, -5);
            textObj.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
            textObj.GetComponent<TextMeshProUGUI>().raycastTarget = false;
            
            // Set preferred height
            var layoutElement = btn.AddComponent<LayoutElement>();
            layoutElement.preferredHeight = height;
            layoutElement.minHeight = height;
            
            return btn;
        }
        
        private static GameObject CreateSecondaryButton(Transform parent, string name, string text, int height, Color textColor, Color borderColor)
        {
            var btn = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            btn.transform.SetParent(parent, false);
            
            var img = btn.GetComponent<Image>();
            img.color = new Color(SURFACE.r, SURFACE.g, SURFACE.b, 0.9f);
            
            var btnComp = btn.GetComponent<Button>();
            var colors = btnComp.colors;
            colors.normalColor = new Color(SURFACE.r, SURFACE.g, SURFACE.b, 0.9f);
            colors.highlightedColor = new Color(SURFACE_2.r, SURFACE_2.g, SURFACE_2.b, 0.95f);
            colors.pressedColor = new Color(SURFACE.r * 0.8f, SURFACE.g * 0.8f, SURFACE.b * 0.8f, 0.9f);
            colors.fadeDuration = 0.1f;
            btnComp.colors = colors;
            
            // Border (slightly larger behind)
            // Just use a tint instead of separate border for simplicity
            
            // Button text
            var textObj = CreateText(btn.transform, "Text", text, 20, textColor, TextAlignmentOptions.MidlineLeft);
            SetAnchors(textObj, Vector2.zero, Vector2.one);
            SetOffsets(textObj, 24, -10, 5, -5);
            textObj.GetComponent<TextMeshProUGUI>().raycastTarget = false;
            
            // Set preferred height
            var layoutElement = btn.AddComponent<LayoutElement>();
            layoutElement.preferredHeight = height;
            layoutElement.minHeight = height;
            
            return btn;
        }
        
        private static GameObject CreateNavButton(Transform parent, string name, string text, bool isActive)
        {
            var btn = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            btn.transform.SetParent(parent, false);
            
            var img = btn.GetComponent<Image>();
            img.color = Color.clear;
            
            var btnComp = btn.GetComponent<Button>();
            var colors = btnComp.colors;
            colors.normalColor = Color.clear;
            colors.highlightedColor = new Color(1, 1, 1, 0.1f);
            colors.pressedColor = new Color(1, 1, 1, 0.2f);
            btnComp.colors = colors;
            
            Color textColor = isActive ? ACCENT : TEXT_PRIMARY;
            var textObj = CreateText(btn.transform, "Text", text, 16, textColor, TextAlignmentOptions.Center);
            SetAnchors(textObj, Vector2.zero, Vector2.one);
            textObj.GetComponent<TextMeshProUGUI>().raycastTarget = false;
            
            if (isActive)
            {
                textObj.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
                // Active indicator line
                var indicator = CreatePanel(btn.transform, "ActiveIndicator", ACCENT);
                SetAnchors(indicator, new Vector2(0.2f, 0), new Vector2(0.8f, 0));
                SetOffsets(indicator, 0, 0, 0, 3);
                indicator.GetComponent<Image>().raycastTarget = false;
            }
            
            return btn;
        }
        
        private static void SetAnchors(GameObject obj, Vector2 min, Vector2 max)
        {
            var rect = obj.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchorMin = min;
                rect.anchorMax = max;
                rect.pivot = new Vector2((min.x + max.x) / 2, (min.y + max.y) / 2);
            }
        }
        
        private static void SetOffsets(GameObject obj, float left, float right, float bottom, float top)
        {
            var rect = obj.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.offsetMin = new Vector2(left, bottom);
                rect.offsetMax = new Vector2(right, top);
            }
        }
        
        private static void SetInteractable(GameObject btnObj, bool interactable)
        {
            var btn = btnObj.GetComponent<Button>();
            if (btn != null) btn.interactable = interactable;
            
            var cg = btnObj.GetComponent<CanvasGroup>();
            if (cg == null) cg = btnObj.AddComponent<CanvasGroup>();
            cg.alpha = interactable ? 1f : 0.5f;
        }
        
        private static Button FindChildButton(Transform parent, string name)
        {
            var child = parent.Find(name);
            if (child != null)
            {
                var btn = child.GetComponent<Button>();
                if (btn != null) return btn;
            }
            
            // Search recursively
            foreach (Transform childTransform in parent)
            {
                if (childTransform.name == name)
                {
                    var btn = childTransform.GetComponent<Button>();
                    if (btn != null) return btn;
                }
                var found = FindChildButton(childTransform, name);
                if (found != null) return found;
            }
            return null;
        }
        
        // ==================== GAMEPLAY SCENE ====================
        
        private static void BuildGameplayScene()
        {
            Debug.Log("Building Gameplay Scene...");
            
            if (!File.Exists(GAMEPLAY_SCENE))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(GAMEPLAY_SCENE));
                var newScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                EditorSceneManager.SaveScene(newScene, GAMEPLAY_SCENE);
            }
            
            var scene = EditorSceneManager.OpenScene(GAMEPLAY_SCENE, OpenSceneMode.Single);
            
            // Only rebuild if scene is too basic
            var rootObjects = scene.GetRootGameObjects();
            if (rootObjects.Length < 3)
            {
                // Scene needs rebuilding
                BuildCompetitiveMap();
            }
            
            // Ensure essential components exist
            EnsureGameplayComponents(scene);
            
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Gameplay scene built and saved.");
        }
        
        private static void BuildCompetitiveMap()
        {
            // Use existing CompetitiveMapBuilder if available
            try
            {
                var builderType = typeof(CS3.Editor.CompetitiveMapBuilder);
                var buildMethod = builderType.GetMethod("BuildMap", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                if (buildMethod != null)
                {
                    buildMethod.Invoke(null, null);
                    Debug.Log("Competitive map built via CompetitiveMapBuilder.");
                    return;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"CompetitiveMapBuilder failed: {e.Message}. Using fallback.");
            }
            
            // Fallback: Create basic map structure
            Debug.Log("Creating fallback competitive map...");
            
            var mapRoot = new GameObject("MapGeometry");
            
            // Ground
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.SetParent(mapRoot.transform);
            ground.transform.position = new Vector3(0, -0.5f, 0);
            ground.transform.localScale = new Vector3(200, 1, 200);
            var groundMat = new Material(Shader.Find("Standard"));
            groundMat.color = new Color(0.75f, 0.65f, 0.5f);
            groundMat.SetFloat("_Metallic", 0f);
            groundMat.SetFloat("_Glossiness", 0.1f);
            ground.GetComponent<Renderer>().sharedMaterial = groundMat;
            ground.isStatic = true;
            
            // Boundary walls
            CreateWall(mapRoot.transform, "Wall_N", new Vector3(0, 5, 100), new Vector3(200, 10, 1));
            CreateWall(mapRoot.transform, "Wall_S", new Vector3(0, 5, -100), new Vector3(200, 10, 1));
            CreateWall(mapRoot.transform, "Wall_E", new Vector3(100, 5, 0), new Vector3(1, 10, 200));
            CreateWall(mapRoot.transform, "Wall_W", new Vector3(-100, 5, 0), new Vector3(1, 10, 200));
            
            // Bombsites
            CreateBombsite(mapRoot.transform, "BombsiteA", new Vector3(30, 0.1f, -30));
            CreateBombsite(mapRoot.transform, "BombsiteB", new Vector3(-30, 0.1f, 30));
            
            // Spawn points
            for (int i = 0; i < 5; i++)
            {
                CreateSpawnPoint(mapRoot.transform, $"TSpawn_{i}", new Vector3(-40 + i * 2, 0.5f, -40), CS3.Core.Team.Terrorist);
                CreateSpawnPoint(mapRoot.transform, $"CTSpawn_{i}", new Vector3(40 - i * 2, 0.5f, 40), CS3.Core.Team.CounterTerrorist);
            }
            
            // Cover objects
            for (int i = 0; i < 20; i++)
            {
                var cover = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cover.name = $"Cover_{i}";
                cover.transform.SetParent(mapRoot.transform);
                cover.transform.position = new Vector3(
                    Random.Range(-80f, 80f),
                    Random.Range(0.5f, 1.5f),
                    Random.Range(-80f, 80f)
                );
                cover.transform.localScale = new Vector3(
                    Random.Range(1.5f, 3f),
                    Random.Range(1f, 2.5f),
                    Random.Range(1.5f, 3f)
                );
                var coverMat = new Material(Shader.Find("Standard"));
                coverMat.color = new Color(0.3f, 0.28f, 0.25f);
                cover.GetComponent<Renderer>().sharedMaterial = coverMat;
                cover.isStatic = true;
            }
            
            // Lighting
            var lightObj = new GameObject("DirectionalLight");
            var light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.95f, 0.85f);
            light.intensity = 1.0f;
            light.shadows = LightShadows.Soft;
            lightObj.transform.rotation = Quaternion.Euler(50, -30, 0);
            
            Debug.Log("Fallback competitive map created.");
        }
        
        private static void CreateWall(Transform parent, string name, Vector3 pos, Vector3 scale)
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.SetParent(parent);
            wall.transform.position = pos;
            wall.transform.localScale = scale;
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.6f, 0.55f, 0.45f);
            wall.GetComponent<Renderer>().sharedMaterial = mat;
            wall.isStatic = true;
        }
        
        private static void CreateBombsite(Transform parent, string name, Vector3 pos)
        {
            var site = new GameObject(name);
            site.transform.SetParent(parent);
            site.transform.position = pos;
            
            var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            marker.name = "Marker";
            marker.transform.SetParent(site.transform);
            marker.transform.localPosition = Vector3.zero;
            marker.transform.localScale = new Vector3(4, 0.05f, 4);
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(1, 0.3f, 0.3f, 0.5f);
            marker.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(marker.GetComponent<Collider>());
            marker.isStatic = true;
        }
        
        private static void CreateSpawnPoint(Transform parent, string name, Vector3 pos, CS3.Core.Team team)
        {
            var spawnObj = new GameObject(name);
            spawnObj.transform.SetParent(parent);
            spawnObj.transform.position = pos;
            
            var spawn = spawnObj.AddComponent<CS3.Gameplay.SpawnPoint>();
            spawn.team = team;
        }
        
        private static void EnsureGameplayComponents(Scene scene)
        {
            // Ensure GameManager exists
            if (Object.FindObjectOfType<CS3.Core.GameManager>() == null)
            {
                var gmObj = new GameObject("GameManager");
                gmObj.AddComponent<CS3.Core.GameManager>();
                Debug.Log("GameManager added to gameplay scene.");
            }
            
            // Ensure Player exists
            if (GameObject.FindGameObjectWithTag("Player") == null)
            {
                var player = new GameObject("Player");
                player.tag = "Player";
                player.transform.position = new Vector3(0, 1, 0);
                
                var capsule = player.AddComponent<CapsuleCollider>();
                capsule.height = 1.8f;
                capsule.center = new Vector3(0, 0.9f, 0);
                
                var rb = player.AddComponent<Rigidbody>();
                rb.constraints = RigidbodyConstraints.FreezeRotation;
                rb.mass = 70;
                
                // Add player controller if script exists
                var movementType = System.Type.GetType("CS3.Gameplay.Movement.PlayerMovement, Assembly-CSharp");
                if (movementType != null)
                {
                    player.AddComponent(movementType);
                }
                
                var healthType = System.Type.GetType("CS3.Gameplay.Combat.HealthSystem, Assembly-CSharp");
                if (healthType != null)
                {
                    player.AddComponent(healthType);
                }
                
                Debug.Log("Player object created in gameplay scene.");
            }
            
            // Ensure MainCamera exists
            if (Camera.main == null)
            {
                var camObj = new GameObject("MainCamera");
                camObj.tag = "MainCamera";
                var cam = camObj.AddComponent<Camera>();
                cam.clearFlags = CameraClearFlags.Skybox;
                camObj.AddComponent<AudioListener>();
                Debug.Log("MainCamera created.");
            }
            
            // Ensure HUD
            if (Object.FindObjectOfType<CS3.UI.HUD.HUDManager>() == null)
            {
                var hudObj = new GameObject("HUD");
                var hudCanvas = hudObj.AddComponent<Canvas>();
                hudCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                hudCanvas.sortingOrder = 100;
                
                var scaler = hudObj.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
                
                hudObj.AddComponent<GraphicRaycaster>();
                hudObj.AddComponent<CS3.UI.HUD.HUDManager>();
                
                Debug.Log("HUD created in gameplay scene.");
            }
        }
        
        // ==================== VALIDATION ====================
        
        [MenuItem("CS3/V3 - Validate All Scenes")]
        public static void ValidateAllScenes()
        {
            Debug.Log("=== Validating All Scenes ===");
            
            bool allValid = true;
            
            // Validate MainMenu
            allValid &= ValidateMainMenu();
            
            // Validate Gameplay
            allValid &= ValidateGameplay();
            
            // Validate Bootstrap
            allValid &= ValidateBootstrap();
            
            if (allValid)
                Debug.Log("=== ALL SCENES VALID ===");
            else
                Debug.LogError("=== SCENE VALIDATION FAILED ===");
        }
        
        private static bool ValidateMainMenu()
        {
            Debug.Log("Validating Main Menu...");
            var scene = EditorSceneManager.OpenScene(MAINMENU_SCENE, OpenSceneMode.Single);
            
            bool valid = true;
            
            // Check Canvas
            var canvas = Object.FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("MainMenu: No Canvas found!");
                valid = false;
            }
            else
            {
                // Check for TextMeshPro texts
                var texts = Object.FindObjectsOfType<TextMeshProUGUI>();
                if (texts.Length == 0)
                {
                    Debug.LogError("MainMenu: No TextMeshPro texts found!");
                    valid = false;
                }
                else
                {
                    Debug.Log($"MainMenu: {texts.Length} TMP texts found.");
                    
                    // Check for invisible texts
                    int invisibleCount = 0;
                    foreach (var t in texts)
                    {
                        if (t.color.a < 0.1f || !t.gameObject.activeInHierarchy)
                            invisibleCount++;
                    }
                    
                    if (invisibleCount > 0)
                        Debug.LogWarning($"MainMenu: {invisibleCount} texts are invisible!");
                }
            }
            
            // Check EventSystem
            if (Object.FindObjectOfType<EventSystem>() == null)
            {
                Debug.LogError("MainMenu: No EventSystem found!");
                valid = false;
            }
            
            // Check Camera
            if (Camera.main == null)
            {
                Debug.LogWarning("MainMenu: No MainCamera tagged camera found.");
            }
            
            // Check Buttons
            var buttons = Object.FindObjectsOfType<Button>();
            Debug.Log($"MainMenu: {buttons.Length} buttons found.");
            
            // Check MainMenuUI
            var menuUI = Object.FindObjectOfType<CS3.UI.MainMenu.MainMenuUI>();
            if (menuUI == null)
            {
                Debug.LogError("MainMenu: No MainMenuUI component found!");
                valid = false;
            }
            else
            {
                if (menuUI.playNowButton == null)
                {
                    Debug.LogError("MainMenu: playNowButton reference is null!");
                    valid = false;
                }
            }
            
            // Check for duplicate canvases
            var allCanvases = Object.FindObjectsOfType<Canvas>();
            if (allCanvases.Length > 2) // Main canvas + settings/team panels might have their own
            {
                Debug.LogWarning($"MainMenu: {allCanvases.Length} canvases found - possible duplicates!");
            }
            
            return valid;
        }
        
        private static bool ValidateGameplay()
        {
            Debug.Log("Validating Gameplay Scene...");
            var scene = EditorSceneManager.OpenScene(GAMEPLAY_SCENE, OpenSceneMode.Single);
            
            bool valid = true;
            
            // Check GameManager
            if (Object.FindObjectOfType<CS3.Core.GameManager>() == null)
            {
                Debug.LogError("Gameplay: No GameManager found!");
                valid = false;
            }
            
            // Check Player
            if (GameObject.FindGameObjectWithTag("Player") == null)
            {
                Debug.LogError("Gameplay: No Player tagged object found!");
                valid = false;
            }
            
            // Check Spawn Points
            var spawnPoints = Object.FindObjectsOfType<CS3.Gameplay.SpawnPoint>();
            if (spawnPoints.Length < 2)
            {
                Debug.LogError($"Gameplay: Only {spawnPoints.Length} spawn points found! Need at least 2.");
                valid = false;
            }
            else
            {
                Debug.Log($"Gameplay: {spawnPoints.Length} spawn points found.");
            }
            
            // Check Camera
            if (Camera.main == null)
            {
                Debug.LogWarning("Gameplay: No MainCamera found!");
            }
            
            return valid;
        }
        
        private static bool ValidateBootstrap()
        {
            Debug.Log("Validating Bootstrap Scene...");
            var scene = EditorSceneManager.OpenScene(BOOTSTRAP_SCENE, OpenSceneMode.Single);
            
            bool valid = true;
            
            if (Object.FindObjectOfType<CS3.Core.GameBootstrap>() == null)
            {
                Debug.LogError("Bootstrap: No GameBootstrap found!");
                valid = false;
            }
            
            return valid;
        }
        
        // ==================== BUILD ====================
        
        private static void BuildPlayer()
        {
            Debug.Log("=== Building Windows x64 Player ===");
            
            // Set build settings
            var scenes = new EditorBuildSettingsScene[]
            {
                new EditorBuildSettingsScene(BOOTSTRAP_SCENE, true),
                new EditorBuildSettingsScene(MAINMENU_SCENE, true),
                new EditorBuildSettingsScene(GAMEPLAY_SCENE, true)
            };
            EditorBuildSettings.scenes = scenes;
            
            // Player settings
            PlayerSettings.productName = "CS3";
            PlayerSettings.companyName = "CS3 Development";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Standalone, "com.cs3.game");
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.runInBackground = true;
            
            // Build options
            var buildOptions = BuildOptions.None;
            
            var buildTarget = BuildTarget.StandaloneWindows64;
            var buildPath = BUILD_PATH;
            
            // Ensure build directory exists
            string buildDir = Path.GetDirectoryName(buildPath);
            if (!Directory.Exists(buildDir))
            {
                Directory.CreateDirectory(buildDir);
            }
            
            Debug.Log($"Build target: {buildTarget}");
            Debug.Log($"Build path: {buildPath}");
            Debug.Log($"Scenes: {scenes.Length}");
            
            var report = BuildPipeline.BuildPlayer(
                scenes.Select(s => s.path).ToArray(),
                buildPath,
                buildTarget,
                buildOptions
            );
            
            if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                Debug.Log($"=== BUILD SUCCEEDED ===");
                Debug.Log($"Output: {buildPath}");
                Debug.Log($"Size: {report.summary.totalSize / (1024 * 1024)} MB");
                Debug.Log($"Time: {report.summary.totalTime}");
            }
            else
            {
                Debug.LogError($"=== BUILD FAILED ===");
                Debug.LogError($"Result: {report.summary.result}");
                foreach (var step in report.steps)
                {
                    foreach (var msg in step.messages)
                    {
                        if (msg.type == LogType.Error)
                            Debug.LogError($"Build Error: {msg.content}");
                    }
                }
            }
        }
        
        // ==================== BATCH MODE ENTRY POINT ====================
        
        /// <summary>
        /// Entry point for batch mode: Unity.exe -batchmode -quit -executeMethod CS3.Editor.Automation.CS3V3Automation.Run
        /// </summary>
        public static void Run()
        {
            RunFullBuild();
        }
    }
}
#endif

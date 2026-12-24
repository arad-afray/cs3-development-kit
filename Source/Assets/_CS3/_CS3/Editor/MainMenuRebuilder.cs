#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.IO;

namespace CS3.Editor
{
    public class MainMenuRebuilder : EditorWindow
    {
        private const string SCENE_PATH = "Assets/_CS3/Scenes/Menu/MainMenu.unity";
        private const string FONT_PATH = "Assets/_CS3/UI/Fonts";
        
        [MenuItem("CS3/Rebuild Main Menu (V3 Professional)", false, 100)]
        public static void RebuildMainMenu()
        {
            Debug.Log("=== CS3 V3 Main Menu Rebuilder Started ===");
            
            // Step 1: Import TextMeshPro if needed
            if (!ImportTextMeshPro())
            {
                Debug.LogError("TextMeshPro import failed. Please import manually.");
                return;
            }
            
            // Step 2: Create font assets
            if (!CreateFontAssets())
            {
                Debug.LogError("Font asset creation failed.");
                return;
            }
            
            // Step 3: Load the scene
            if (!File.Exists(SCENE_PATH))
            {
                Debug.LogError($"Scene not found: {SCENE_PATH}");
                return;
            }
            
            var scene = EditorSceneManager.OpenScene(SCENE_PATH, OpenSceneMode.Single);
            
            // Step 4: Clean up old UI
            CleanupOldUI();
            
            // Step 5: Create new professional UI
            CreateProfessionalMainMenu();
            
            // Step 6: Save scene
            EditorSceneManager.SaveScene(scene);
            
            Debug.Log("=== Main Menu Rebuild Complete ===");
            EditorUtility.DisplayDialog("CS3 V3", "Main Menu rebuilt successfully!", "OK");
        }
        
        private static bool ImportTextMeshPro()
        {
            // Check if TMP is already imported
            var tmpSettings = Resources.Load<TMP_Settings>("TMP Settings");
            if (tmpSettings != null)
            {
                Debug.Log("TextMeshPro already imported.");
                return true;
            }
            
            // Import TMP Essential Resources
            Debug.Log("Importing TextMeshPro Essential Resources...");
            
            // Try to find the TMP package
            var packageInfo = UnityEditor.PackageManager.PackageInfo.FindForAssetPath("Packages/com.unity.textmeshpro");
            if (packageInfo == null)
            {
                // Add TMP package
                var request = UnityEditor.PackageManager.Client.Add("com.unity.textmeshpro");
                while (!request.IsCompleted)
                    System.Threading.Thread.Sleep(100);
                    
                if (request.Status == UnityEditor.PackageManager.StatusCode.Success)
                {
                    Debug.Log("TextMeshPro package added successfully.");
                    AssetDatabase.Refresh();
                    return true;
                }
                else
                {
                    Debug.LogError($"Failed to add TMP package: {request.Error?.message}");
                    return false;
                }
            }
            
            return true;
        }
        
        private static bool CreateFontAssets()
        {
            // Create font directory
            if (!Directory.Exists(FONT_PATH))
            {
                Directory.CreateDirectory(FONT_PATH);
                AssetDatabase.Refresh();
            }
            
            // Check if font asset already exists
            var fontAssetPath = $"{FONT_PATH}/LiberationSans SDF.asset";
            if (File.Exists(fontAssetPath))
            {
                Debug.Log("Font asset already exists.");
                return true;
            }
            
            // Try to find default TMP font
            var defaultFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (defaultFont != null)
            {
                Debug.Log("Using default TMP font.");
                return true;
            }
            
            // Create a simple font asset from system font
            Debug.Log("Creating font asset from system font...");
            
            var font = Font.CreateDynamicFontFromOSFont("Arial", 14);
            if (font == null)
            {
                Debug.LogWarning("Could not create font from OS. Will use fallback.");
                return true; // Continue anyway
            }
            
            Debug.Log("Font assets ready.");
            return true;
        }
        
        private static void CleanupOldUI()
        {
            Debug.Log("Cleaning up old UI elements...");
            
            // Find and destroy old Canvas objects
            var canvases = Object.FindObjectsOfType<Canvas>();
            foreach (var canvas in canvases)
            {
                if (canvas.gameObject.name != "EventSystem")
                {
                    Debug.Log($"Destroying old Canvas: {canvas.gameObject.name}");
                    Object.DestroyImmediate(canvas.gameObject);
                }
            }
            
            // Find and destroy old UI Manager
            var uiManagers = Object.FindObjectsOfType<CS3.UI.MainMenu.MainMenuUI>();
            foreach (var manager in uiManagers)
            {
                Debug.Log($"Destroying old MainMenuUI: {manager.gameObject.name}");
                Object.DestroyImmediate(manager.gameObject);
            }
            
            // Destroy MainPanel, SettingsPanel, TeamSelectPanel if they exist at root
            var mainPanel = GameObject.Find("MainPanel");
            if (mainPanel != null && mainPanel.transform.parent == null)
            {
                Object.DestroyImmediate(mainPanel);
            }
            
            var settingsPanel = GameObject.Find("SettingsPanel");
            if (settingsPanel != null && settingsPanel.transform.parent == null)
            {
                Object.DestroyImmediate(settingsPanel);
            }
            
            var teamPanel = GameObject.Find("TeamSelectPanel");
            if (teamPanel != null && teamPanel.transform.parent == null)
            {
                Object.DestroyImmediate(teamPanel);
            }
            
            Debug.Log("Old UI cleanup complete.");
        }
        
        private static void CreateProfessionalMainMenu()
        {
            Debug.Log("Creating professional main menu...");
            
            // Colors
            Color bgColor = new Color(0.035f, 0.051f, 0.071f, 1f); // #090D12
            Color surfaceColor = new Color(0.067f, 0.094f, 0.125f, 1f); // #111820
            Color accentColor = new Color(1f, 0.616f, 0.208f, 1f); // #FF9D35
            Color textColor = new Color(0.957f, 0.965f, 0.973f, 1f); // #F4F6F8
            Color secondaryTextColor = new Color(0.553f, 0.6f, 0.651f, 1f); // #8D99A6
            Color borderColor = new Color(0.173f, 0.216f, 0.259f, 1f); // #2C3742
            
            // Find or create MainCamera
            var mainCamera = GameObject.Find("MainCamera");
            if (mainCamera == null)
            {
                mainCamera = new GameObject("MainCamera");
                var cam = mainCamera.AddComponent<Camera>();
                cam.clearFlags = CameraClearFlags.Skybox;
                cam.cullingMask = ~0;
                cam.backgroundColor = bgColor;
                mainCamera.AddComponent<AudioListener>();
            }
            
            // Create MainCanvas
            var canvasGo = new GameObject("MainCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;
            
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            
            canvasGo.AddComponent<GraphicRaycaster>();
            
            // Create EventSystem if not exists
            if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
            
            // === BACKGROUND ===
            var bgPanel = CreatePanel(canvasGo.transform, "BackgroundPanel", bgColor);
            SetAnchors(bgPanel, new Vector2(0, 0), new Vector2(1, 1));
            
            // Gradient overlay on left side (for text readability)
            var gradientOverlay = CreatePanel(bgPanel.transform, "GradientOverlay", new Color(0, 0, 0, 0.7f));
            SetAnchors(gradientOverlay, new Vector2(0, 0), new Vector2(0.55f, 1));
            
            // === TOP NAVIGATION BAR ===
            var topBar = CreatePanel(canvasGo.transform, "TopBar", surfaceColor);
            SetAnchors(topBar, new Vector2(0, 1), new Vector2(1, 1));
            SetOffsets(topBar, 0, 0, 0, -88);
            
            // Logo (text-based for now)
            var logo = CreateTMPText(topBar.transform, "Logo", "CS3", 48, accentColor);
            SetAnchors(logo, new Vector2(0, 0.5f), new Vector2(0, 0.5f));
            SetOffsets(logo, 40, 200, -24, 24);
            var logoTMP = logo.GetComponent<TextMeshProUGUI>();
            if (logoTMP != null) logoTMP.fontStyle = FontStyles.Bold;
            
            // Navigation buttons
            var navItems = new string[] { "HOME", "PLAY", "OPERATORS", "INVENTORY", "SETTINGS" };
            float navStartX = 300;
            for (int i = 0; i < navItems.Length; i++)
            {
                var navBtn = CreateNavButton(topBar.transform, navItems[i], i == 0, textColor, accentColor);
                SetAnchors(navBtn, new Vector2(0, 0.5f), new Vector2(0, 0.5f));
                SetOffsets(navBtn, navStartX + i * 160, navStartX + i * 160 + 140, -30, 30);
            }
            
            // Version info on right
            var versionText = CreateTMPText(topBar.transform, "VersionText", "V3.0.0", 16, secondaryTextColor);
            SetAnchors(versionText, new Vector2(1, 0.5f), new Vector2(1, 0.5f));
            SetOffsets(versionText, -120, -10, -12, 12);
            
            // === MAIN PANEL (Left Side) ===
            var mainPanel = CreatePanel(canvasGo.transform, "MainPanel", Color.clear);
            SetAnchors(mainPanel, new Vector2(0, 0), new Vector2(0.45f, 1f));
            SetOffsets(mainPanel, 96, 0, 100, 0);
            
            // Title
            var titleText = CreateTMPText(mainPanel.transform, "Title", "CS3", 100, textColor);
            SetAnchors(titleText, new Vector2(0, 1), new Vector2(0, 1));
            SetOffsets(titleText, 0, 400, -340, -240);
            var titleTMP = titleText.GetComponent<TextMeshProUGUI>();
            if (titleTMP != null) titleTMP.fontStyle = FontStyles.Bold;
            
            // Subtitle
            var subtitleText = CreateTMPText(mainPanel.transform, "Subtitle", "TACTICAL OPERATIONS", 28, accentColor);
            SetAnchors(subtitleText, new Vector2(0, 1), new Vector2(0, 1));
            SetOffsets(subtitleText, 0, 400, -200, -170);
            
            // Description
            var descText = CreateTMPText(mainPanel.transform, "Description", 
                "Experience the next generation of tactical\nshooter gameplay with advanced weapons,\nteam tactics, and competitive matches.", 
                18, secondaryTextColor);
            SetAnchors(descText, new Vector2(0, 1), new Vector2(0, 1));
            SetOffsets(descText, 0, 500, -150, -70);
            
            // === BUTTONS ===
            float buttonY = -180;
            float buttonHeight = 76;
            float buttonSpacing = 12;
            float subButtonHeight = 56;
            
            // PLAY NOW Button (Primary)
            var playNowBtn = CreatePrimaryButton(mainPanel.transform, "PlayNowButton", "PLAY NOW", 30, accentColor, new Color(0.035f, 0.051f, 0.071f, 1f));
            SetAnchors(playNowBtn, new Vector2(0, 1), new Vector2(0, 1));
            SetOffsets(playNowBtn, 0, 380, buttonY, buttonY + buttonHeight);
            buttonY -= (buttonHeight + buttonSpacing);
            
            // OFFLINE MATCH Button
            var offlineBtn = CreateSecondaryButton(mainPanel.transform, "OfflineButton", "OFFLINE MATCH", 24, textColor, borderColor);
            SetAnchors(offlineBtn, new Vector2(0, 1), new Vector2(0, 1));
            SetOffsets(offlineBtn, 0, 380, buttonY, buttonY + subButtonHeight);
            buttonY -= (subButtonHeight + buttonSpacing);
            
            // TRAINING Button (Coming Soon)
            var trainingBtn = CreateSecondaryButton(mainPanel.transform, "TrainingButton", "TRAINING", 24, secondaryTextColor, borderColor);
            SetAnchors(trainingBtn, new Vector2(0, 1), new Vector2(0, 1));
            SetOffsets(trainingBtn, 0, 380, buttonY, buttonY + subButtonHeight);
            var trainingImg = trainingBtn.GetComponent<Image>();
            if (trainingImg != null) trainingImg.color = new Color(surfaceColor.r, surfaceColor.g, surfaceColor.b, 0.5f);
            // Add "Coming Soon" text
            var comingSoon = CreateTMPText(trainingBtn.transform, "ComingSoon", "COMING SOON", 12, secondaryTextColor);
            SetAnchors(comingSoon, new Vector2(1, 0.5f), new Vector2(1, 0.5f));
            SetOffsets(comingSoon, -120, -10, -10, 10);
            buttonY -= (subButtonHeight + buttonSpacing);
            
            // SETTINGS Button
            var settingsBtn = CreateSecondaryButton(mainPanel.transform, "SettingsButton", "SETTINGS", 24, textColor, borderColor);
            SetAnchors(settingsBtn, new Vector2(0, 1), new Vector2(0, 1));
            SetOffsets(settingsBtn, 0, 380, buttonY, buttonY + subButtonHeight);
            buttonY -= (subButtonHeight + buttonSpacing);
            
            // EXIT Button
            var exitBtn = CreateSecondaryButton(mainPanel.transform, "ExitButton", "EXIT GAME", 24, new Color(0.878f, 0.322f, 0.322f, 1f), borderColor);
            SetAnchors(exitBtn, new Vector2(0, 1), new Vector2(0, 1));
            SetOffsets(exitBtn, 0, 380, buttonY, buttonY + subButtonHeight);
            
            // === RIGHT SIDE - Character Showcase Area ===
            var showcasePanel = CreatePanel(canvasGo.transform, "ShowcasePanel", Color.clear);
            SetAnchors(showcasePanel, new Vector2(0.45f, 0), new Vector2(1, 1));
            
            // Placeholder for 3D character (will be added later)
            var placeholderText = CreateTMPText(showcasePanel.transform, "CharacterPlaceholder", 
                "3D CHARACTER\nSHOWCASE\nAREA", 
                36, new Color(1, 1, 1, 0.3f));
            SetAnchors(placeholderText, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
            SetOffsets(placeholderText, -150, 150, -60, 60);
            var placeholderTMP = placeholderText.GetComponent<TextMeshProUGUI>();
            if (placeholderTMP != null)
            {
                placeholderTMP.alignment = TextAlignmentOptions.Center;
            }
            
            // === BOTTOM STATUS BAR ===
            var bottomBar = CreatePanel(canvasGo.transform, "BottomBar", new Color(surfaceColor.r, surfaceColor.g, surfaceColor.b, 0.9f));
            SetAnchors(bottomBar, new Vector2(0, 0), new Vector2(1, 0));
            SetOffsets(bottomBar, 0, 0, 0, 56);
            
            var statusText = CreateTMPText(bottomBar.transform, "StatusText", 
                "CS3 V3.0.0  |  Build 2026.12.24  |  OFFLINE MODE  |  © 2026 CS3 Development Team", 
                14, secondaryTextColor);
            SetAnchors(statusText, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
            SetOffsets(statusText, -400, 400, -12, 12);
            
            // === ADD MainMenuUI Component ===
            var menuManagerGo = new GameObject("MainMenuManager");
            var menuManager = menuManagerGo.AddComponent<CS3.UI.MainMenu.MainMenuUI>();
            
            // Connect references
            menuManager.mainPanel = mainPanel;
            
            // Create settings panel (hidden by default)
            var settingsPanel = CreateSettingsPanel(canvasGo.transform, surfaceColor, textColor, accentColor, secondaryTextColor, borderColor);
            menuManager.settingsPanel = settingsPanel;
            
            // Create team select panel (hidden by default)
            var teamSelectPanel = CreateTeamSelectPanel(canvasGo.transform, surfaceColor, textColor, accentColor, secondaryTextColor, borderColor);
            menuManager.teamSelectPanel = teamSelectPanel;
            
            // Connect button references
            var playNowBtnComp = playNowBtn.GetComponent<Button>();
            var offlineBtnComp = offlineBtn.GetComponent<Button>();
            var settingsBtnComp = settingsBtn.GetComponent<Button>();
            var exitBtnComp = exitBtn.GetComponent<Button>();
            
            if (playNowBtnComp != null) menuManager.playNowButton = playNowBtnComp;
            if (offlineBtnComp != null) menuManager.offlineButton = offlineBtnComp;
            if (settingsBtnComp != null) menuManager.settingsButton = settingsBtnComp;
            if (exitBtnComp != null) menuManager.quitButton = exitBtnComp;
            
            Debug.Log("Professional main menu created successfully!");
        }
        
        private static GameObject CreatePanel(Transform parent, string name, Color color)
        {
            var panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            panel.AddComponent<RectTransform>();
            var img = panel.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return panel;
        }
        
        private static GameObject CreateTMPText(Transform parent, string name, string text, int fontSize, Color color)
        {
            var textGo = new GameObject(name);
            textGo.transform.SetParent(parent, false);
            textGo.AddComponent<RectTransform>();
            
            var tmp = textGo.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
            tmp.enableWordWrapping = true;
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.raycastTarget = false;
            
            // Try to set font
            var fontAsset = GetDefaultFontAsset();
            if (fontAsset != null)
            {
                tmp.font = fontAsset;
            }
            
            return textGo;
        }
        
        private static TMP_FontAsset GetDefaultFontAsset()
        {
            // Try to load from Resources
            var font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (font != null) return font;
            
            // Try to find in project
            var guids = AssetDatabase.FindAssets("t:TMP_FontAsset");
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.Contains("LiberationSans") || path.Contains("Arial") || path.Contains("Default"))
                {
                    return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
                }
            }
            
            // Use TMP default
            return TMP_Settings.defaultFontAsset;
        }
        
        private static GameObject CreateNavButton(Transform parent, string text, bool isActive, Color normalColor, Color activeColor)
        {
            var btn = new GameObject($"NavButton_{text}");
            btn.transform.SetParent(parent, false);
            btn.AddComponent<RectTransform>();
            
            var img = btn.AddComponent<Image>();
            img.color = Color.clear;
            
            var btnComp = btn.AddComponent<Button>();
            var colors = btnComp.colors;
            colors.normalColor = Color.clear;
            colors.highlightedColor = new Color(1, 1, 1, 0.1f);
            colors.pressedColor = new Color(1, 1, 1, 0.2f);
            btnComp.colors = colors;
            
            var textGo = CreateTMPText(btn.transform, "Text", text, 18, isActive ? activeColor : normalColor);
            SetAnchors(textGo, new Vector2(0, 0), new Vector2(1, 1));
            var textTMP = textGo.GetComponent<TextMeshProUGUI>();
            if (textTMP != null)
            {
                textTMP.alignment = TextAlignmentOptions.Center;
                if (isActive) textTMP.fontStyle = FontStyles.Bold;
            }
            
            // Underline for active
            if (isActive)
            {
                var underline = CreatePanel(btn.transform, "Underline", activeColor);
                SetAnchors(underline, new Vector2(0, 0), new Vector2(1, 0));
                SetOffsets(underline, 10, -10, 0, 3);
            }
            
            return btn;
        }
        
        private static GameObject CreatePrimaryButton(Transform parent, string name, string text, int fontSize, Color bgColor, Color textColor)
        {
            var btn = new GameObject(name);
            btn.transform.SetParent(parent, false);
            btn.AddComponent<RectTransform>();
            
            var img = btn.AddComponent<Image>();
            img.color = bgColor;
            
            var btnComp = btn.AddComponent<Button>();
            var colors = btnComp.colors;
            colors.normalColor = bgColor;
            colors.highlightedColor = new Color(bgColor.r * 1.1f, bgColor.g * 1.1f, bgColor.b * 1.1f, 1f);
            colors.pressedColor = new Color(bgColor.r * 0.9f, bgColor.g * 0.9f, bgColor.b * 0.9f, 1f);
            btnComp.colors = colors;
            
            var textGo = CreateTMPText(btn.transform, "Text", text, fontSize, textColor);
            SetAnchors(textGo, new Vector2(0, 0), new Vector2(1, 1));
            var textTMP = textGo.GetComponent<TextMeshProUGUI>();
            if (textTMP != null)
            {
                textTMP.alignment = TextAlignmentOptions.Center;
                textTMP.fontStyle = FontStyles.Bold;
            }
            
            return btn;
        }
        
        private static GameObject CreateSecondaryButton(Transform parent, string name, string text, int fontSize, Color textColor, Color borderColor)
        {
            var btn = new GameObject(name);
            btn.transform.SetParent(parent, false);
            btn.AddComponent<RectTransform>();
            
            var img = btn.AddComponent<Image>();
            img.color = new Color(0.067f, 0.094f, 0.125f, 0.8f);
            
            var btnComp = btn.AddComponent<Button>();
            var colors = btnComp.colors;
            colors.normalColor = new Color(0.067f, 0.094f, 0.125f, 0.8f);
            colors.highlightedColor = new Color(0.1f, 0.14f, 0.18f, 0.9f);
            colors.pressedColor = new Color(0.05f, 0.07f, 0.1f, 0.9f);
            btnComp.colors = colors;
            
            // Border
            var border = CreatePanel(btn.transform, "Border", borderColor);
            SetAnchors(border, new Vector2(0, 0), new Vector2(1, 1));
            var borderImg = border.GetComponent<Image>();
            if (borderImg != null)
            {
                borderImg.type = Image.Type.Sliced;
                borderImg.pixelsPerUnitMultiplier = 1;
            }
            
            // Inner content area
            var inner = CreatePanel(btn.transform, "Inner", Color.clear);
            SetAnchors(inner, new Vector2(0, 0), new Vector2(1, 1));
            SetOffsets(inner, 2, -2, 2, -2);
            
            var textGo = CreateTMPText(inner.transform, "Text", text, fontSize, textColor);
            SetAnchors(textGo, new Vector2(0, 0), new Vector2(1, 1));
            SetOffsets(textGo, 20, -20, 0, 0);
            var textTMP = textGo.GetComponent<TextMeshProUGUI>();
            if (textTMP != null) textTMP.alignment = TextAlignmentOptions.MidlineLeft;
            
            return btn;
        }
        
        private static GameObject CreateSettingsPanel(Transform parent, Color surfaceColor, Color textColor, Color accentColor, Color secondaryTextColor, Color borderColor)
        {
            var panel = CreatePanel(parent, "SettingsPanel", new Color(0.035f, 0.051f, 0.071f, 0.95f));
            SetAnchors(panel, new Vector2(0, 0), new Vector2(1, 1));
            panel.SetActive(false);
            
            // Title
            var title = CreateTMPText(panel.transform, "SettingsTitle", "SETTINGS", 48, textColor);
            SetAnchors(title, new Vector2(0.5f, 1), new Vector2(0.5f, 1));
            SetOffsets(title, -200, 200, -100, -50);
            var titleTMP = title.GetComponent<TextMeshProUGUI>();
            if (titleTMP != null)
            {
                titleTMP.alignment = TextAlignmentOptions.Center;
                titleTMP.fontStyle = FontStyles.Bold;
            }
            
            // Content area
            var content = CreatePanel(panel.transform, "Content", surfaceColor);
            SetAnchors(content, new Vector2(0.2f, 0.15f), new Vector2(0.8f, 0.85f));
            
            // Settings options placeholder
            var settingsText = CreateTMPText(content.transform, "SettingsList", 
                "GRAPHICS\n  Resolution: 1920x1080\n  Quality: High\n  Fullscreen: On\n\n" +
                "AUDIO\n  Master Volume: 100%\n  Music Volume: 80%\n  Effects Volume: 100%\n\n" +
                "CONTROLS\n  Mouse Sensitivity: 2.5\n  FOV: 90°",
                18, textColor);
            SetAnchors(settingsText, new Vector2(0.1f, 0.1f), new Vector2(0.9f, 0.9f));
            
            // Back button
            var backBtn = CreateSecondaryButton(panel.transform, "BackButton", "BACK", 24, textColor, borderColor);
            SetAnchors(backBtn, new Vector2(0.5f, 0), new Vector2(0.5f, 0));
            SetOffsets(backBtn, -150, 150, 30, 80);
            
            return panel;
        }
        
        private static GameObject CreateTeamSelectPanel(Transform parent, Color surfaceColor, Color textColor, Color accentColor, Color secondaryTextColor, Color borderColor)
        {
            var panel = CreatePanel(parent, "TeamSelectPanel", new Color(0.035f, 0.051f, 0.071f, 0.95f));
            SetAnchors(panel, new Vector2(0, 0), new Vector2(1, 1));
            panel.SetActive(false);
            
            // Title
            var title = CreateTMPText(panel.transform, "TeamSelectTitle", "SELECT TEAM", 48, textColor);
            SetAnchors(title, new Vector2(0.5f, 1), new Vector2(0.5f, 1));
            SetOffsets(title, -250, 250, -100, -50);
            var titleTMP = title.GetComponent<TextMeshProUGUI>();
            if (titleTMP != null)
            {
                titleTMP.alignment = TextAlignmentOptions.Center;
                titleTMP.fontStyle = FontStyles.Bold;
            }
            
            // CT Button
            var ctBtn = CreateSecondaryButton(panel.transform, "CTButton", "COUNTER-TERRORISTS", 28, textColor, borderColor);
            SetAnchors(ctBtn, new Vector2(0.15f, 0.3f), new Vector2(0.45f, 0.7f));
            var ctImg = ctBtn.GetComponent<Image>();
            if (ctImg != null) ctImg.color = new Color(0.2f, 0.4f, 0.8f, 0.3f);
            
            // T Button
            var tBtn = CreateSecondaryButton(panel.transform, "TButton", "TERRORISTS", 28, textColor, borderColor);
            SetAnchors(tBtn, new Vector2(0.55f, 0.3f), new Vector2(0.85f, 0.7f));
            var tImg = tBtn.GetComponent<Image>();
            if (tImg != null) tImg.color = new Color(0.8f, 0.4f, 0.2f, 0.3f);
            
            // Back button
            var backBtn = CreateSecondaryButton(panel.transform, "BackButton", "BACK", 24, textColor, borderColor);
            SetAnchors(backBtn, new Vector2(0.5f, 0), new Vector2(0.5f, 0));
            SetOffsets(backBtn, -150, 150, 30, 80);
            
            return panel;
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
    }
}
#endif

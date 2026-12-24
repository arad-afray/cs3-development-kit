using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.IO;

namespace CS3.Editor
{
    public class V3MenuBuilder
    {
        // Colors
        static Color BG = new Color(9f/255, 13f/255, 18f/255, 1f);           // #090D12
        static Color Surface = new Color(17f/255, 24f/255, 32f/255, 1f);    // #111820
        static Color Surface2 = new Color(25f/255, 35f/255, 45f/255, 1f);   // #19232D
        static Color Accent = new Color(255f/255, 157f/255, 53f/255, 1f);   // #FF9D35
        static Color AccentHover = new Color(255f/255, 182f/255, 92f/255, 1f);
        static Color TextPrimary = new Color(244f/255, 246f/255, 248f/255, 1f);
        static Color TextSecondary = new Color(141f/255, 153f/255, 166f/255, 1f);
        static Color Border = new Color(44f/255, 55f/255, 66f/255, 1f);
        static Color Success = new Color(67f/255, 201f/255, 139f/255, 1f);
        static Color Error = new Color(224f/255, 82f/255, 82f/255, 1f);

        [MenuItem("CS3/V3 - Build Professional Menu")]
        public static void BuildProfessionalMenu()
        {
            Debug.Log("=== V3 Professional Menu Builder ===");

            // Backup existing scene
            string scenePath = "Assets/_CS3/Scenes/Menu/MainMenu.unity";
            if (File.Exists(scenePath))
            {
                string backupPath = scenePath + ".backup_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
                File.Copy(scenePath, backupPath, true);
                Debug.Log("Backup: " + backupPath);
            }

            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            // Delete all root objects
            foreach (var obj in scene.GetRootGameObjects())
                Object.DestroyImmediate(obj);

            // === CAMERA ===
            var camGo = new GameObject("MainCamera");
            var cam = camGo.AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = BG;
            cam.depth = -1;
            camGo.AddComponent<AudioListener>();

            // === EVENT SYSTEM ===
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();

            // === CANVAS ===
            var canvasGo = new GameObject("MainCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            // === BACKGROUND ===
            var bg = CreatePanel(canvasGo.transform, "Background", BG);
            StretchFull(bg);

            // === TOP BAR ===
            var topBar = CreatePanel(canvasGo.transform, "TopBar", new Color(Surface.r, Surface.g, Surface.b, 0.9f));
            var topRect = topBar.GetComponent<RectTransform>();
            topRect.anchorMin = new Vector2(0, 1);
            topRect.anchorMax = new Vector2(1, 1);
            topRect.pivot = new Vector2(0.5f, 1);
            topRect.sizeDelta = new Vector2(0, 88);
            topRect.anchoredPosition = Vector2.zero;

            // Logo text
            var logo = CreateText(topBar.transform, "Logo", "CS3", 36, Accent, FontStyle.Bold);
            SetRect(logo, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(180, -44), new Vector2(180, 60));

            // Nav buttons in top bar
            string[] navItems = { "HOME", "PLAY", "INVENTORY", "OPERATORS", "SETTINGS" };
            float navX = 400;
            foreach (var item in navItems)
            {
                var navText = CreateText(topBar.transform, "Nav_" + item, item, 18, TextSecondary, FontStyle.Normal);
                SetRect(navText, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(navX, -44), new Vector2(120, 40));
                navX += 140;
            }

            // Version in top right
            var verTop = CreateText(topBar.transform, "VersionTop", "V3.0.0", 16, TextSecondary, FontStyle.Normal);
            SetRect(verTop, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-100, -44), new Vector2(120, 40));

            // === LEFT PANEL (Main content area) ===
            var leftPanel = new GameObject("MainPanel");
            leftPanel.transform.SetParent(canvasGo.transform);
            leftPanel.AddComponent<RectTransform>();

            var lpRect = leftPanel.GetComponent<RectTransform>();
            lpRect.anchorMin = new Vector2(0, 0);
            lpRect.anchorMax = new Vector2(0.45f, 1);
            lpRect.offsetMin = new Vector2(96, 144);
            lpRect.offsetMax = new Vector2(0, -88);

            // CS3 Title
            var title = CreateText(leftPanel.transform, "Title", "CS3", 110, Accent, FontStyle.Bold);
            SetRect(title, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, -80), new Vector2(520, 160));

            // Subtitle
            var subtitle = CreateText(leftPanel.transform, "Subtitle", "TACTICAL OPERATIONS", 28, TextSecondary, FontStyle.Normal);
            SetRect(subtitle, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, -210), new Vector2(520, 50));

            // Description
            var desc = CreateText(leftPanel.transform, "Description", "COMPETITIVE TACTICAL SHOOTER\nExperience tactical warfare like never before.", 18, TextSecondary, FontStyle.Normal);
            SetRect(desc, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, -280), new Vector2(520, 80));
            desc.GetComponent<Text>().alignment = TextAnchor.UpperLeft;

            // === BUTTONS ===
            float btnY = -380;
            float btnSpacing = 76;

            // PLAY NOW button (accent color)
            var playBtn = CreateButton(leftPanel.transform, "PlayNowButton", "PLAY NOW", 30, Accent, BG, FontStyle.Bold);
            SetRect(playBtn, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(190, btnY), new Vector2(380, 76));
            btnY -= btnSpacing + 12;

            // OFFLINE MATCH button
            var offlineBtn = CreateButton(leftPanel.transform, "OfflineButton", "OFFLINE MATCH", 24, Surface2, TextPrimary, FontStyle.Bold);
            SetRect(offlineBtn, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(190, btnY), new Vector2(380, 56));
            btnY -= btnSpacing;

            // TRAINING button (disabled - coming soon)
            var trainingBtn = CreateButton(leftPanel.transform, "TrainingButton", "TRAINING  [COMING SOON]", 24, Surface2, TextSecondary, FontStyle.Normal);
            SetRect(trainingBtn, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(190, btnY), new Vector2(380, 56));
            trainingBtn.GetComponent<Button>().interactable = false;
            btnY -= btnSpacing;

            // SETTINGS button
            var settingsBtn = CreateButton(leftPanel.transform, "SettingsButton", "SETTINGS", 24, Surface2, TextPrimary, FontStyle.Bold);
            SetRect(settingsBtn, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(190, btnY), new Vector2(380, 56));
            btnY -= btnSpacing;

            // EXIT GAME button
            var exitBtn = CreateButton(leftPanel.transform, "ExitButton", "EXIT GAME", 24, new Color(80f/255, 30f/255, 30f/255, 1f), TextPrimary, FontStyle.Bold);
            SetRect(exitBtn, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(190, btnY), new Vector2(380, 56));

            // === FOOTER ===
            var footer = CreatePanel(canvasGo.transform, "Footer", Surface);
            var footerRect = footer.GetComponent<RectTransform>();
            footerRect.anchorMin = new Vector2(0, 0);
            footerRect.anchorMax = new Vector2(1, 0);
            footerRect.pivot = new Vector2(0.5f, 0);
            footerRect.sizeDelta = new Vector2(0, 56);
            footerRect.anchoredPosition = Vector2.zero;

            var footerText = CreateText(footer.transform, "FooterText", "CS3 V3.0.0  |  DEVELOPMENT BUILD  |  " + System.DateTime.Now.ToString("yyyy-MM-dd"), 14, TextSecondary, FontStyle.Normal);
            StretchFull(footerText);
            footerText.GetComponent<Text>().alignment = TextAnchor.MiddleCenter;

            // === SETTINGS PANEL (hidden by default) ===
            var settingsPanel = CreatePanel(canvasGo.transform, "SettingsPanel", new Color(BG.r, BG.g, BG.b, 0.95f));
            StretchFull(settingsPanel);
            settingsPanel.SetActive(false);

            // Settings title
            var settingsTitle = CreateText(settingsPanel.transform, "SettingsTitle", "SETTINGS", 48, TextPrimary, FontStyle.Bold);
            SetRect(settingsTitle, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -80), new Vector2(400, 80));

            // Settings content area
            var settingsContent = CreatePanel(settingsPanel.transform, "SettingsContent", Surface);
            SetRect(settingsContent, new Vector2(0.2f, 0.2f), new Vector2(0.8f, 0.8f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            // Sensitivity
            float sy = 200;
            var sensLabel = CreateText(settingsContent.transform, "SensLabel", "MOUSE SENSITIVITY", 20, TextPrimary, FontStyle.Normal);
            SetRect(sensLabel, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(50, -sy), new Vector2(300, 40));
            sensLabel.GetComponent<Text>().alignment = TextAnchor.MiddleLeft;

            var sensSlider = CreateSlider(settingsContent.transform, "SensitivitySlider", 0.1f, 10f, 2.5f);
            SetRect(sensSlider, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(400, -sy - 5), new Vector2(300, 30));
            sy += 60;

            // FOV
            var fovLabel = CreateText(settingsContent.transform, "FovLabel", "FIELD OF VIEW", 20, TextPrimary, FontStyle.Normal);
            SetRect(fovLabel, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(50, -sy), new Vector2(300, 40));
            fovLabel.GetComponent<Text>().alignment = TextAnchor.MiddleLeft;

            var fovSlider = CreateSlider(settingsContent.transform, "FovSlider", 60f, 120f, 90f);
            SetRect(fovSlider, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(400, -sy - 5), new Vector2(300, 30));
            sy += 60;

            // Volume
            var volLabel = CreateText(settingsContent.transform, "VolLabel", "MASTER VOLUME", 20, TextPrimary, FontStyle.Normal);
            SetRect(volLabel, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(50, -sy), new Vector2(300, 40));
            volLabel.GetComponent<Text>().alignment = TextAnchor.MiddleLeft;

            var volSlider = CreateSlider(settingsContent.transform, "VolumeSlider", 0f, 1f, 0.8f);
            SetRect(volSlider, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(400, -sy - 5), new Vector2(300, 30));
            sy += 60;

            // Fullscreen
            var fsLabel = CreateText(settingsContent.transform, "FsLabel", "FULLSCREEN", 20, TextPrimary, FontStyle.Normal);
            SetRect(fsLabel, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(50, -sy), new Vector2(300, 40));
            fsLabel.GetComponent<Text>().alignment = TextAnchor.MiddleLeft;

            var fsToggle = CreateToggle(settingsContent.transform, "FullscreenToggle", true);
            SetRect(fsToggle, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(400, -sy), new Vector2(200, 40));
            sy += 80;

            // Apply and Back buttons in settings
            var applyBtn = CreateButton(settingsContent.transform, "ApplyButton", "APPLY", 22, Accent, BG, FontStyle.Bold);
            SetRect(applyBtn, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(250, 60), new Vector2(200, 50));

            var settingsBackBtn = CreateButton(settingsContent.transform, "BackButton", "BACK", 22, Surface2, TextPrimary, FontStyle.Bold);
            SetRect(settingsBackBtn, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(500, 60), new Vector2(200, 50));

            // === TEAM SELECT PANEL (hidden by default) ===
            var teamPanel = CreatePanel(canvasGo.transform, "TeamSelectPanel", new Color(BG.r, BG.g, BG.b, 0.95f));
            StretchFull(teamPanel);
            teamPanel.SetActive(false);

            var teamTitle = CreateText(teamPanel.transform, "TeamTitle", "SELECT YOUR TEAM", 48, TextPrimary, FontStyle.Bold);
            SetRect(teamTitle, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -80), new Vector2(500, 80));

            // Terrorist button
            var tBtn = CreateButton(teamPanel.transform, "TButton", "TERRORISTS", 28, new Color(180f/255, 100f/255, 50f/255, 1f), TextPrimary, FontStyle.Bold);
            SetRect(tBtn, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-180, 0), new Vector2(300, 80));

            // CT button
            var ctBtn = CreateButton(teamPanel.transform, "CTButton", "COUNTER-TERRORISTS", 28, new Color(50f/255, 100f/255, 180f/255, 1f), TextPrimary, FontStyle.Bold);
            SetRect(ctBtn, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(180, 0), new Vector2(300, 80));

            // Auto select
            var autoBtn = CreateButton(teamPanel.transform, "AutoButton", "AUTO SELECT", 22, Surface2, TextPrimary, FontStyle.Bold);
            SetRect(autoBtn, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -120), new Vector2(300, 56));

            // Team back button
            var teamBackBtn = CreateButton(teamPanel.transform, "TeamBackButton", "BACK", 22, Surface2, TextPrimary, FontStyle.Bold);
            SetRect(teamBackBtn, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 80), new Vector2(200, 50));

            // === ADD MainMenuUI COMPONENT ===
            var menuUI = canvasGo.AddComponent<CS3.UI.MainMenu.MainMenuUI>();

            // Connect references
            menuUI.mainPanel = leftPanel;
            menuUI.settingsPanel = settingsPanel;
            menuUI.teamSelectPanel = teamPanel;

            menuUI.playNowButton = playBtn.GetComponent<Button>();
            menuUI.offlineButton = offlineBtn.GetComponent<Button>();
            menuUI.settingsButton = settingsBtn.GetComponent<Button>();
            menuUI.quitButton = exitBtn.GetComponent<Button>();

            menuUI.settingsBackButton = settingsBackBtn.GetComponent<Button>();
            menuUI.sensitivitySlider = sensSlider.GetComponent<Slider>();
            menuUI.fovSlider = fovSlider.GetComponent<Slider>();
            menuUI.fullscreenToggle = fsToggle.GetComponent<Toggle>();
            menuUI.masterVolumeSlider = volSlider.GetComponent<Slider>();

            menuUI.terroristButton = tBtn.GetComponent<Button>();
            menuUI.counterTerroristButton = ctBtn.GetComponent<Button>();
            menuUI.teamBackButton = teamBackBtn.GetComponent<Button>();

            // Save scene
            EditorSceneManager.SaveScene(scene);

            Debug.Log("=== V3 Professional Menu Built Successfully ===");
            Debug.Log($"Canvas: {canvasGo.name}");
            Debug.Log($"Buttons: PlayNow={menuUI.playNowButton != null}, Settings={menuUI.settingsButton != null}, Quit={menuUI.quitButton != null}");
            Debug.Log($"Panels: Main={menuUI.mainPanel != null}, Settings={menuUI.settingsPanel != null}, TeamSelect={menuUI.teamSelectPanel != null}");
        }

        static GameObject CreatePanel(Transform parent, string name, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            var img = go.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return go;
        }

        static GameObject CreateText(Transform parent, string name, string text, int fontSize, Color color, FontStyle style)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            var txt = go.AddComponent<Text>();
            txt.text = text;
            txt.fontSize = fontSize;
            txt.color = color;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            txt.fontStyle = style;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            txt.raycastTarget = false;
            return go;
        }

        static GameObject CreateButton(Transform parent, string name, string label, int fontSize, Color bgColor, Color textColor, FontStyle style)
        {
            var btnGo = new GameObject(name);
            btnGo.transform.SetParent(parent, false);
            btnGo.AddComponent<RectTransform>();

            var img = btnGo.AddComponent<Image>();
            img.color = bgColor;

            var btn = btnGo.AddComponent<Button>();
            btn.transition = Selectable.Transition.ColorTint;
            btn.targetGraphic = img;

            var colors = btn.colors;
            colors.normalColor = bgColor;
            colors.highlightedColor = new Color(bgColor.r * 1.2f, bgColor.g * 1.2f, bgColor.b * 1.2f, 1f);
            colors.pressedColor = new Color(bgColor.r * 0.8f, bgColor.g * 0.8f, bgColor.b * 0.8f, 1f);
            colors.disabledColor = new Color(bgColor.r * 0.5f, bgColor.g * 0.5f, bgColor.b * 0.5f, 0.5f);
            colors.fadeDuration = 0.1f;
            btn.colors = colors;

            // Text child
            var textGo = new GameObject("Text");
            textGo.transform.SetParent(btnGo.transform, false);
            var textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            textRect.localPosition = Vector3.zero;

            var txt = textGo.AddComponent<Text>();
            txt.text = label;
            txt.fontSize = fontSize;
            txt.color = textColor;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            txt.fontStyle = style;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            txt.raycastTarget = false;

            return btnGo;
        }

        static GameObject CreateSlider(Transform parent, string name, float min, float max, float value)
        {
            var sliderGo = new GameObject(name);
            sliderGo.transform.SetParent(parent, false);
            sliderGo.AddComponent<RectTransform>();

            // Background
            var bg = new GameObject("Background");
            bg.transform.SetParent(sliderGo.transform, false);
            bg.AddComponent<RectTransform>();
            var bgImg = bg.AddComponent<Image>();
            bgImg.color = Border;

            var bgRect = bg.GetComponent<RectTransform>();
            bgRect.anchorMin = new Vector2(0, 0.25f);
            bgRect.anchorMax = new Vector2(1, 0.75f);
            bgRect.sizeDelta = Vector2.zero;

            // Fill area
            var fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(sliderGo.transform, false);
            fillArea.AddComponent<RectTransform>();

            var fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            fill.AddComponent<RectTransform>();
            var fillImg = fill.AddComponent<Image>();
            fillImg.color = Accent;

            // Handle area
            var handleArea = new GameObject("Handle Slide Area");
            handleArea.transform.SetParent(sliderGo.transform, false);
            handleArea.AddComponent<RectTransform>();

            var handle = new GameObject("Handle");
            handle.transform.SetParent(handleArea.transform, false);
            handle.AddComponent<RectTransform>();
            var handleImg = handle.AddComponent<Image>();
            handleImg.color = Accent;

            var slider = sliderGo.AddComponent<Slider>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = value;
            slider.fillRect = fill.GetComponent<RectTransform>();
            slider.handleRect = handle.GetComponent<RectTransform>();
            slider.targetGraphic = handleImg;

            return sliderGo;
        }

        static GameObject CreateToggle(Transform parent, string name, bool isOn)
        {
            var toggleGo = new GameObject(name);
            toggleGo.transform.SetParent(parent, false);
            toggleGo.AddComponent<RectTransform>();

            // Background
            var bg = new GameObject("Background");
            bg.transform.SetParent(toggleGo.transform, false);
            bg.AddComponent<RectTransform>();
            var bgImg = bg.AddComponent<Image>();
            bgImg.color = Border;

            var bgRect = bg.GetComponent<RectTransform>();
            bgRect.anchorMin = new Vector2(0, 0.5f);
            bgRect.anchorMax = new Vector2(0, 0.5f);
            bgRect.sizeDelta = new Vector2(30, 30);
            bgRect.anchoredPosition = new Vector2(15, 0);

            // Checkmark
            var check = new GameObject("Checkmark");
            check.transform.SetParent(bg.transform, false);
            check.AddComponent<RectTransform>();
            var checkImg = check.AddComponent<Image>();
            checkImg.color = Accent;

            var checkRect = check.GetComponent<RectTransform>();
            checkRect.anchorMin = new Vector2(0.1f, 0.1f);
            checkRect.anchorMax = new Vector2(0.9f, 0.9f);
            checkRect.sizeDelta = Vector2.zero;

            // Label
            var label = CreateText(toggleGo.transform, "Label", "ENABLED", 18, TextPrimary, FontStyle.Normal);
            label.GetComponent<Text>().alignment = TextAnchor.MiddleLeft;
            var labelRect = label.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0, 0);
            labelRect.anchorMax = new Vector2(1, 1);
            labelRect.offsetMin = new Vector2(40, 0);
            labelRect.offsetMax = Vector2.zero;

            var toggle = toggleGo.AddComponent<Toggle>();
            toggle.isOn = isOn;
            toggle.targetGraphic = bgImg;
            toggle.graphic = checkImg;

            return toggleGo;
        }

        static void StretchFull(GameObject go)
        {
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
            rect.anchoredPosition = Vector2.zero;
        }

        static void SetRect(GameObject go, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;
        }
    }
}

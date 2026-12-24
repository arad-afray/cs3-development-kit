using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace CS3.Editor
{
    public static class ProfessionalMenuV3
    {
        [MenuItem("CS3/Build Professional Main Menu V3")]
        public static void BuildMenu()
        {
            Debug.Log("[CS3 V3] Starting professional menu build...");
            
            // Find or create MainMenu scene
            string scenePath = "Assets/_CS3/Scenes/Menu/MainMenu.unity";
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            
            if (!scene.IsValid())
            {
                scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                scenePath = "Assets/_CS3/Scenes/MainMenu.unity";
                EditorSceneManager.SaveScene(scene, scenePath);
            }
            
            Debug.Log("[CS3 V3] Scene opened: " + scenePath);
            
            // Remove ALL existing canvases and UI
            foreach (var oldCanvas in Object.FindObjectsOfType<Canvas>(true))
            {
                Debug.Log("[CS3 V3] Removing old canvas: " + oldCanvas.name);
                Object.DestroyImmediate(oldCanvas.gameObject);
            }
            
            // Remove old EventSystems
            foreach (var es in Object.FindObjectsOfType<UnityEngine.EventSystems.EventSystem>(true))
            {
                Object.DestroyImmediate(es.gameObject);
            }
            
            // Ensure camera exists
            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                var camObj = new GameObject("Main Camera");
                mainCam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
                camObj.tag = "MainCamera";
                mainCam.clearFlags = CameraClearFlags.SolidColor;
                mainCam.backgroundColor = new Color(0.035f, 0.051f, 0.071f, 1f);
                Debug.Log("[CS3 V3] Created Main Camera");
            }
            
            // Create EventSystem
            var eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystemObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            Debug.Log("[CS3 V3] Created EventSystem");
            
            // Create Main Canvas
            var canvasObj = new GameObject("MainCanvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;
            
            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            
            canvasObj.AddComponent<GraphicRaycaster>();
            Debug.Log("[CS3 V3] Created MainCanvas");
            
            // Create Background Panel
            var bgPanel = CreatePanel(canvasObj.transform, "BackgroundPanel", new Color(0.035f, 0.051f, 0.071f, 1f));
            var bgRect = bgPanel.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            
            // Create Content Container (centered)
            var contentContainer = new GameObject("ContentContainer");
            contentContainer.transform.SetParent(canvasObj.transform, false);
            var contentRect = contentContainer.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0.5f, 0.5f);
            contentRect.anchorMax = new Vector2(0.5f, 0.5f);
            contentRect.sizeDelta = new Vector2(800, 600);
            contentRect.anchoredPosition = Vector2.zero;
            
            // Add Vertical Layout Group for proper spacing
            var layout = contentContainer.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 20f;
            layout.padding = new RectOffset(50, 50, 50, 50);
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            
            // Create Title
            var titleObj = CreateText(contentContainer.transform, "CS3", 120, Color.white, TextAnchor.MiddleCenter);
            var titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.sizeDelta = new Vector2(0, 150);
            var titleLE = titleObj.AddComponent<LayoutElement>();
            titleLE.preferredHeight = 150;
            
            // Create Subtitle
            var subtitleObj = CreateText(contentContainer.transform, "TACTICAL OPERATIONS", 32, new Color(0.553f, 0.600f, 0.651f, 1f), TextAnchor.MiddleCenter);
            var subtitleRect = subtitleObj.GetComponent<RectTransform>();
            subtitleRect.sizeDelta = new Vector2(0, 50);
            var subtitleLE = subtitleObj.AddComponent<LayoutElement>();
            subtitleLE.preferredHeight = 50;
            
            // Create spacer
            var spacer = new GameObject("Spacer");
            spacer.transform.SetParent(contentContainer.transform, false);
            var spacerRect = spacer.AddComponent<RectTransform>();
            spacerRect.sizeDelta = new Vector2(0, 30);
            var spacerLE = spacer.AddComponent<LayoutElement>();
            spacerLE.preferredHeight = 30;
            
            // Create PLAY NOW button (orange)
            var playBtn = CreateButton(contentContainer.transform, "PLAY NOW", new Color(1f, 0.616f, 0.208f, 1f), Color.black, 40, 80);
            var playBtnComponent = playBtn.GetComponent<Button>();
            playBtnComponent.onClick.AddListener(() => {
                SceneManager.LoadScene("CompetitiveMap");
            });
            
            // Create SETTINGS button
            var settingsBtn = CreateButton(contentContainer.transform, "SETTINGS", new Color(0.098f, 0.137f, 0.176f, 1f), Color.white, 32, 60);
            
            // Create EXIT GAME button
            var exitBtn = CreateButton(contentContainer.transform, "EXIT GAME", new Color(0.098f, 0.137f, 0.176f, 1f), Color.white, 32, 60);
            var exitBtnComponent = exitBtn.GetComponent<Button>();
            exitBtnComponent.onClick.AddListener(() => {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            });
            
            // Create Version Label (bottom right)
            var versionLabel = CreateText(canvasObj.transform, "CS3 V3.0.0", 20, new Color(0.553f, 0.600f, 0.651f, 1f), TextAnchor.LowerRight);
            var versionRect = versionLabel.GetComponent<RectTransform>();
            versionRect.anchorMin = new Vector2(1, 0);
            versionRect.anchorMax = new Vector2(1, 0);
            versionRect.pivot = new Vector2(1, 0);
            versionRect.anchoredPosition = new Vector2(-30, 30);
            versionRect.sizeDelta = new Vector2(300, 40);
            
            // Save scene
            EditorSceneManager.SaveScene(scene, scenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            
            Debug.Log("[CS3 V3] ✓ Professional menu built successfully!");
            Debug.Log("[CS3 V3] Scene saved: " + scenePath);
        }
        
        static GameObject CreatePanel(Transform parent, string name, Color color)
        {
            var panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            var image = panel.AddComponent<Image>();
            image.color = color;
            panel.AddComponent<CanvasRenderer>();
            return panel;
        }
        
        static GameObject CreateText(Transform parent, string text, int fontSize, Color color, TextAnchor alignment)
        {
            var obj = new GameObject(text);
            obj.transform.SetParent(parent, false);
            
            var textComponent = obj.AddComponent<Text>();
            textComponent.text = text;
            textComponent.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            textComponent.fontSize = fontSize;
            textComponent.color = color;
            textComponent.alignment = alignment;
            textComponent.horizontalOverflow = HorizontalWrapMode.Overflow;
            textComponent.verticalOverflow = VerticalWrapMode.Overflow;
            textComponent.fontStyle = FontStyle.Bold;
            
            // Disable raycast on text to allow button clicks
            textComponent.raycastTarget = false;
            
            return obj;
        }
        
        static GameObject CreateButton(Transform parent, string label, Color bgColor, Color textColor, int fontSize, float height)
        {
            var btnObj = new GameObject(label + "Button");
            btnObj.transform.SetParent(parent, false);
            
            var btnRect = btnObj.AddComponent<RectTransform>();
            btnRect.sizeDelta = new Vector2(0, height);
            
            var btnLE = btnObj.AddComponent<LayoutElement>();
            btnLE.preferredHeight = height;
            
            var btnImage = btnObj.AddComponent<Image>();
            btnImage.color = bgColor;
            
            var button = btnObj.AddComponent<Button>();
            
            // Add hover effect via color blocks
            var colors = button.colors;
            colors.normalColor = bgColor;
            colors.highlightedColor = bgColor * 1.2f;
            colors.pressedColor = bgColor * 0.8f;
            colors.disabledColor = bgColor * 0.5f;
            button.colors = colors;
            
            // Create text child
            var textObj = new GameObject("Label");
            textObj.transform.SetParent(btnObj.transform, false);
            
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            var textComponent = textObj.AddComponent<Text>();
            textComponent.text = label;
            textComponent.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            textComponent.fontSize = fontSize;
            textComponent.color = textColor;
            textComponent.alignment = TextAnchor.MiddleCenter;
            textComponent.fontStyle = FontStyle.Bold;
            textComponent.raycastTarget = false;
            
            return btnObj;
        }
        
        [MenuItem("CS3/Build and Test Menu")]
        public static void BuildAndTest()
        {
            BuildMenu();
            
            // Build the game
            string buildPath = "Builds/CS3-V3/CS3.exe";
            var scenes = new string[] {
                "Assets/_CS3/Scenes/Bootstrap/Bootstrap.unity",
                "Assets/_CS3/Scenes/Menu/MainMenu.unity",
                "Assets/_CS3/Scenes/Gameplay/CompetitiveMap.unity"
            };
            
            var buildOptions = BuildOptions.None;
            var target = BuildTarget.StandaloneWindows64;
            
            Debug.Log("[CS3 V3] Starting build...");
            var report = BuildPipeline.BuildPlayer(scenes, buildPath, target, buildOptions);
            
            if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                Debug.Log("[CS3 V3] ✓ Build successful!");
                Debug.Log("[CS3 V3] Build path: " + buildPath);
                Debug.Log("[CS3 V3] Build size: " + (report.summary.totalSize / 1024 / 1024) + " MB");
            }
            else
            {
                Debug.LogError("[CS3 V3] ✗ Build failed!");
                foreach (var step in report.steps)
                {
                    if (step.messages.Length > 0)
                    {
                        foreach (var msg in step.messages)
                        {
                            Debug.LogError(msg.content);
                        }
                    }
                }
            }
        }
    }
}

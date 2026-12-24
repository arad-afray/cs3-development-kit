using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace CS3.Editor
{
    public class ProfessionalMenuBuilder
    {
        [MenuItem("CS3/Build Professional Menu")]
        public static void BuildMenu()
        {
            // Open MainMenu scene
            var scene = EditorSceneManager.OpenScene("Assets/_CS3/Scenes/Menu/MainMenu.unity", OpenSceneMode.Single);
            
            // Delete everything
            var rootObjects = scene.GetRootGameObjects();
            foreach (var obj in rootObjects)
            {
                Object.DestroyImmediate(obj);
            }
            
            // Create Camera
            var cameraGo = new GameObject("MainCamera");
            var camera = cameraGo.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.1f, 0.1f, 0.15f, 1f);
            cameraGo.AddComponent<AudioListener>();
            
            // Create EventSystem
            var eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<StandaloneInputModule>();
            
            // Create Canvas
            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;
            
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            
            canvasGo.AddComponent<GraphicRaycaster>();
            
            // Background
            var bgGo = new GameObject("Background");
            bgGo.transform.SetParent(canvasGo.transform);
            var bgRect = bgGo.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
            var bgImage = bgGo.AddComponent<Image>();
            bgImage.color = new Color(0.05f, 0.05f, 0.1f, 1f);
            
            // Title Panel
            var titlePanel = CreatePanel(canvasGo.transform, "TitlePanel", new Vector2(0.5f, 0.85f), new Vector2(800, 150));
            var titleText = CreateText(titlePanel.transform, "Title", "CS3", 80, Color.white, TextAnchor.MiddleCenter);
            
            // Subtitle
            var subtitleText = CreateText(titlePanel.transform, "Subtitle", "Tactical Operations", 32, new Color(0.7f, 0.7f, 0.9f, 1f), TextAnchor.MiddleCenter);
            var subtitleRect = subtitleText.GetComponent<RectTransform>();
            subtitleRect.anchoredPosition = new Vector2(0, -60);
            
            // Menu Panel
            var menuPanel = CreatePanel(canvasGo.transform, "MenuPanel", new Vector2(0.5f, 0.4f), new Vector2(400, 500));
            menuPanel.GetComponent<Image>().color = new Color(0.15f, 0.15f, 0.2f, 0.8f);
            
            // Buttons
            float buttonY = 180;
            float buttonSpacing = 70;
            
            CreateMenuButton(menuPanel.transform, "PlayButton", "PLAY", new Vector2(0, buttonY), new Color(0.2f, 0.6f, 0.3f, 1f));
            buttonY -= buttonSpacing;
            
            CreateMenuButton(menuPanel.transform, "SettingsButton", "SETTINGS", new Vector2(0, buttonY), new Color(0.3f, 0.5f, 0.7f, 1f));
            buttonY -= buttonSpacing;
            
            CreateMenuButton(menuPanel.transform, "CreditsButton", "CREDITS", new Vector2(0, buttonY), new Color(0.5f, 0.4f, 0.7f, 1f));
            buttonY -= buttonSpacing;
            
            CreateMenuButton(menuPanel.transform, "QuitButton", "QUIT", new Vector2(0, buttonY), new Color(0.7f, 0.3f, 0.3f, 1f));
            
            // Version Text
            var versionText = CreateText(canvasGo.transform, "Version", "Version 3.0.0", 20, new Color(0.6f, 0.6f, 0.6f, 1f), TextAnchor.LowerRight);
            var versionRect = versionText.GetComponent<RectTransform>();
            versionRect.anchorMin = new Vector2(1, 0);
            versionRect.anchorMax = new Vector2(1, 0);
            versionRect.anchoredPosition = new Vector2(-20, 20);
            versionRect.sizeDelta = new Vector2(200, 50);
            
            // Add MainMenuUI component
            var menuUI = canvasGo.AddComponent<CS3.UI.MainMenu.MainMenuUI>();
            
            // Find and assign buttons
            var playBtn = menuPanel.transform.Find("PlayButton")?.GetComponent<Button>();
            var settingsBtn = menuPanel.transform.Find("SettingsButton")?.GetComponent<Button>();
            var quitBtn = menuPanel.transform.Find("QuitButton")?.GetComponent<Button>();
            
            if (playBtn != null) menuUI.playNowButton = playBtn;
            if (settingsBtn != null) menuUI.settingsButton = settingsBtn;
            if (quitBtn != null) menuUI.quitButton = quitBtn;
            
            // Save scene
            EditorSceneManager.SaveScene(scene);
            
            Debug.Log("Professional menu built successfully!");
            EditorUtility.DisplayDialog("Menu Builder", "Professional menu built successfully!", "OK");
        }
        
        private static GameObject CreatePanel(Transform parent, string name, Vector2 anchor, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.sizeDelta = size;
            rect.anchoredPosition = Vector2.zero;
            go.AddComponent<Image>();
            return go;
        }
        
        private static GameObject CreateText(Transform parent, string name, string text, int fontSize, Color color, TextAnchor alignment)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
            var txt = go.AddComponent<Text>();
            txt.text = text;
            txt.fontSize = fontSize;
            txt.color = color;
            txt.alignment = alignment;
            txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return go;
        }
        
        private static void CreateMenuButton(Transform parent, string name, string text, Vector2 position, Color color)
        {
            var btnGo = new GameObject(name);
            btnGo.transform.SetParent(parent);
            var rect = btnGo.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(300, 60);
            rect.anchoredPosition = position;
            
            var img = btnGo.AddComponent<Image>();
            img.color = color;
            
            var btn = btnGo.AddComponent<Button>();
            
            // Text
            var textGo = new GameObject("Text");
            textGo.transform.SetParent(btnGo.transform);
            var textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            var txt = textGo.AddComponent<Text>();
            txt.text = text;
            txt.fontSize = 28;
            txt.color = Color.white;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            txt.fontStyle = FontStyle.Bold;
        }
    }
}

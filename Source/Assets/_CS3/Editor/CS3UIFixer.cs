using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.IO;

namespace CS3.Editor
{
    public class CS3UIFixer
    {
        private const string SCENE_PATH = "Assets/_CS3/Scenes/Menu/MainMenu.unity";
        
        [MenuItem("CS3/Fix UI - Remove All Text")]
        public static void RemoveAllText()
        {
            var scene = EditorSceneManager.OpenScene(SCENE_PATH, OpenSceneMode.Single);
            
            // Remove ALL Text components
            var texts = Object.FindObjectsOfType<Text>();
            foreach (var text in texts)
            {
                Debug.Log($"Removing Text: {text.gameObject.name}");
                Object.DestroyImmediate(text);
            }
            
            // Remove ALL TMP_Text components  
            var tmpTexts = Object.FindObjectsOfType<TMP_Text>();
            foreach (var tmp in tmpTexts)
            {
                Debug.Log($"Removing TMP: {tmp.gameObject.name}");
                Object.DestroyImmediate(tmp);
            }
            
            EditorSceneManager.SaveScene(scene);
            Debug.Log("All text components removed");
        }
        
        [MenuItem("CS3/Fix UI - Create Simple Test")]
        public static void CreateSimpleTest()
        {
            var scene = EditorSceneManager.OpenScene(SCENE_PATH, OpenSceneMode.Single);
            
            // Clean up everything
            CleanupEverything();
            
            // Create simple Canvas
            var canvasGo = new GameObject("MainCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1f;
            
            canvasGo.AddComponent<GraphicRaycaster>();
            
            // Create EventSystem
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            
            // Create background
            var bg = CreateSimpleImage(canvasGo.transform, "Background", Color.black, 0, 0, 1920, 1080);
            
            // Create simple UI Text (not TMP)
            var titleText = CreateSimpleText(bg.transform, "Title", "CS3", 100, new Color(1f, 0.5f, 0f), 960, 400);
            var subtitleText = CreateSimpleText(bg.transform, "Subtitle", "TACTICAL OPERATIONS", 40, Color.white, 960, 300);
            var versionText = CreateSimpleText(bg.transform, "Version", "V3.0.0", 20, Color.gray, 960, 100);
            
            // Create buttons
            var playBtn = CreateSimpleButton(bg.transform, "PlayButton", "PLAY NOW", new Color(1f, 0.5f, 0f), 960, 600, 400, 80);
            var settingsBtn = CreateSimpleButton(bg.transform, "SettingsButton", "SETTINGS", Color.blue, 960, 700, 400, 80);
            var exitBtn = CreateSimpleButton(bg.transform, "ExitButton", "EXIT", Color.red, 960, 800, 400, 80);
            
            // Add MainMenuUI component
            var menuUI = canvasGo.AddComponent<CS3.UI.MainMenu.MainMenuUI>();
            
            // Connect buttons
            var playButton = playBtn.GetComponent<Button>();
            var settingsButton = settingsBtn.GetComponent<Button>();
            var exitButton = exitBtn.GetComponent<Button>();
            
            if (playButton != null) menuUI.playNowButton = playButton;
            if (settingsButton != null) menuUI.settingsButton = settingsButton;
            if (exitButton != null) menuUI.quitButton = exitButton;
            
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Simple test UI created successfully!");
            EditorUtility.DisplayDialog("CS3 UI Fix", "Simple UI created!\nBuild and test now.", "OK");
        }
        
        [MenuItem("CS3/Fix UI - Complete Rebuild")]
        public static void CompleteRebuild()
        {
            Debug.Log("=== CS3 UI Complete Rebuild Started ===");
            
            var scene = EditorSceneManager.OpenScene(SCENE_PATH, OpenSceneMode.Single);
            
            // Clean everything
            CleanupEverything();
            
            // Create Canvas with proper scaling
            var canvasGo = new GameObject("MainCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            
            canvasGo.AddComponent<GraphicRaycaster>();
            
            // Create EventSystem
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            
            // Create background
            var bg = CreateSimpleImage(canvasGo.transform, "Background", new Color(0.05f, 0.08f, 0.12f), 0, 0, 1920, 1080);
            
            // Create main panel
            var mainPanel = new GameObject("MainPanel");
            mainPanel.transform.SetParent(canvasGo.transform);
            mainPanel.AddComponent<RectTransform>();
            
            // Title
            var title = CreateSimpleText(mainPanel.transform, "Title", "CS3", 120, new Color(1f, 0.6f, 0.2f), 960, 800);
            title.GetComponent<Text>().alignment = TextAnchor.MiddleCenter;
            title.GetComponent<Text>().fontStyle = FontStyle.Bold;
            
            // Subtitle
            var subtitle = CreateSimpleText(mainPanel.transform, "Subtitle", "COMPETITIVE TACTICAL SHOOTER", 36, Color.white, 960, 680);
            subtitle.GetComponent<Text>().alignment = TextAnchor.MiddleCenter;
            
            // Description
            var desc = CreateSimpleText(mainPanel.transform, "Description", 
                "Experience the next generation of tactical shooter gameplay", 
                18, new Color(0.7f, 0.7f, 0.7f), 960, 600);
            desc.GetComponent<Text>().alignment = TextAnchor.MiddleCenter;
            
            // Buttons
            var playBtn = CreateSimpleButton(mainPanel.transform, "PlayNowButton", "PLAY NOW", 
                new Color(1f, 0.6f, 0.2f), 960, 480, 500, 90);
            
            var offlineBtn = CreateSimpleButton(mainPanel.transform, "OfflineButton", "OFFLINE MATCH", 
                new Color(0.3f, 0.5f, 0.7f), 960, 380, 500, 70);
            
            var settingsBtn = CreateSimpleButton(mainPanel.transform, "SettingsButton", "SETTINGS", 
                new Color(0.3f, 0.5f, 0.7f), 960, 300, 500, 70);
            
            var exitBtn = CreateSimpleButton(mainPanel.transform, "ExitButton", "EXIT GAME", 
                new Color(0.5f, 0.3f, 0.3f), 960, 220, 500, 70);
            
            // Version info
            var version = CreateSimpleText(mainPanel.transform, "VersionInfo", "V3.0.0 | Build 2026.12.24", 
                16, new Color(0.5f, 0.5f, 0.5f), 960, 100);
            version.GetComponent<Text>().alignment = TextAnchor.MiddleCenter;
            
            // Add MainMenuUI and connect
            var menuUI = canvasGo.AddComponent<CS3.UI.MainMenu.MainMenuUI>();
            menuUI.mainPanel = mainPanel;
            menuUI.playNowButton = playBtn.GetComponent<Button>();
            menuUI.offlineButton = offlineBtn.GetComponent<Button>();
            menuUI.settingsButton = settingsBtn.GetComponent<Button>();
            menuUI.quitButton = exitBtn.GetComponent<Button>();
            
            EditorSceneManager.SaveScene(scene);
            Debug.Log("=== UI Complete Rebuild Finished ===");
            EditorUtility.DisplayDialog("CS3 UI Fix", "Complete UI rebuilt!\nBuild and test now.", "OK");
        }
        
        private static void CleanupEverything()
        {
            Debug.Log("Cleaning up scene...");
            
            // Destroy all Canvas
            var canvases = Object.FindObjectsOfType<Canvas>();
            foreach (var c in canvases)
            {
                Object.DestroyImmediate(c.gameObject);
            }
            
            // Destroy all EventSystem
            var eventSystems = Object.FindObjectsOfType<UnityEngine.EventSystems.EventSystem>();
            foreach (var es in eventSystems)
            {
                Object.DestroyImmediate(es.gameObject);
            }
            
            // Destroy all MainMenuUI
            var menuUIs = Object.FindObjectsOfType<CS3.UI.MainMenu.MainMenuUI>();
            foreach (var m in menuUIs)
            {
                Object.DestroyImmediate(m.gameObject);
            }
            
            Debug.Log("Cleanup complete");
        }
        
        private static GameObject CreateSimpleImage(Transform parent, string name, Color color, float x, float y, float width, float height)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x - 960, y - 540);
            
            var img = go.AddComponent<Image>();
            img.color = color;
            
            return go;
        }
        
        private static GameObject CreateSimpleText(Transform parent, string name, string text, int fontSize, Color color, float x, float y)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(1600, fontSize + 40);
            rect.anchoredPosition = new Vector2(x - 960, y - 540);
            
            var txt = go.AddComponent<Text>();
            txt.text = text;
            txt.fontSize = fontSize;
            txt.color = color;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            
            if (txt.font == null)
            {
                Debug.LogError("Could not load Arial font!");
            }
            
            return go;
        }
        
        private static GameObject CreateSimpleButton(Transform parent, string name, string text, Color color, float x, float y, float width, float height)
        {
            var btnGo = new GameObject(name);
            btnGo.transform.SetParent(parent, false);
            
            var rect = btnGo.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x - 960, y - 540);
            
            var img = btnGo.AddComponent<Image>();
            img.color = color;
            
            var btn = btnGo.AddComponent<Button>();
            
            // Add text child
            var textGo = new GameObject("Text");
            textGo.transform.SetParent(btnGo.transform, false);
            
            var textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            
            var txt = textGo.AddComponent<Text>();
            txt.text = text;
            txt.fontSize = (int)(height * 0.4f);
            txt.color = Color.white;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            txt.fontStyle = FontStyle.Bold;
            
            return btnGo;
        }
    }
}


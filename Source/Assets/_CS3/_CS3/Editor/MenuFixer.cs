using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace CS3.Editor
{
    public class MenuFixer
    {
        [MenuItem("CS3/Fix Main Menu (Complete Rebuild)")]
        public static void FixMainMenu()
        {
            Debug.Log("=== Starting Main Menu Fix ===");
            
            // Open MainMenu scene
            var scenePath = "Assets/_CS3/Scenes/Menu/MainMenu.unity";
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            
            // Delete ALL root objects to start fresh
            var rootObjects = scene.GetRootGameObjects();
            foreach (var obj in rootObjects)
            {
                Object.DestroyImmediate(obj);
            }
            
            Debug.Log("Deleted all old objects");
            
            // Create Main Camera
            var cameraGo = new GameObject("MainCamera");
            var camera = cameraGo.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.035f, 0.051f, 0.071f, 1f);
            cameraGo.AddComponent<AudioListener>();
            
            // Create EventSystem
            var eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<StandaloneInputModule>();
            
            // Create Canvas
            var canvasGo = new GameObject("MainCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;
            
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            
            canvasGo.AddComponent<GraphicRaycaster>();
            
            // Create Background (full screen)
            var bgGo = CreateImage(canvasGo.transform, "Background", new Color(0.035f, 0.051f, 0.071f, 1f));
            var bgRect = bgGo.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
            bgRect.localPosition = Vector3.zero;
            
            // Create Title
            var titleGo = CreateText(canvasGo.transform, "Title", "CS3", 120, new Color(1f, 0.616f, 0.208f, 1f));
            var titleRect = titleGo.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.5f, 0.5f);
            titleRect.anchorMax = new Vector2(0.5f, 0.5f);
            titleRect.sizeDelta = new Vector2(800, 200);
            titleRect.anchoredPosition = new Vector2(0, 300);
            
            // Create Subtitle
            var subtitleGo = CreateText(canvasGo.transform, "Subtitle", "TACTICAL OPERATIONS", 40, Color.white);
            var subRect = subtitleGo.GetComponent<RectTransform>();
            subRect.anchorMin = new Vector2(0.5f, 0.5f);
            subRect.anchorMax = new Vector2(0.5f, 0.5f);
            subRect.sizeDelta = new Vector2(600, 80);
            subRect.anchoredPosition = new Vector2(0, 150);
            
            // Create Buttons
            var playBtn = CreateButton(canvasGo.transform, "PlayNowButton", "PLAY NOW", 
                new Color(1f, 0.616f, 0.208f, 1f), Color.black, 
                new Vector2(0, 0), new Vector2(500, 100));
            
            var offlineBtn = CreateButton(canvasGo.transform, "OfflineButton", "OFFLINE MATCH", 
                new Color(0.3f, 0.5f, 0.7f, 1f), Color.white, 
                new Vector2(0, -120), new Vector2(500, 80));
            
            var settingsBtn = CreateButton(canvasGo.transform, "SettingsButton", "SETTINGS", 
                new Color(0.3f, 0.5f, 0.7f, 1f), Color.white, 
                new Vector2(0, -220), new Vector2(500, 80));
            
            var exitBtn = CreateButton(canvasGo.transform, "ExitButton", "EXIT GAME", 
                new Color(0.5f, 0.3f, 0.3f, 1f), Color.white, 
                new Vector2(0, -320), new Vector2(500, 80));
            
            // Create Version Text
            var versionGo = CreateText(canvasGo.transform, "Version", "V3.0.0 | Build 2026.12.24", 
                20, new Color(0.6f, 0.6f, 0.6f, 1f));
            var verRect = versionGo.GetComponent<RectTransform>();
            verRect.anchorMin = new Vector2(0.5f, 0f);
            verRect.anchorMax = new Vector2(0.5f, 0f);
            verRect.sizeDelta = new Vector2(400, 50);
            verRect.anchoredPosition = new Vector2(0, 50);
            
            // Add MainMenuUI component
            var menuUI = canvasGo.AddComponent<CS3.UI.MainMenu.MainMenuUI>();
            
            // Connect buttons to MainMenuUI
            menuUI.playNowButton = playBtn.GetComponent<Button>();
            menuUI.offlineButton = offlineBtn.GetComponent<Button>();
            menuUI.settingsButton = settingsBtn.GetComponent<Button>();
            menuUI.quitButton = exitBtn.GetComponent<Button>();
            
            // Save scene
            EditorSceneManager.SaveScene(scene);
            
            Debug.Log("=== Main Menu Fixed Successfully ===");
            EditorUtility.DisplayDialog("CS3 Menu Fix", 
                "Main menu has been completely rebuilt!\n\n" +
                "- All old UI removed\n" +
                "- New Canvas created\n" +
                "- 4 buttons with working text\n" +
                "- MainMenuUI connected\n\n" +
                "You can now build and test the game.", 
                "OK");
        }
        
        private static GameObject CreateImage(Transform parent, string name, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.AddComponent<RectTransform>();
            var img = go.AddComponent<Image>();
            img.color = color;
            return go;
        }
        
        private static GameObject CreateText(Transform parent, string name, string text, int fontSize, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.AddComponent<RectTransform>();
            var txt = go.AddComponent<Text>();
            txt.text = text;
            txt.fontSize = fontSize;
            txt.color = color;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            return go;
        }
        
        private static GameObject CreateButton(Transform parent, string name, string text, 
            Color bgColor, Color textColor, Vector2 position, Vector2 size)
        {
            var btnGo = new GameObject(name);
            btnGo.transform.SetParent(parent);
            
            var rect = btnGo.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            
            var img = btnGo.AddComponent<Image>();
            img.color = bgColor;
            
            var btn = btnGo.AddComponent<Button>();
            
            // Add text child
            var textGo = new GameObject("Text");
            textGo.transform.SetParent(btnGo.transform);
            
            var textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            textRect.localPosition = Vector3.zero;
            
            var txt = textGo.AddComponent<Text>();
            txt.text = text;
            txt.fontSize = (int)(size.y * 0.35f);
            txt.color = textColor;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            txt.fontStyle = FontStyle.Bold;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            
            return btnGo;
        }
    }
}

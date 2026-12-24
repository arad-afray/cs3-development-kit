using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace CS3.Editor
{
    public class SimpleUICreator
    {
        [MenuItem("CS3/Fix UI - Create Simple Working UI")]
        public static void CreateSimpleUI()
        {
            // Open MainMenu scene
            var scene = EditorSceneManager.OpenScene("Assets/_CS3/Scenes/Menu/MainMenu.unity", OpenSceneMode.Single);
            
            // Remove everything
            var allObjects = GameObject.FindObjectsOfType<GameObject>();
            foreach (var obj in allObjects)
            {
                if (obj.transform.parent == null)
                {
                    GameObject.DestroyImmediate(obj);
                }
            }
            
            // Create Canvas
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
            
            // Create black background
            var bg = new GameObject("Background");
            bg.transform.SetParent(canvasGo.transform);
            var bgRect = bg.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
            var bgImage = bg.AddComponent<Image>();
            bgImage.color = new Color(0.05f, 0.08f, 0.12f);
            
            // Create title
            CreateText(bg.transform, "CS3", 120, new Color(1f, 0.6f, 0.2f), new Vector2(960, 800), 1000, 200);
            
            // Create subtitle
            CreateText(bg.transform, "TACTICAL OPERATIONS", 40, Color.white, new Vector2(960, 680), 800, 80);
            
            // Create buttons
            CreateButton(bg.transform, "PlayNowButton", "PLAY NOW", new Color(1f, 0.6f, 0.2f), new Vector2(960, 500), 500, 100);
            CreateButton(bg.transform, "OfflineButton", "OFFLINE MATCH", new Color(0.3f, 0.5f, 0.7f), new Vector2(960, 380), 500, 80);
            CreateButton(bg.transform, "SettingsButton", "SETTINGS", new Color(0.3f, 0.5f, 0.7f), new Vector2(960, 280), 500, 80);
            CreateButton(bg.transform, "ExitButton", "EXIT GAME", new Color(0.5f, 0.3f, 0.3f), new Vector2(960, 180), 500, 80);
            
            // Create version text
            CreateText(bg.transform, "V3.0.0 | Build 2026.12.24", 20, new Color(0.6f, 0.6f, 0.6f), new Vector2(960, 80), 600, 50);
            
            // Add MainMenuUI component
            var menuUI = canvasGo.AddComponent<CS3.UI.MainMenu.MainMenuUI>();
            
            // Connect buttons
            var playBtn = canvasGo.transform.Find("PlayNowButton")?.GetComponent<Button>();
            var offlineBtn = canvasGo.transform.Find("OfflineButton")?.GetComponent<Button>();
            var settingsBtn = canvasGo.transform.Find("SettingsButton")?.GetComponent<Button>();
            var exitBtn = canvasGo.transform.Find("ExitButton")?.GetComponent<Button>();
            
            if (playBtn != null) menuUI.playNowButton = playBtn;
            if (offlineBtn != null) menuUI.offlineButton = offlineBtn;
            if (settingsBtn != null) menuUI.settingsButton = settingsBtn;
            if (exitBtn != null) menuUI.quitButton = exitBtn;
            
            // Save scene
            EditorSceneManager.SaveScene(scene);
            
            Debug.Log("Simple UI created successfully!");
            EditorUtility.DisplayDialog("CS3 UI Fix", "Simple UI created successfully!\nYou can now build and test.", "OK");
        }
        
        private static void CreateText(Transform parent, string text, int fontSize, Color color, Vector2 position, float width, float height)
        {
            var textGo = new GameObject("Text_" + text.Replace(" ", "_"));
            textGo.transform.SetParent(parent);
            
            var rect = textGo.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = position;
            
            var txt = textGo.AddComponent<TextMeshProUGUI>();
            txt.text = text;
            txt.fontSize = fontSize;
            txt.color = color;
            txt.alignment = TextAlignmentOptions.Center;
            
            // Try to load font
            var fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (fontAsset != null)
            {
                txt.font = fontAsset;
            }
        }
        
        private static void CreateButton(Transform parent, string name, string text, Color color, Vector2 position, float width, float height)
        {
            var btnGo = new GameObject(name);
            btnGo.transform.SetParent(parent);
            
            var rect = btnGo.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = position;
            
            var img = btnGo.AddComponent<Image>();
            img.color = color;
            
            var btn = btnGo.AddComponent<Button>();
            
            // Add text child
            var textGo = new GameObject("Text");
            textGo.transform.SetParent(btnGo.transform);
            
            var textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            
            var txt = textGo.AddComponent<TextMeshProUGUI>();
            txt.text = text;
            txt.fontSize = height * 0.4f;
            txt.color = Color.white;
            txt.alignment = TextAlignmentOptions.Center;
            
            var fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (fontAsset != null)
            {
                txt.font = fontAsset;
            }
        }
    }
}

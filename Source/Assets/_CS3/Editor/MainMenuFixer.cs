using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CS3.Editor
{
    public static class MainMenuFixer
    {
        [MenuItem("CS3/Fix Main Menu UI")]
        public static void FixMainMenu()
        {
            string scenePath = "Assets/_CS3/Scenes/Menu/MainMenu.unity";
            if (!System.IO.File.Exists(scenePath))
            {
                Debug.LogError("[MainMenuFixer] Scene not found: " + scenePath);
                return;
            }

            EditorSceneManager.OpenScene(scenePath);
            Scene scene = SceneManager.GetActiveScene();

            // Find or create MainMenuManager
            GameObject manager = GameObject.Find("MainMenuManager");
            if (manager == null)
            {
                manager = new GameObject("MainMenuManager");
                Undo.RegisterCreatedObjectUndo(manager, "Create MainMenuManager");
            }

            var uiScript = manager.GetComponent<CS3.UI.MainMenu.MainMenuUI>();
            if (uiScript == null)
            {
                uiScript = Undo.AddComponent<CS3.UI.MainMenu.MainMenuUI>(manager);
            }

            // Auto-find components
            uiScript.mainPanel = GameObject.Find("MainPanel");
            uiScript.settingsPanel = GameObject.Find("SettingsPanel");
            uiScript.teamSelectPanel = GameObject.Find("TeamSelectPanel");

            uiScript.playNowButton = FindButton("PLAY NOWButton") ?? FindButton("PlayNowButton") ?? FindButton("PlayButton");
            uiScript.offlineButton = FindButton("OfflineButton") ?? FindButton("OfflineMatchButton");
            uiScript.settingsButton = FindButton("SettingsButton");
            uiScript.quitButton = FindButton("ExitButton") ?? FindButton("QuitButton");

            uiScript.terroristButton = FindButton("TButton") ?? FindButton("TerroristButton");
            uiScript.counterTerroristButton = FindButton("CTButton") ?? FindButton("CounterTerroristButton");

            // Find back buttons
            if (uiScript.settingsPanel != null)
            {
                uiScript.settingsBackButton = FindChildButton(uiScript.settingsPanel.transform, "BackButton") ?? FindChildButton(uiScript.settingsPanel.transform, "SettingsBackButton");
            }
            if (uiScript.teamSelectPanel != null)
            {
                uiScript.teamBackButton = FindChildButton(uiScript.teamSelectPanel.transform, "BackButton") ?? FindChildButton(uiScript.teamSelectPanel.transform, "TeamBackButton");
            }

            // Force re-setup listeners manually since Start is private
            if (uiScript.playNowButton != null) uiScript.playNowButton.onClick.AddListener(() => Debug.Log("[MainMenuFixer] Play Now Clicked"));
            if (uiScript.offlineButton != null) uiScript.offlineButton.onClick.AddListener(() => Debug.Log("[MainMenuFixer] Offline Match Clicked"));
            if (uiScript.settingsButton != null) uiScript.settingsButton.onClick.AddListener(() => Debug.Log("[MainMenuFixer] Settings Clicked"));
            if (uiScript.quitButton != null) uiScript.quitButton.onClick.AddListener(() => {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            });

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();

            Debug.Log("[MainMenuFixer] Main Menu UI fixed and saved successfully!");
            Debug.Log($"[MainMenuFixer] PlayButton: {uiScript.playNowButton != null}, SettingsButton: {uiScript.settingsButton != null}, QuitButton: {uiScript.quitButton != null}");
        }

        private static Button FindButton(string name)
        {
            var go = GameObject.Find(name);
            if (go != null)
            {
                return go.GetComponent<Button>();
            }
            return null;
        }

        private static Button FindChildButton(Transform parent, string name)
        {
            var child = parent.Find(name);
            if (child != null)
            {
                var btn = child.GetComponent<Button>();
                if (btn != null) return btn;
            }
            
            foreach (Transform t in parent)
            {
                if (t.name == name)
                {
                    var btn = t.GetComponent<Button>();
                    if (btn != null) return btn;
                }
                var found = FindChildButton(t, name);
                if (found != null) return found;
            }
            return null;
        }
    }
}
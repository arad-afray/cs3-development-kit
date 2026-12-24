using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

namespace CS3.UI.MainMenu
{
    public class MainMenuUI : MonoBehaviour
    {
        [Header("Panels")]
        public GameObject mainPanel;
        public GameObject settingsPanel;
        public GameObject teamSelectPanel;
        
        [Header("Main Menu Buttons")]
        public Button playNowButton;
        public Button offlineButton;
        public Button settingsButton;
        public Button quitButton;
        
        [Header("Settings")]
        public Button settingsBackButton;
        public TMP_Dropdown graphicsDropdown;
        public Slider sensitivitySlider;
        public Slider fovSlider;
        public Toggle fullscreenToggle;
        public Slider masterVolumeSlider;
        
        [Header("Team Selection")]
        public Button terroristButton;
        public Button counterTerroristButton;
        public Button teamBackButton;
        
        private CS3.UI.MainMenu.MatchSettings matchSettings;
        
        private void Awake()
        {
            matchSettings = new CS3.UI.MainMenu.MatchSettings();
        }
        
        private void Start()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            
            AutoFindComponents();
            SetupButtonListeners();
            LoadSettings();
            ShowMainPanel();
        }
        
        private void AutoFindComponents()
        {
            if (mainPanel == null) mainPanel = GameObject.Find("MainPanel");
            if (settingsPanel == null) settingsPanel = GameObject.Find("SettingsPanel");
            if (teamSelectPanel == null) teamSelectPanel = GameObject.Find("TeamSelectPanel");
            
            if (playNowButton == null)
            {
                var go = GameObject.Find("PlayNowButton");
                if (go != null) playNowButton = go.GetComponent<Button>();
            }
            if (offlineButton == null)
            {
                var go = GameObject.Find("OfflineButton");
                if (go != null) offlineButton = go.GetComponent<Button>();
            }
            if (settingsButton == null)
            {
                var go = GameObject.Find("SettingsButton");
                if (go != null) settingsButton = go.GetComponent<Button>();
            }
            if (quitButton == null)
            {
                var go = GameObject.Find("ExitButton");
                if (go != null) quitButton = go.GetComponent<Button>();
            }
            
            if (terroristButton == null)
            {
                var go = GameObject.Find("TButton");
                if (go != null) terroristButton = go.GetComponent<Button>();
            }
            if (counterTerroristButton == null)
            {
                var go = GameObject.Find("CTButton");
                if (go != null) counterTerroristButton = go.GetComponent<Button>();
            }
            
            if (settingsBackButton == null && settingsPanel != null)
            {
                var backBtn = FindChildButton(settingsPanel.transform, "BackButton");
                if (backBtn != null) settingsBackButton = backBtn;
            }
            if (teamBackButton == null && teamSelectPanel != null)
            {
                var backBtn = FindChildButton(teamSelectPanel.transform, "BackButton");
                if (backBtn != null) teamBackButton = backBtn;
            }
            
            Debug.Log($"[MainMenuUI] Components found - Play:{playNowButton != null}, Settings:{settingsButton != null}, Quit:{quitButton != null}");
        }
        
        private Button FindChildButton(Transform parent, string name)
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
        
        private void SetupButtonListeners()
        {
            if (playNowButton != null) playNowButton.onClick.AddListener(OnPlayNowClicked);
            if (offlineButton != null) offlineButton.onClick.AddListener(OnOfflineClicked);
            if (settingsButton != null) settingsButton.onClick.AddListener(OnSettingsClicked);
            if (quitButton != null) quitButton.onClick.AddListener(OnQuitClicked);
            
            if (settingsBackButton != null) settingsBackButton.onClick.AddListener(ShowMainPanel);
            
            if (terroristButton != null) terroristButton.onClick.AddListener(() => OnTeamSelected(CS3.Core.Team.Terrorist));
            if (counterTerroristButton != null) counterTerroristButton.onClick.AddListener(() => OnTeamSelected(CS3.Core.Team.CounterTerrorist));
            if (teamBackButton != null) teamBackButton.onClick.AddListener(ShowMainPanel);
        }
        
        private void OnPlayNowClicked()
        {
            Debug.Log("[MainMenuUI] Play Now clicked");
            ShowTeamSelection();
        }
        
        private void OnOfflineClicked()
        {
            Debug.Log("[MainMenuUI] Offline Match clicked");
            matchSettings.playerTeam = CS3.Core.Team.CounterTerrorist;
            matchSettings.botCount = 4;
            matchSettings.difficulty = BotDifficulty.Normal;
            matchSettings.gameMode = GameMode.Competitive;
            matchSettings.mapName = "CompetitiveMap";
            StartMatch();
        }
        
        private void OnSettingsClicked()
        {
            Debug.Log("[MainMenuUI] Settings clicked");
            ShowSettings();
        }
        
        private void OnQuitClicked()
        {
            Debug.Log("[MainMenuUI] Quit clicked");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
        
        private void ShowMainPanel()
        {
            if (mainPanel != null) mainPanel.SetActive(true);
            if (settingsPanel != null) settingsPanel.SetActive(false);
            if (teamSelectPanel != null) teamSelectPanel.SetActive(false);
        }
        
        private void ShowTeamSelection()
        {
            if (mainPanel != null) mainPanel.SetActive(false);
            if (settingsPanel != null) settingsPanel.SetActive(false);
            if (teamSelectPanel != null) teamSelectPanel.SetActive(true);
        }
        
        private void ShowSettings()
        {
            if (mainPanel != null) mainPanel.SetActive(false);
            if (teamSelectPanel != null) teamSelectPanel.SetActive(false);
            if (settingsPanel != null) settingsPanel.SetActive(true);
        }
        
        public void OnTeamSelected(CS3.Core.Team team)
        {
            Debug.Log($"[MainMenuUI] Team selected: {team}");
            matchSettings.playerTeam = team;
            matchSettings.botCount = 4;
            matchSettings.difficulty = BotDifficulty.Normal;
            matchSettings.gameMode = GameMode.Competitive;
            matchSettings.mapName = "CompetitiveMap";
            
            SaveMatchSettings();
            StartMatch();
        }
        
        private void StartMatch()
        {
            Debug.Log("[MainMenuUI] Starting match...");
            CS3.UI.MainMenu.MatchSettings.Current = matchSettings;
            StartCoroutine(LoadSceneAsync("CompetitiveMap"));
        }
        
        private System.Collections.IEnumerator LoadSceneAsync(string sceneName)
        {
            var operation = SceneManager.LoadSceneAsync(sceneName);
            
            while (!operation.isDone)
            {
                Debug.Log($"[MainMenuUI] Loading: {operation.progress * 100:F0}%");
                yield return null;
            }
            
            Debug.Log("[MainMenuUI] Scene loaded successfully");
        }
        
        public void ApplySettings()
        {
            if (sensitivitySlider != null) PlayerPrefs.SetFloat("MouseSensitivity", sensitivitySlider.value);
            if (fovSlider != null) PlayerPrefs.SetFloat("FOV", fovSlider.value);
            if (graphicsDropdown != null) QualitySettings.SetQualityLevel(graphicsDropdown.value);
            if (fullscreenToggle != null) Screen.fullScreen = fullscreenToggle.isOn;
            if (masterVolumeSlider != null) AudioListener.volume = masterVolumeSlider.value;
            PlayerPrefs.Save();
            Debug.Log("[MainMenuUI] Settings applied and saved");
        }
        
        private void LoadSettings()
        {
            if (sensitivitySlider != null) sensitivitySlider.value = PlayerPrefs.GetFloat("MouseSensitivity", 2.5f);
            if (fovSlider != null) fovSlider.value = PlayerPrefs.GetFloat("FOV", 90f);
            if (graphicsDropdown != null) graphicsDropdown.value = QualitySettings.GetQualityLevel();
            if (fullscreenToggle != null) fullscreenToggle.isOn = Screen.fullScreen;
            if (masterVolumeSlider != null) masterVolumeSlider.value = AudioListener.volume;
        }
        
        private void SaveMatchSettings()
        {
            PlayerPrefs.SetInt("PlayerTeam", (int)matchSettings.playerTeam);
            PlayerPrefs.SetInt("BotCount", matchSettings.botCount);
            PlayerPrefs.SetInt("Difficulty", (int)matchSettings.difficulty);
            PlayerPrefs.Save();
        }
    }
    
    [System.Serializable]
    public class MatchSettings
    {
        public static MatchSettings Current { get; set; }
        
        public CS3.Core.Team playerTeam = CS3.Core.Team.CounterTerrorist;
        public int botCount = 4;
        public BotDifficulty difficulty = BotDifficulty.Normal;
        public GameMode gameMode = GameMode.Competitive;
        public string mapName = "CompetitiveMap";
        
        static MatchSettings()
        {
            Current = new MatchSettings();
        }
    }
    
    public enum GameMode
    {
        Competitive,
        Casual,
        Deathmatch,
        Training
    }
    
    public enum BotDifficulty
    {
        Easy,
        Normal,
        Hard,
        Expert
    }
}

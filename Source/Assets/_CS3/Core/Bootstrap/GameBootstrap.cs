using UnityEngine;
using UnityEngine.SceneManagement;

namespace CS3.Core
{
    public class GameBootstrap : MonoBehaviour
    {
        public static GameBootstrap Instance { get; private set; }
        [SerializeField] private string mainMenuScene = "MainMenu";
        [SerializeField] private string gameplayScene = "CompetitiveMap";

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Application.targetFrameRate = 144;
            QualitySettings.vSyncCount = 0;
        }

        private void Start()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene(mainMenuScene);
        }

        public void LoadMainMenu() { 
            Cursor.lockState = CursorLockMode.None; 
            Cursor.visible = true; 
            SceneManager.LoadScene(mainMenuScene); 
        }
        
        public void LoadGameplay() { 
            Cursor.lockState = CursorLockMode.Locked; 
            Cursor.visible = false; 
            SceneManager.LoadScene(gameplayScene); 
        }
        
        public void QuitGame() {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}

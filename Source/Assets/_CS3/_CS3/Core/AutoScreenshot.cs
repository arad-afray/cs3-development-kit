using UnityEngine;
using System.IO;
using System.Collections;

namespace CS3.Core
{
    public class AutoScreenshot : MonoBehaviour
    {
        [Header("Screenshot Settings")]
        public float menuScreenshotDelay = 2f;
        public float gameplayScreenshotDelay = 4f;
        public string screenshotFolder = "Screenshots";
        public int screenshotWidth = 1920;
        public int screenshotHeight = 1080;

        private string savePath;
        private bool menuScreenshotTaken = false;
        private bool gameplayScreenshotTaken = false;

        private void Start()
        {
            // In editor: use project root
            // In build: use parent of build folder
#if UNITY_EDITOR
            savePath = Path.Combine(Application.dataPath, "..", screenshotFolder);
#else
            string buildRoot = Path.GetDirectoryName(Application.dataPath);
            string projectRoot = Path.GetDirectoryName(buildRoot);
            savePath = Path.Combine(projectRoot, screenshotFolder);
#endif
            Directory.CreateDirectory(savePath);
            Debug.Log($"[AutoScreenshot] Save path: {savePath}");

            StartCoroutine(TakeScreenshots());
        }

        private IEnumerator TakeScreenshots()
        {
            // Wait for menu scene to load
            yield return new WaitForSeconds(menuScreenshotDelay);

            if (!menuScreenshotTaken)
            {
                string menuPath = Path.Combine(savePath, "menu-screenshot.png");
                ScreenCapture.CaptureScreenshot(menuPath);
                Debug.Log($"[AutoScreenshot] Menu screenshot saved to: {menuPath}");
                menuScreenshotTaken = true;
            }

            // Wait for gameplay scene to load (after player clicks Play)
            yield return new WaitForSeconds(gameplayScreenshotDelay);

            string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            Debug.Log($"[AutoScreenshot] Current scene: {currentScene}");
            
            if (!gameplayScreenshotTaken && currentScene == "CompetitiveMap")
            {
                string gameplayPath = Path.Combine(savePath, "gameplay-screenshot.png");
                ScreenCapture.CaptureScreenshot(gameplayPath);
                Debug.Log($"[AutoScreenshot] Gameplay screenshot saved to: {gameplayPath}");
                gameplayScreenshotTaken = true;
            }
        }
    }
}

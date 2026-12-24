using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CS3.Core;
using CS3.Gameplay.Combat;

namespace CS3.UI.Scoreboard
{
    public class ScoreboardUI : MonoBehaviour
    {
        [Header("UI")]
        public GameObject scoreboardPanel;
        public Transform tPlayerList;
        public Transform ctPlayerList;
        
        [Header("Stats")]
        public TextMeshProUGUI tScoreText;
        public TextMeshProUGUI ctScoreText;
        public TextMeshProUGUI roundText;
        public TextMeshProUGUI timerText;
        
        private bool isVisible;
        
        private void Start()
        {
            if (scoreboardPanel != null) scoreboardPanel.SetActive(false);
        }
        
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Tab)) ShowScoreboard();
            if (Input.GetKeyUp(KeyCode.Tab)) HideScoreboard();
            
            if (isVisible) UpdateScoreboard();
        }
        
        public void ShowScoreboard()
        {
            isVisible = true;
            if (scoreboardPanel != null) scoreboardPanel.SetActive(true);
            UpdateScoreboard();
        }
        
        public void HideScoreboard()
        {
            isVisible = false;
            if (scoreboardPanel != null) scoreboardPanel.SetActive(false);
        }
        
        private void UpdateScoreboard()
        {
            var gm = GameManager.Instance;
            if (gm != null)
            {
                if (tScoreText != null) tScoreText.text = $"T: {gm.terroristScore}";
                if (ctScoreText != null) ctScoreText.text = $"CT: {gm.counterTerroristScore}";
                if (roundText != null) roundText.text = $"Round {gm.CurrentRound}";
                if (timerText != null)
                {
                    float time = gm.RoundTimeRemaining;
                    int minutes = Mathf.FloorToInt(time / 60);
                    int seconds = Mathf.FloorToInt(time % 60);
                    timerText.text = $"{minutes:D2}:{seconds:D2}";
                }
            }
        }
    }
}

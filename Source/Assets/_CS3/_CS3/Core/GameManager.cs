using UnityEngine;
using UnityEngine.SceneManagement;
using CS3.UI.MainMenu;
using Team = CS3.Core.Team;

namespace CS3.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        
        [Header("Match Settings")]
        public int maxRounds = 30;
        public float roundTime = 115f; // 1:55
        public float freezeTime = 5f;
        public float buyTime = 15f;
        public float bombTimer = 40f;
        public float defuseTime = 10f;
        public float plantTime = 3.2f;
        
        [Header("Economy")]
        public int startingMoney = 800;
        public int maxMoney = 16000;
        public int roundWinReward = 3250;
        public int roundLossBase = 1400;
        public int lossBonus = 500;
        public int killReward = 300;
        
        [Header("Teams")]
        public int terroristScore = 0;
        public int counterTerroristScore = 0;
        
        // State
        public enum MatchState { Warmup, FreezeTime, RoundActive, RoundEnd, MatchEnd }
        public MatchState CurrentState { get; private set; }
        
        public float RoundTimeRemaining { get; private set; }
        public int CurrentRound { get; private set; }
        public int PlayerMoney { get; set; }
        public bool IsBombPlanted { get; set; }
        public float BombTimeRemaining { get; set; }
        
        private int tLossStreak = 0;
        private int ctLossStreak = 0;
        private bool firstHalf = true;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            
            // Load match settings if available
            if (MatchSettings.Current != null)
            {
                Debug.Log($"GameManager: Match settings loaded - Mode: {MatchSettings.Current.gameMode}");
            }
        }
        
        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            
            StartMatch();
        }
        
        public void StartMatch()
        {
            terroristScore = 0;
            counterTerroristScore = 0;
            CurrentRound = 0;
            PlayerMoney = startingMoney;
            firstHalf = true;
            
            Debug.Log("=== Match Starting ===");
            StartNewRound();
        }
        
        public void StartNewRound()
        {
            CurrentRound++;
            RoundTimeRemaining = roundTime;
            IsBombPlanted = false;
            
            if (CurrentRound > maxRounds / 2 && firstHalf)
            {
                firstHalf = false;
                Debug.Log("=== Half Time - Switching Sides ===");
            }
            
            // Freeze time
            CurrentState = MatchState.FreezeTime;
            Debug.Log($"--- Round {CurrentRound} Starting (Freeze Time) ---");
            
            Invoke(nameof(StartActiveRound), freezeTime);
        }
        
        private void StartActiveRound()
        {
            CurrentState = MatchState.RoundActive;
            Debug.Log($"--- Round {CurrentRound} Active ---");
        }
        
        private void Update()
        {
            if (CurrentState == MatchState.RoundActive)
            {
                RoundTimeRemaining -= Time.deltaTime;
                
                if (IsBombPlanted)
                {
                    BombTimeRemaining -= Time.deltaTime;
                    if (BombTimeRemaining <= 0)
                    {
                        BombExploded();
                    }
                }
                
                if (RoundTimeRemaining <= 0)
                {
                    RoundTimeExpired();
                }
            }
            
            // Check win conditions
            CheckMatchEnd();
            
            // Pause menu
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }
        
        private void CheckMatchEnd()
        {
            int winScore = (maxRounds / 2) + 1;
            
            if (terroristScore >= winScore || counterTerroristScore >= winScore)
            {
                EndMatch();
            }
        }
        
        public void RoundWon(Team winningTeam)
        {
            if (CurrentState != MatchState.RoundActive) return;
            
            CurrentState = MatchState.RoundEnd;
            
            if (winningTeam == Team.Terrorist)
            {
                terroristScore++;
                tLossStreak = 0;
                ctLossStreak++;
                Debug.Log($"Round {CurrentRound}: Terrorists Win! (T:{terroristScore} - CT:{counterTerroristScore})");
            }
            else
            {
                counterTerroristScore++;
                ctLossStreak = 0;
                tLossStreak++;
                Debug.Log($"Round {CurrentRound}: Counter-Terrorists Win! (T:{terroristScore} - CT:{counterTerroristScore})");
            }
            
            // Award money
            AwardRoundMoney(winningTeam);
            
            // Start next round after delay
            Invoke(nameof(StartNewRound), 5f);
        }
        
        private void AwardRoundMoney(Team winningTeam)
        {
            // Simplified economy
            int winBonus = roundWinReward;
            int lossBase = roundLossBase;
            int lossStreakBonus = winningTeam == Team.Terrorist ? ctLossStreak * lossBonus : tLossStreak * lossBonus;
            
            // In a real game, this would be per-player based on team
            PlayerMoney = Mathf.Min(maxMoney, PlayerMoney + winBonus);
        }
        
        public void AddKillReward()
        {
            PlayerMoney = Mathf.Min(maxMoney, PlayerMoney + killReward);
        }
        
        private void RoundTimeExpired()
        {
            Debug.Log("Round time expired - Counter-Terrorists win");
            RoundWon(Team.CounterTerrorist);
        }
        
        public void PlantBomb()
        {
            IsBombPlanted = true;
            BombTimeRemaining = bombTimer;
            Debug.Log("BOMB PLANTED!");
        }
        
        public void DefuseBomb()
        {
            IsBombPlanted = false;
            Debug.Log("BOMB DEFUSED!");
            RoundWon(Team.CounterTerrorist);
        }
        
        private void BombExploded()
        {
            IsBombPlanted = false;
            Debug.Log("BOMB EXPLODED!");
            RoundWon(Team.Terrorist);
        }
        
        private void EndMatch()
        {
            CurrentState = MatchState.MatchEnd;
            
            string winner = terroristScore > counterTerroristScore ? "Terrorists" : "Counter-Terrorists";
            Debug.Log($"=== MATCH OVER - {winner} Win! ===");
            Debug.Log($"Final Score: T {terroristScore} - {counterTerroristScore} CT");
            
            // Show end screen and return to menu after delay
            Invoke(nameof(ReturnToMenu), 5f);
        }
        
        private void ReturnToMenu()
        {
            SceneManager.LoadScene("MainMenu");
        }
        
        private bool isPaused = false;
        
        public void TogglePause()
        {
            isPaused = !isPaused;
            
            if (isPaused)
            {
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                Debug.Log("Game Paused");
            }
            else
            {
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                Debug.Log("Game Resumed");
            }
        }
        
        public void RestartMatch()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        
        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }
    }
}

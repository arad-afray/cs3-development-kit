using UnityEngine;

namespace CS3.Gameplay.Economy
{
    public class EconomyManager : MonoBehaviour
    {
        public static EconomyManager Instance { get; private set; }
        
        public int StartingMoney = 800;
        public int KillReward = 300;
        public int RoundWinReward = 3500;
        public int RoundLossReward = 1400;
        
        private int playerMoney;
        
        public int CurrentMoney => playerMoney;
        
        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }
        
        private void Start()
        {
            playerMoney = StartingMoney;
        }
        
        public bool TryPurchase(int cost)
        {
            if (playerMoney >= cost)
            {
                playerMoney -= cost;
                return true;
            }
            return false;
        }
        
        public void AddMoney(int amount)
        {
            playerMoney += amount;
        }
        
        public void AwardKill()
        {
            AddMoney(KillReward);
        }
        
        public void AwardRoundWin()
        {
            AddMoney(RoundWinReward);
        }
        
        public void AwardRoundLoss()
        {
            AddMoney(RoundLossReward);
        }
    }
}

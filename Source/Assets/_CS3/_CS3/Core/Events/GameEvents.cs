using UnityEngine;
using System;
using CS3.Core;

namespace CS3.Core.Events
{
    public static class GameEvents
    {
        // Game State
        public static Action OnGameStateChanged;
        public static Action<int> OnRoundStart;
        public static Action<Team, int, int> OnRoundEnd;
        public static Action<Team, int, int> OnMatchEnd;
        public static Action OnHalfTime;
        public static Action OnFreezeTimeStarted;
        public static Action OnFreezeTimeEnded;
        
        // Player
        public static Action<GameObject, float, float> OnPlayerHealthChanged;
        public static Action<GameObject, GameObject, string> OnPlayerKilled;
        public static Action<GameObject, GameObject, string> OnPlayerDamaged;
        
        // Combat
        public static Action<GameObject> OnPlayerSpawn;
        public static Action<GameObject, Team> OnTeamSelected;
        
        // Bomb
        public static Action OnBombPlanted;
        public static Action OnBombDefused;
        public static Action OnBombExploded;
        public static Action<float> OnBombTimerUpdate;
        
        // Economy
        public static Action<GameObject, int> OnMoneyChanged;
        public static Action<GameObject, int> OnRoundBonus;
        
        // UI
        public static Action<string> OnKillFeed;
        public static Action<string> OnAnnouncement;
        public static Action OnBuyMenuToggle;
        public static Action OnScoreboardToggle;
    }
}

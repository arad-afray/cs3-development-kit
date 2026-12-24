using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CS3.Gameplay.Combat;
using CS3.Gameplay.Movement;

namespace CS3.UI.HUD
{
    public class HUDManager : MonoBehaviour
    {
        [Header("Health UI")]
        public TextMeshProUGUI healthText;
        public TextMeshProUGUI armorText;
        
        [Header("Ammo UI")]
        public TextMeshProUGUI ammoText;
        public TextMeshProUGUI reserveAmmoText;
        public TextMeshProUGUI weaponNameText;
        
        [Header("Match UI")]
        public TextMeshProUGUI roundTimerText;
        public TextMeshProUGUI scoreText;
        public TextMeshProUGUI moneyText;
        
        [Header("Panels")]
        public GameObject killFeedPanel;
        public GameObject bombStatusPanel;
        public TextMeshProUGUI bombTimerText;
        
        [Header("Crosshair")]
        public RectTransform crosshair;
        public Image crosshairImage;
        
        [Header("Mini Map")]
        public RawImage miniMapImage;
        public Camera miniMapCamera;
        
        private HealthSystem playerHealth;
        private WeaponSystem playerWeapon;
        private CS3.Core.GameManager gameManager;
        
        private void Start()
        {
            FindUIElements();
            FindPlayerReferences();
            SetupMiniMap();
        }
        
        private void FindUIElements()
        {
            if (healthText == null) healthText = FindText("HealthText");
            if (armorText == null) armorText = FindText("ArmorText");
            if (ammoText == null) ammoText = FindText("AmmoText");
            if (reserveAmmoText == null) reserveAmmoText = FindText("ReserveAmmoText");
            if (weaponNameText == null) weaponNameText = FindText("WeaponNameText");
            if (roundTimerText == null) roundTimerText = FindText("RoundTimerText");
            if (scoreText == null) scoreText = FindText("ScoreText");
            if (moneyText == null) moneyText = FindText("MoneyText");
            if (bombTimerText == null) bombTimerText = FindText("BombTimerText");
        }
        
        private TextMeshProUGUI FindText(string name)
        {
            var found = transform.Find(name);
            if (found != null) return found.GetComponent<TextMeshProUGUI>();
            return FindInChildren<TextMeshProUGUI>(transform, name);
        }
        
        private T FindInChildren<T>(Transform parent, string name) where T : Component
        {
            foreach (Transform child in parent)
            {
                if (child.name == name)
                {
                    var comp = child.GetComponent<T>();
                    if (comp != null) return comp;
                }
                var found = FindInChildren<T>(child, name);
                if (found != null) return found;
            }
            return null;
        }
        
        private void FindPlayerReferences()
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerHealth = player.GetComponent<HealthSystem>();
                playerWeapon = player.GetComponentInChildren<WeaponSystem>();
            }
            
            gameManager = FindObjectOfType<CS3.Core.GameManager>();
            
            if (playerHealth == null) Debug.LogWarning("HUDManager: Player HealthSystem not found");
            if (playerWeapon == null) Debug.LogWarning("HUDManager: Player WeaponSystem not found");
        }
        
        private void SetupMiniMap()
        {
            if (miniMapCamera == null)
            {
                miniMapCamera = GameObject.Find("MiniMapCamera")?.GetComponent<Camera>();
            }
            
            if (miniMapCamera != null)
            {
                var renderTexture = new RenderTexture(256, 256, 16);
                miniMapCamera.targetTexture = renderTexture;
                if (miniMapImage != null)
                {
                    miniMapImage.texture = renderTexture;
                }
            }
        }
        
        private void Update()
        {
            UpdateHealthDisplay();
            UpdateAmmoDisplay();
            UpdateMatchInfo();
            UpdateCrosshair();
            UpdateMiniMap();
        }
        
        private void UpdateHealthDisplay()
        {
            if (playerHealth != null)
            {
                if (healthText != null)
                {
                    healthText.text = $"{Mathf.CeilToInt(playerHealth.CurrentHealth)}";
                    
                    // Color based on health
                    if (playerHealth.CurrentHealth > 50)
                        healthText.color = Color.green;
                    else if (playerHealth.CurrentHealth > 25)
                        healthText.color = Color.yellow;
                    else
                        healthText.color = Color.red;
                }
                
                if (armorText != null)
                {
                    armorText.text = $"{Mathf.CeilToInt(playerHealth.CurrentArmor)}";
                }
            }
        }
        
        private void UpdateAmmoDisplay()
        {
            if (playerWeapon != null)
            {
                if (ammoText != null)
                {
                    ammoText.text = $"{playerWeapon.CurrentAmmo}";
                }
                
                if (reserveAmmoText != null)
                {
                    reserveAmmoText.text = $"/ {playerWeapon.ReserveAmmo}";
                }
                
                if (weaponNameText != null)
                {
                    weaponNameText.text = playerWeapon.WeaponName;
                }
            }
        }
        
        private void UpdateMatchInfo()
        {
            if (gameManager != null)
            {
                if (roundTimerText != null)
                {
                    float timeLeft = gameManager.RoundTimeRemaining;
                    int minutes = Mathf.FloorToInt(timeLeft / 60);
                    int seconds = Mathf.FloorToInt(timeLeft % 60);
                    roundTimerText.text = $"{minutes:D2}:{seconds:D2}";
                    
                    if (timeLeft < 10)
                        roundTimerText.color = Color.red;
                    else if (timeLeft < 30)
                        roundTimerText.color = Color.yellow;
                    else
                        roundTimerText.color = Color.white;
                }
                
                if (scoreText != null)
                {
                    scoreText.text = $"T {gameManager.terroristScore} - {gameManager.counterTerroristScore} CT";
                }
                
                if (moneyText != null)
                {
                    moneyText.text = $"${gameManager.PlayerMoney}";
                }
            }
        }
        
        private void UpdateCrosshair()
        {
            if (crosshair != null)
            {
                // Crosshair is centered by default in canvas
                // Could add dynamic spread visualization here
            }
        }
        
        private void UpdateMiniMap()
        {
            if (miniMapCamera != null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    miniMapCamera.transform.position = new Vector3(
                        player.transform.position.x,
                        miniMapCamera.transform.position.y,
                        player.transform.position.z
                    );
                }
            }
        }
        
        public void ShowKillFeed(string killer, string victim, string weapon)
        {
            // Could create kill feed entries dynamically
            Debug.Log($"[KILL] {killer} killed {victim} with {weapon}");
        }
        
        public void ShowBombPlanted()
        {
            if (bombStatusPanel != null) bombStatusPanel.SetActive(true);
            Debug.Log("[BOMB] Bomb planted!");
        }
        
        public void ShowBombDefused()
        {
            if (bombStatusPanel != null) bombStatusPanel.SetActive(false);
            Debug.Log("[BOMB] Bomb defused!");
        }
    }
}

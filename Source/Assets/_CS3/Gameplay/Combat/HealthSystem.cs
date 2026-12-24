using UnityEngine;
using System;
using CS3.Core;

namespace CS3.Gameplay.Combat
{
    public class HealthSystem : MonoBehaviour
    {
        public int maxHealth = 100;
        public int maxArmor = 100;
        public Team team = Team.Spectator;
        
        public int CurrentHealth { get; private set; }
        public int CurrentArmor { get; private set; }
        public bool IsDead { get; private set; }
        
        public event Action<int> OnHealthChanged;
        public event Action<int> OnArmorChanged;
        public event Action OnDeath;
        
        private void Start()
        {
            CurrentHealth = maxHealth;
            CurrentArmor = maxArmor;
            IsDead = false;
        }
        
        public void TakeDamage(int damage)
        {
            if (IsDead) return;
            
            if (CurrentArmor > 0)
            {
                int armorDamage = Mathf.Min(damage / 2, CurrentArmor);
                CurrentArmor -= armorDamage;
                damage -= armorDamage;
                OnArmorChanged?.Invoke(CurrentArmor);
            }
            
            CurrentHealth -= damage;
            OnHealthChanged?.Invoke(CurrentHealth);
            
            if (CurrentHealth <= 0)
            {
                Die();
            }
        }
        
        public void Heal(int amount)
        {
            if (IsDead) return;
            CurrentHealth = Mathf.Min(CurrentHealth + amount, maxHealth);
            OnHealthChanged?.Invoke(CurrentHealth);
        }
        
        private void Die()
        {
            IsDead = true;
            OnDeath?.Invoke();
            gameObject.SetActive(false);
        }
        
        public void Respawn()
        {
            IsDead = false;
            CurrentHealth = maxHealth;
            CurrentArmor = maxArmor;
            gameObject.SetActive(true);
            OnHealthChanged?.Invoke(CurrentHealth);
            OnArmorChanged?.Invoke(CurrentArmor);
        }
    }
}

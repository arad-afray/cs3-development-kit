using UnityEngine;

namespace CS3.Gameplay.Combat
{
    public interface IDamageable
    {
        void TakeDamage(float damage, GameObject attacker);
        bool IsAlive { get; }
    }
}
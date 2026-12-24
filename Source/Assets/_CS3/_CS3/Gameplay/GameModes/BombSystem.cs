using UnityEngine;
using CS3.Core;

namespace CS3.Gameplay.GameModes
{
    public class BombSystem : MonoBehaviour
    {
        [Header("Bomb Settings")]
        public float plantTime = 3.2f;
        public float defuseTime = 10f;
        public float explosionRadius = 10f;
        public float explosionDamage = 500f;
        public float bombTimer = 40f;
        
        [Header("State")]
        public bool isPlanted = false;
        public bool isDefused = false;
        public float timeRemaining;
        
        private void Update()
        {
            if (isPlanted && !isDefused)
            {
                timeRemaining -= Time.deltaTime;
                
                if (timeRemaining <= 0)
                {
                    Explode();
                }
            }
            
            // Simple interaction
            if (Input.GetKeyDown(KeyCode.E))
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    var health = player.GetComponent<Combat.HealthSystem>();
                    if (health != null && health.team == Team.CounterTerrorist && isPlanted)
                    {
                        StartCoroutine(Defuse());
                    }
                }
            }
        }
        
        public void PlantBomb()
        {
            isPlanted = true;
            timeRemaining = bombTimer;
            GameManager.Instance?.PlantBomb();
            Debug.Log("Bomb planted!");
        }
        
        private System.Collections.IEnumerator Defuse()
        {
            Debug.Log("Defusing bomb...");
            yield return new WaitForSeconds(defuseTime);
            
            isDefused = true;
            GameManager.Instance?.DefuseBomb();
            Debug.Log("Bomb defused!");
        }
        
        private void Explode()
        {
            Debug.Log("Bomb exploded!");
            
            // Damage nearby players
            Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
            foreach (var col in colliders)
            {
                var health = col.GetComponent<Combat.HealthSystem>();
                if (health != null)
                {
                    health.TakeDamage((int)explosionDamage);
                }
            }
            
            isPlanted = false;
        }
    }
}

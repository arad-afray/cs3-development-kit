using UnityEngine;
using UnityEngine.AI;
using CS3.Core;
using CS3.Gameplay;
using CS3.Gameplay.Combat;
using System.Collections.Generic;

namespace CS3.AI.Bots
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class BotAI : MonoBehaviour
    {
        public enum BotState { Idle, Patrol, Chase, Attack, Defend, Plant, Defuse, Dead }
        public enum Difficulty { Easy, Medium, Hard }
        
        [Header("Settings")]
        public Difficulty difficulty = Difficulty.Medium;
        public Team team = Team.CounterTerrorist;
        public float detectionRange = 30f;
        public float attackRange = 25f;
        public float accuracy = 0.7f;
        public float reactionTime = 0.5f;
        
        [Header("State")]
        public BotState currentState = BotState.Idle;
        
        private NavMeshAgent agent;
        private Transform currentTarget;
        private HealthSystem health;
        private WeaponSystem weapon;
        private List<Transform> patrolPoints = new List<Transform>();
        private int currentPatrolIndex = 0;
        private float nextActionTime;
        private float stuckTimer;
        private Vector3 lastPosition;
        
        private void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            health = GetComponent<HealthSystem>();
            weapon = GetComponent<WeaponSystem>();
            
            ApplyDifficulty();
            FindPatrolPoints();
            currentState = BotState.Patrol;
        }
        
        private void ApplyDifficulty()
        {
            switch (difficulty)
            {
                case Difficulty.Easy:
                    accuracy = 0.4f;
                    reactionTime = 1.0f;
                    detectionRange = 20f;
                    break;
                case Difficulty.Medium:
                    accuracy = 0.7f;
                    reactionTime = 0.5f;
                    detectionRange = 30f;
                    break;
                case Difficulty.Hard:
                    accuracy = 0.9f;
                    reactionTime = 0.2f;
                    detectionRange = 40f;
                    break;
            }
        }
        
        private void FindPatrolPoints()
        {
            var points = GameObject.FindGameObjectsWithTag("PatrolPoint");
            foreach (var p in points) patrolPoints.Add(p.transform);
            if (patrolPoints.Count == 0) CreateDefaultPatrol();
        }
        
        private void CreateDefaultPatrol()
        {
            for (int i = 0; i < 5; i++)
            {
                var point = new GameObject($"PatrolPoint_{i}");
                point.tag = "PatrolPoint";
                point.transform.position = transform.position + Random.insideUnitSphere * 20f;
                point.transform.position = new Vector3(point.transform.position.x, 0, point.transform.position.z);
                patrolPoints.Add(point.transform);
            }
        }
        
        private void Update()
        {
            if (health.IsDead) { currentState = BotState.Dead; return; }
            
            switch (currentState)
            {
                case BotState.Idle: HandleIdle(); break;
                case BotState.Patrol: HandlePatrol(); break;
                case BotState.Chase: HandleChase(); break;
                case BotState.Attack: HandleAttack(); break;
                case BotState.Defend: HandleDefend(); break;
            }
            
            CheckStuck();
        }
        
        private void HandleIdle()
        {
            if (Time.time < nextActionTime) return;
            currentState = BotState.Patrol;
        }
        
        private void HandlePatrol()
        {
            if (patrolPoints.Count == 0) return;
            
            if (!agent.pathPending && agent.remainingDistance < 0.5f)
            {
                currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Count;
                agent.SetDestination(patrolPoints[currentPatrolIndex].position);
            }
            
            TryDetectEnemy();
        }
        
        private void HandleChase()
        {
            if (currentTarget == null) { currentState = BotState.Patrol; return; }
            
            float distance = Vector3.Distance(transform.position, currentTarget.position);
            
            if (distance > detectionRange * 1.5f) { currentState = BotState.Patrol; currentTarget = null; return; }
            if (distance < attackRange) { currentState = BotState.Attack; return; }
            
            agent.SetDestination(currentTarget.position);
        }
        
        private void HandleAttack()
        {
            if (currentTarget == null) { currentState = BotState.Patrol; return; }
            
            float distance = Vector3.Distance(transform.position, currentTarget.position);
            
            if (distance > attackRange * 1.2f) { currentState = BotState.Chase; return; }
            
            transform.LookAt(new Vector3(currentTarget.position.x, transform.position.y, currentTarget.position.z));
            
            if (Time.time >= nextActionTime)
            {
                if (weapon != null)
                {
                    // Simulate shooting
                    if (Random.value < accuracy)
                    {
                        var targetHealth = currentTarget.GetComponent<HealthSystem>();
                        if (targetHealth != null && !targetHealth.IsDead)
                        {
                            float damage = 25f * (Random.value < 0.2f ? 4f : 1f);
                            targetHealth.TakeDamage((int)damage);
                        }
                    }
                }
                nextActionTime = Time.time + reactionTime + Random.Range(-0.1f, 0.1f);
            }
        }
        
        private void HandleDefend()
        {
            TryDetectEnemy();
        }
        
        private void TryDetectEnemy()
        {
            Collider[] colliders = Physics.OverlapSphere(transform.position, detectionRange);
            float closestDist = Mathf.Infinity;
            Transform closest = null;
            
            foreach (var col in colliders)
            {
                var enemyHealth = col.GetComponent<HealthSystem>();
                if (enemyHealth && enemyHealth.team != team && !enemyHealth.IsDead)
                {
                    float dist = Vector3.Distance(transform.position, col.transform.position);
                    if (dist < closestDist)
                    {
                        // Check line of sight
                        if (Physics.Linecast(transform.position + Vector3.up, col.transform.position + Vector3.up))
                        {
                            closestDist = dist;
                            closest = col.transform;
                        }
                    }
                }
            }
            
            if (closest != null)
            {
                currentTarget = closest;
                currentState = BotState.Chase;
            }
        }
        
        private void CheckStuck()
        {
            if (Vector3.Distance(transform.position, lastPosition) < 0.1f)
            {
                stuckTimer += Time.deltaTime;
                if (stuckTimer > 3f)
                {
                    // Unstick
                    agent.ResetPath();
                    Vector3 randomDir = Random.insideUnitSphere * 5f;
                    agent.SetDestination(transform.position + randomDir);
                    stuckTimer = 0;
                }
            }
            else
            {
                stuckTimer = 0;
            }
            lastPosition = transform.position;
        }
        
        public void SetTeam(Team t) { team = t; }
        public void SetDifficulty(Difficulty d) { difficulty = d; ApplyDifficulty(); }
    }
}
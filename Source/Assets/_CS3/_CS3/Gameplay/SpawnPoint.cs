using UnityEngine;
using CS3.Core;

namespace CS3.Gameplay
{
    public class SpawnPoint : MonoBehaviour
    {
        public Team team = Team.Spectator;
        
        public static Transform GetSpawnPoint(Team team)
        {
            var spawns = FindObjectsOfType<SpawnPoint>();
            var validSpawns = new System.Collections.Generic.List<SpawnPoint>();
            
            foreach (var spawn in spawns)
            {
                if (spawn.team == team) validSpawns.Add(spawn);
            }
            
            if (validSpawns.Count == 0) return null;
            return validSpawns[Random.Range(0, validSpawns.Count)].transform;
        }
    }
}

using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.AI;
using CS3.Core;
using CS3.Gameplay;

namespace CS3.Editor
{
    public class CompetitiveMapBuilder : ScriptableWizard
    {
        [Header("Map Settings")]
        public string mapName = "de_dust2_cs3";
        public Vector3 mapSize = new Vector3(200, 50, 200);
        public Material groundMaterial;
        public Material wallMaterial;
        public Material buildingMaterial;
        
        [Header("Gameplay")]
        public int tSpawnCount = 5;
        public int ctSpawnCount = 5;
        public int patrolPointCount = 10;
        
        [MenuItem("CS3/Build Competitive Map")]
        public static void ShowWizard()
        {
            ScriptableWizard.DisplayWizard<CompetitiveMapBuilder>("Build Map", "Create");
        }
        
        private void OnWizardCreate()
        {
            string scenePath = "Assets/_CS3/Scenes/Gameplay/" + mapName + ".unity";
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            
            CreateGround();
            CreateBombsites();
            CreateTSpawn();
            CreateCTSpawn();
            CreateLongA();
            CreateShortA();
            CreateMid();
            CreateTunnels();
            CreateBuildings();
            CreateProps();
            SetupNavMesh();
            SetupLighting();
            
            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log("Map created at: " + scenePath);
        }
        
        private void CreateGround()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(mapSize.x / 10, 1, mapSize.z / 10);
            if (groundMaterial)
            {
                var renderer = ground.GetComponent<Renderer>();
                if (renderer) renderer.material = groundMaterial;
            }
        }
        
        private void CreateBombsites()
        {
            CreateArea("Bombsite_A", new Vector3(60, 0, 60), new Vector3(20, 0.1f, 20), Color.red);
            CreateArea("Bombsite_B", new Vector3(-60, 0, 60), new Vector3(20, 0.1f, 20), Color.red);
        }
        
        private void CreateTSpawn()
        {
            var spawnParent = new GameObject("T_Spawn");
            for (int i = 0; i < tSpawnCount; i++)
            {
                var spawn = new GameObject($"TSpawn_{i}");
                spawn.tag = "Respawn";
                spawn.transform.position = new Vector3(0, 1, -80 + i * 2);
                spawn.transform.parent = spawnParent.transform;
                spawn.AddComponent<SpawnPoint>().team = Team.Terrorist;
            }
        }
        
        private void CreateCTSpawn()
        {
            var spawnParent = new GameObject("CT_Spawn");
            for (int i = 0; i < ctSpawnCount; i++)
            {
                var spawn = new GameObject($"CTSpawn_{i}");
                spawn.tag = "Respawn";
                spawn.transform.position = new Vector3(0, 1, 80 - i * 2);
                spawn.transform.parent = spawnParent.transform;
                spawn.AddComponent<SpawnPoint>().team = Team.CounterTerrorist;
            }
        }
        
        private void CreateLongA()
        {
            CreateWall("LongA_Wall_Left", new Vector3(40, 5, 0), new Vector3(1, 10, 60));
            CreateWall("LongA_Wall_Right", new Vector3(60, 5, 0), new Vector3(1, 10, 60));
            CreateBox("LongA_Pit", new Vector3(50, 0, 20), new Vector3(5, 2, 5));
        }
        
        private void CreateShortA()
        {
            CreateWall("ShortA_Wall", new Vector3(30, 5, 40), new Vector3(20, 10, 1));
            CreateStairs("ShortA_Stairs", new Vector3(35, 0, 50), 5, 5);
        }
        
        private void CreateMid()
        {
            CreateWall("Mid_Wall_Top", new Vector3(0, 5, 30), new Vector3(40, 10, 1));
            CreateWall("Mid_Wall_Bottom", new Vector3(0, 5, -30), new Vector3(40, 10, 1));
            CreateBox("Mid_Box", new Vector3(0, 0, 0), new Vector3(3, 2, 3));
        }
        
        private void CreateTunnels()
        {
            CreateWall("Upper_Tunnel_Wall", new Vector3(-40, 5, -20), new Vector3(20, 10, 1));
            CreateWall("Lower_Tunnel_Wall", new Vector3(-40, 5, -40), new Vector3(20, 10, 1));
        }
        
        private void CreateBuildings()
        {
            CreateBuilding("Building_A", new Vector3(70, 0, 70), new Vector3(20, 15, 20));
            CreateBuilding("Building_B", new Vector3(-70, 0, 70), new Vector3(20, 15, 20));
            CreateBuilding("Building_Mid", new Vector3(0, 0, 50), new Vector3(15, 12, 15));
        }
        
        private void CreateProps()
        {
            for (int i = 0; i < 10; i++)
            {
                CreateBox($"Crate_{i}", new Vector3(Random.Range(-50, 50), 0, Random.Range(-50, 50)), new Vector3(2, 2, 2));
            }
            
            for (int i = 0; i < patrolPointCount; i++)
            {
                var point = new GameObject($"PatrolPoint_{i}");
                point.tag = "PatrolPoint";
                point.transform.position = new Vector3(Random.Range(-80, 80), 0, Random.Range(-80, 80));
            }
        }
        
        private void CreateWall(string name, Vector3 pos, Vector3 size)
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.position = pos;
            wall.transform.localScale = size;
            if (wallMaterial)
            {
                var renderer = wall.GetComponent<Renderer>();
                if (renderer) renderer.material = wallMaterial;
            }
        }
        
        private void CreateBox(string name, Vector3 pos, Vector3 size)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.position = pos;
            box.transform.localScale = size;
        }
        
        private void CreateArea(string name, Vector3 pos, Vector3 size, Color color)
        {
            var area = GameObject.CreatePrimitive(PrimitiveType.Cube);
            area.name = name;
            area.transform.position = pos;
            area.transform.localScale = size;
            var renderer = area.GetComponent<Renderer>();
            if (renderer)
            {
                var mat = new Material(Shader.Find("Standard"));
                mat.color = new Color(color.r, color.g, color.b, 0.3f);
                renderer.material = mat;
            }
            DestroyImmediate(area.GetComponent<Collider>());
        }
        
        private void CreateBuilding(string name, Vector3 pos, Vector3 size)
        {
            var building = new GameObject(name);
            building.transform.position = pos;
            
            // Walls
            CreateChildWall(building, "Front", new Vector3(0, size.y/2, size.z/2), new Vector3(size.x, size.y, 0.5f));
            CreateChildWall(building, "Back", new Vector3(0, size.y/2, -size.z/2), new Vector3(size.x, size.y, 0.5f));
            CreateChildWall(building, "Left", new Vector3(-size.x/2, size.y/2, 0), new Vector3(0.5f, size.y, size.z));
            CreateChildWall(building, "Right", new Vector3(size.x/2, size.y/2, 0), new Vector3(0.5f, size.y, size.z));
        }
        
        private void CreateChildWall(GameObject parent, string name, Vector3 localPos, Vector3 size)
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.parent = parent.transform;
            wall.transform.localPosition = localPos;
            wall.transform.localScale = size;
            if (buildingMaterial)
            {
                var renderer = wall.GetComponent<Renderer>();
                if (renderer) renderer.material = buildingMaterial;
            }
        }
        
        private void CreateStairs(string name, Vector3 pos, float height, int steps)
        {
            var stairs = new GameObject(name);
            stairs.transform.position = pos;
            
            for (int i = 0; i < steps; i++)
            {
                var step = GameObject.CreatePrimitive(PrimitiveType.Cube);
                step.name = $"Step_{i}";
                step.transform.parent = stairs.transform;
                step.transform.localPosition = new Vector3(0, i * (height/steps), i * 0.5f);
                step.transform.localScale = new Vector3(3, height/steps, 0.5f);
            }
        }
        
        private void SetupNavMesh()
        {
            // NavMesh baking would be done here
            Debug.Log("NavMesh setup - bake manually or use NavMeshSurface");
        }
        
        private void SetupLighting()
        {
            // Add directional light
            var light = new GameObject("Directional Light");
            var lightComp = light.AddComponent<Light>();
            lightComp.type = LightType.Directional;
            lightComp.color = new Color(1f, 0.95f, 0.8f);
            lightComp.intensity = 1.2f;
            light.transform.rotation = Quaternion.Euler(50, -30, 0);
        }
    }
}
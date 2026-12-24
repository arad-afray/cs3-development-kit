using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.AI;
using CS3.Core;
using CS3.Gameplay;
using System.IO;

namespace CS3.Editor
{
    public class AutomatedMapBuilder
    {
        [MenuItem("CS3/Build Map Automated")]
        public static void BuildMapAutomated()
        {
            Debug.Log("Starting automated map build...");
            
            string scenePath = "Assets/_CS3/Scenes/Gameplay/CompetitiveMap.unity";
            
            // Ensure directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(scenePath));
            
            // Create new scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            
            // Create Ground
            CreateGround();
            
            // Create Bombsites
            CreateBombsite("Bombsite_A", new Vector3(60, 0, 60));
            CreateBombsite("Bombsite_B", new Vector3(-60, 0, 60));
            
            // Create Spawns
            CreateSpawns(Team.Terrorist, 5, new Vector3(0, 1, -80));
            CreateSpawns(Team.CounterTerrorist, 5, new Vector3(0, 1, 80));
            
            // Create Map Features
            CreateLongA();
            CreateShortA();
            CreateMid();
            CreateTunnels();
            CreateBuildings();
            CreateProps();
            
            // Setup Lighting
            SetupLighting();
            
            // Save scene
            EditorSceneManager.SaveScene(scene, scenePath);
            AssetDatabase.SaveAssets();
            
            Debug.Log("✅ Map built successfully at: " + scenePath);
        }
        
        static void CreateGround()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(20, 1, 20);
            ground.transform.position = new Vector3(0, -0.5f, 0);
            
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.76f, 0.70f, 0.50f);
            ground.GetComponent<Renderer>().material = mat;
        }
        
        static void CreateBombsite(string name, Vector3 pos)
        {
            var area = GameObject.CreatePrimitive(PrimitiveType.Cube);
            area.name = name;
            area.transform.position = pos;
            area.transform.localScale = new Vector3(20, 0.1f, 20);
            
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(1f, 0.2f, 0.2f, 0.5f);
            area.GetComponent<Renderer>().material = mat;
            
            // Add walls around bombsite
            CreateWall(name + "_Wall_N", pos + new Vector3(0, 2.5f, 10), new Vector3(20, 5, 1));
            CreateWall(name + "_Wall_S", pos + new Vector3(0, 2.5f, -10), new Vector3(20, 5, 1));
            CreateWall(name + "_Wall_E", pos + new Vector3(10, 2.5f, 0), new Vector3(1, 5, 20));
            CreateWall(name + "_Wall_W", pos + new Vector3(-10, 2.5f, 0), new Vector3(1, 5, 20));
        }
        
        static void CreateSpawns(Team team, int count, Vector3 startPos)
        {
            var parent = new GameObject(team == Team.Terrorist ? "T_Spawn" : "CT_Spawn");
            for (int i = 0; i < count; i++)
            {
                var spawn = new GameObject($"Spawn_{i}");
                spawn.transform.parent = parent.transform;
                spawn.transform.position = startPos + new Vector3(i * 2, 0, 0);
                spawn.AddComponent<SpawnPoint>().team = team;
            }
        }
        
        static void CreateLongA()
        {
            CreateWall("LongA_Wall_Left", new Vector3(40, 2.5f, 0), new Vector3(1, 5, 60));
            CreateWall("LongA_Wall_Right", new Vector3(60, 2.5f, 0), new Vector3(1, 5, 60));
        }
        
        static void CreateShortA()
        {
            CreateWall("ShortA_Wall", new Vector3(30, 5, 40), new Vector3(20, 10, 1));
        }
        
        static void CreateMid()
        {
            CreateWall("Mid_Wall_Top", new Vector3(0, 2.5f, 30), new Vector3(40, 5, 1));
            CreateWall("Mid_Wall_Bottom", new Vector3(0, 2.5f, -30), new Vector3(40, 5, 1));
            CreateBox("Mid_Box", new Vector3(0, 1, 0), new Vector3(3, 2, 3));
        }
        
        static void CreateTunnels()
        {
            CreateWall("Upper_Tunnel_Wall", new Vector3(-40, 2.5f, -20), new Vector3(20, 5, 1));
            CreateWall("Lower_Tunnel_Wall", new Vector3(-40, 2.5f, -40), new Vector3(20, 5, 1));
        }
        
        static void CreateBuildings()
        {
            CreateBuilding("Building_A", new Vector3(70, 0, 70), new Vector3(20, 15, 20));
            CreateBuilding("Building_B", new Vector3(-70, 0, 70), new Vector3(20, 15, 20));
            CreateBuilding("Building_Mid", new Vector3(0, 0, 50), new Vector3(15, 12, 15));
        }
        
        static void CreateProps()
        {
            for (int i = 0; i < 15; i++)
            {
                CreateBox($"Crate_{i}", new Vector3(Random.Range(-50, 50), 1, Random.Range(-50, 50)), new Vector3(2, 2, 2));
            }
        }
        
        static void CreateWall(string name, Vector3 pos, Vector3 size)
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.position = pos;
            wall.transform.localScale = size;
            
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.60f, 0.58f, 0.55f);
            wall.GetComponent<Renderer>().material = mat;
        }
        
        static void CreateBox(string name, Vector3 pos, Vector3 size)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.position = pos;
            box.transform.localScale = size;
            
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.55f, 0.35f, 0.20f);
            box.GetComponent<Renderer>().material = mat;
        }
        
        static void CreateBuilding(string name, Vector3 pos, Vector3 size)
        {
            var building = new GameObject(name);
            building.transform.position = pos;
            
            CreateChildWall(building, "Front", new Vector3(0, size.y/2, size.z/2), new Vector3(size.x, size.y, 0.5f));
            CreateChildWall(building, "Back", new Vector3(0, size.y/2, -size.z/2), new Vector3(size.x, size.y, 0.5f));
            CreateChildWall(building, "Left", new Vector3(-size.x/2, size.y/2, 0), new Vector3(0.5f, size.y, size.z));
            CreateChildWall(building, "Right", new Vector3(size.x/2, size.y/2, 0), new Vector3(0.5f, size.y, size.z));
        }
        
        static void CreateChildWall(GameObject parent, string name, Vector3 localPos, Vector3 size)
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.parent = parent.transform;
            wall.transform.localPosition = localPos;
            wall.transform.localScale = size;
            
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.60f, 0.58f, 0.55f);
            wall.GetComponent<Renderer>().material = mat;
        }
        
        static void SetupLighting()
        {
            var light = new GameObject("Directional Light");
            var lightComp = light.AddComponent<Light>();
            lightComp.type = LightType.Directional;
            lightComp.color = new Color(1f, 0.95f, 0.8f);
            lightComp.intensity = 1.2f;
            light.transform.rotation = Quaternion.Euler(50, -30, 0);
            
            // Add ambient light
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.8f, 0.75f, 0.65f);
            RenderSettings.fogDensity = 0.01f;
        }
    }
}
#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using IronDome.Core;
using IronDome.Missiles;
using IronDome.CameraSystem;
using IronDome.Input;
using IronDome.City;
using IronDome.UI;
using IronDome.Audio;

namespace IronDome.Editor
{
    public static class GameSceneSetup
    {
        [MenuItem("IronDome/Setup Game Scene (Full)")]
        public static void SetupFullGameScene()
        {
            if (!EditorUtility.DisplayDialog("Setup Game Scene",
                "This will create the full game scene with all managers, placeholder city, and UI. Continue?",
                "Yes", "Cancel"))
                return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "Game";

            CreateLighting();
            CreatePlaceholderCity();
            CreateManagers();
            CreatePlaceholderPrefabs();
            CreateUI();

            SetupPhysicsLayers();

            string scenePath = "Assets/_Project/Scenes/Game.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log($"Game scene created and saved to {scenePath}");
        }

        [MenuItem("IronDome/Setup Placeholder City Only")]
        public static void SetupPlaceholderCity()
        {
            CreatePlaceholderCity();
            Debug.Log("Placeholder city created");
        }

        [MenuItem("IronDome/Setup Physics Layers")]
        public static void SetupPhysicsLayers()
        {
            int interceptorLayer = LayerMask.NameToLayer("Interceptor");
            int ballisticLayer = LayerMask.NameToLayer("BallisticMissile");
            int selectableLayer = LayerMask.NameToLayer("Selectable");

            if (interceptorLayer < 0 || ballisticLayer < 0 || selectableLayer < 0)
            {
                Debug.LogWarning("Physics layers not found. Make sure Interceptor (6), BallisticMissile (7), Selectable (8) layers exist in TagManager.");
                return;
            }

            for (int i = 0; i < 32; i++)
            {
                Physics.IgnoreLayerCollision(selectableLayer, i, true);
            }

            for (int i = 0; i < 32; i++)
            {
                if (i != ballisticLayer)
                    Physics.IgnoreLayerCollision(interceptorLayer, i, true);
            }

            for (int i = 0; i < 32; i++)
            {
                if (i != interceptorLayer)
                    Physics.IgnoreLayerCollision(ballisticLayer, i, true);
            }

            Physics.IgnoreLayerCollision(interceptorLayer, ballisticLayer, false);

            Debug.Log("Physics layer collision matrix configured");
        }

        [MenuItem("IronDome/Create ScriptableObject Defaults")]
        public static void CreateDefaultScriptableObjects()
        {
            CreateAssetIfNeeded<IronDome.Data.MissileConfig>(
                "Assets/_Project/ScriptableObjects/MissileConfigs/DefaultMissile.asset");

            CreateAssetIfNeeded<IronDome.Data.InterceptorConfig>(
                "Assets/_Project/ScriptableObjects/MissileConfigs/DefaultInterceptor.asset");

            var diff = CreateAssetIfNeeded<IronDome.Data.DifficultyConfig>(
                "Assets/_Project/ScriptableObjects/DifficultyConfigs/DefaultDifficulty.asset");

            for (int i = 0; i < 10; i++)
            {
                string wavePath = $"Assets/_Project/ScriptableObjects/DifficultyConfigs/Wave_{i + 1:D2}.asset";
                var wave = CreateAssetIfNeeded<IronDome.Data.WaveConfig>(wavePath);

                switch (i)
                {
                    case 0: wave.missileCount = 1; wave.speedMultiplier = 0.7f; wave.spawnInterval = 5f; wave.approachAngleRange = 5f; break;
                    case 1: wave.missileCount = 1; wave.speedMultiplier = 0.8f; wave.spawnInterval = 4f; wave.approachAngleRange = 10f; break;
                    case 2: wave.missileCount = 1; wave.speedMultiplier = 1.0f; wave.spawnInterval = 3f; wave.approachAngleRange = 15f; break;
                    case 3: wave.missileCount = 2; wave.speedMultiplier = 1.0f; wave.spawnInterval = 3f; wave.approachAngleRange = 20f; break;
                    case 4: wave.missileCount = 2; wave.speedMultiplier = 1.1f; wave.spawnInterval = 2.5f; wave.approachAngleRange = 25f; break;
                    case 5: wave.missileCount = 2; wave.speedMultiplier = 1.2f; wave.spawnInterval = 2f; wave.approachAngleRange = 30f; break;
                    case 6: wave.missileCount = 3; wave.speedMultiplier = 1.2f; wave.spawnInterval = 2.5f; wave.approachAngleRange = 35f; break;
                    case 7: wave.missileCount = 3; wave.speedMultiplier = 1.3f; wave.spawnInterval = 2f; wave.approachAngleRange = 40f; break;
                    case 8: wave.missileCount = 3; wave.speedMultiplier = 1.4f; wave.spawnInterval = 1.5f; wave.approachAngleRange = 45f; break;
                    case 9: wave.missileCount = 4; wave.speedMultiplier = 1.5f; wave.spawnInterval = 1.5f; wave.approachAngleRange = 50f; break;
                }
                EditorUtility.SetDirty(wave);

                if (diff != null && !diff.waves.Contains(wave))
                    diff.waves.Add(wave);
            }

            if (diff != null)
                EditorUtility.SetDirty(diff);

            AssetDatabase.SaveAssets();
            Debug.Log("Default ScriptableObjects created");
        }

        private static void CreateLighting()
        {
            var lightObj = new GameObject("Directional Light");
            var light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.95f, 0.85f);
            light.intensity = 1.2f;
            light.shadows = LightShadows.Soft;
            lightObj.transform.rotation = Quaternion.Euler(40f, -30f, 0f);
        }

        private static void CreatePlaceholderCity()
        {
            var cityParent = new GameObject("City");
            cityParent.transform.position = Vector3.zero;

            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.parent = cityParent.transform;
            ground.transform.localScale = new Vector3(60f, 0.2f, 60f);
            ground.transform.position = new Vector3(0f, -0.1f, 0f);
            SetPlaceholderColor(ground, new Color(0.6f, 0.65f, 0.55f));

            CreateBuilding(cityParent.transform, "Azrieli_Tower1", new Vector3(-1f, 0f, 0f), new Vector3(2f, 12f, 2f), new Color(0.5f, 0.7f, 0.85f));
            CreateBuilding(cityParent.transform, "Azrieli_Tower2", new Vector3(1.5f, 0f, 0.5f), new Vector3(2f, 10f, 2f), new Color(0.5f, 0.7f, 0.85f));
            CreateBuilding(cityParent.transform, "Azrieli_Tower3", new Vector3(0.2f, 0f, 2f), new Vector3(1.8f, 11f, 1.8f), new Color(0.5f, 0.7f, 0.85f));

            CreateBuilding(cityParent.transform, "Building_1", new Vector3(-6f, 0f, -3f), new Vector3(3f, 6f, 3f), new Color(0.85f, 0.8f, 0.7f));
            CreateBuilding(cityParent.transform, "Building_2", new Vector3(5f, 0f, -2f), new Vector3(2.5f, 8f, 2.5f), new Color(0.9f, 0.85f, 0.75f));
            CreateBuilding(cityParent.transform, "Building_3", new Vector3(-4f, 0f, 4f), new Vector3(3f, 5f, 2f), new Color(0.88f, 0.82f, 0.72f));
            CreateBuilding(cityParent.transform, "Building_4", new Vector3(7f, 0f, 3f), new Vector3(2f, 7f, 3f), new Color(0.92f, 0.88f, 0.78f));
            CreateBuilding(cityParent.transform, "Building_5", new Vector3(-8f, 0f, -7f), new Vector3(4f, 4f, 3f), new Color(0.86f, 0.82f, 0.74f));
            CreateBuilding(cityParent.transform, "Building_6", new Vector3(3f, 0f, -7f), new Vector3(3f, 9f, 2f), new Color(0.82f, 0.78f, 0.68f));
            CreateBuilding(cityParent.transform, "Building_7", new Vector3(-3f, 0f, -8f), new Vector3(2f, 5f, 4f), new Color(0.9f, 0.86f, 0.76f));

            var launcher1 = new GameObject("Launcher_1");
            launcher1.transform.parent = cityParent.transform;
            launcher1.transform.position = new Vector3(-8f, 0f, -15f);

            var launcher2 = new GameObject("Launcher_2");
            launcher2.transform.parent = cityParent.transform;
            launcher2.transform.position = new Vector3(8f, 0f, -15f);
        }

        private static void CreateBuilding(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
        {
            var building = GameObject.CreatePrimitive(PrimitiveType.Cube);
            building.name = name;
            building.transform.parent = parent;
            building.transform.localScale = scale;
            building.transform.position = new Vector3(position.x, scale.y * 0.5f, position.z);
            SetPlaceholderColor(building, color);
        }

        private static void SetPlaceholderColor(GameObject obj, Color color)
        {
            var renderer = obj.GetComponent<Renderer>();
            if (renderer != null)
            {
                var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                mat.color = color;
                renderer.sharedMaterial = mat;
            }
        }

        private static void CreateManagers()
        {
            var managersObj = new GameObject("--- MANAGERS ---");

            var gameManager = new GameObject("GameManager");
            gameManager.transform.parent = managersObj.transform;
            gameManager.AddComponent<GameManager>();
            gameManager.AddComponent<ScoreManager>();

            var missileSpawner = new GameObject("MissileSpawner");
            missileSpawner.transform.parent = managersObj.transform;
            missileSpawner.AddComponent<MissileSpawner>();

            var interceptorManager = new GameObject("InterceptorManager");
            interceptorManager.transform.parent = managersObj.transform;
            interceptorManager.AddComponent<InterceptorManager>();

            var cameraObj = new GameObject("MainCamera");
            cameraObj.transform.parent = managersObj.transform;
            cameraObj.tag = "MainCamera";
            cameraObj.AddComponent<Camera>();
            cameraObj.AddComponent<CameraController>();

            var selectionHandler = new GameObject("InterceptorSelection");
            selectionHandler.transform.parent = managersObj.transform;
            selectionHandler.AddComponent<InterceptorSelectionHandler>();

            var flightInput = new GameObject("FlightInputHandler");
            flightInput.transform.parent = managersObj.transform;
            flightInput.AddComponent<FlightInputHandler>();

            var cityLife = new GameObject("CityLifeManager");
            cityLife.transform.parent = managersObj.transform;
            cityLife.AddComponent<CityLifeManager>();

            var audioManager = new GameObject("AudioManager");
            audioManager.transform.parent = managersObj.transform;
            audioManager.AddComponent<AudioManager>();
        }

        private static void CreatePlaceholderPrefabs()
        {
            EnsureFolderExists("Assets/_Project/Prefabs/Missiles");

            var missilePrefab = CreateMissilePrefab();
            PrefabUtility.SaveAsPrefabAsset(missilePrefab, "Assets/_Project/Prefabs/Missiles/BallisticMissile.prefab");
            Object.DestroyImmediate(missilePrefab);

            var interceptorPrefab = CreateInterceptorPrefab();
            PrefabUtility.SaveAsPrefabAsset(interceptorPrefab, "Assets/_Project/Prefabs/Missiles/Interceptor.prefab");
            Object.DestroyImmediate(interceptorPrefab);
        }

        private static GameObject CreateMissilePrefab()
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            obj.name = "BallisticMissile";
            obj.layer = LayerMask.NameToLayer("BallisticMissile");
            obj.transform.localScale = new Vector3(0.5f, 1.5f, 0.5f);

            Object.DestroyImmediate(obj.GetComponent<CapsuleCollider>());

            var triggerCollider = obj.AddComponent<SphereCollider>();
            triggerCollider.isTrigger = true;
            triggerCollider.radius = 1.5f;

            obj.AddComponent<BallisticMissile>();

            SetPlaceholderColor(obj, new Color(0.3f, 0.3f, 0.35f));
            return obj;
        }

        private static GameObject CreateInterceptorPrefab()
        {
            var obj = new GameObject("Interceptor");
            obj.layer = LayerMask.NameToLayer("Interceptor");

            var visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "Visual";
            visual.transform.parent = obj.transform;
            visual.transform.localScale = new Vector3(0.3f, 0.8f, 0.3f);
            visual.layer = LayerMask.NameToLayer("Interceptor");
            Object.DestroyImmediate(visual.GetComponent<CapsuleCollider>());
            SetPlaceholderColor(visual, new Color(0.9f, 0.95f, 1f));

            var interceptCollider = obj.AddComponent<SphereCollider>();
            interceptCollider.isTrigger = true;
            interceptCollider.radius = 2f;

            var selectableChild = new GameObject("SelectionCollider");
            selectableChild.transform.parent = obj.transform;
            selectableChild.layer = LayerMask.NameToLayer("Selectable");
            var selectionCollider = selectableChild.AddComponent<SphereCollider>();
            selectionCollider.radius = 5f;

            obj.AddComponent<InterceptorController>();
            return obj;
        }

        private static void CreateUI()
        {
            // UI Canvas will be created manually in Unity or via a separate UI setup
            // as programmatic Canvas creation in editor scripts is complex with URP
            Debug.Log("UI: Create Canvas manually in Unity. See MainMenuScreen, HUDManager, GameOverScreen, AlertNotification scripts.");
        }

        private static T CreateAssetIfNeeded<T>(string path) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;

            EnsureFolderExists(System.IO.Path.GetDirectoryName(path).Replace("\\", "/"));

            var asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void EnsureFolderExists(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;

            string[] parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
#endif

#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem.UI;
using TMPro;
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

            CreateDefaultScriptableObjects();
            CreateLighting();
            CreatePlaceholderCity();
            CreatePlaceholderPrefabs();
            CreateManagers();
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

        [MenuItem("IronDome/Setup Tel Aviv City")]
        public static void SetupTelAvivCity()
        {
            if (!EditorUtility.DisplayDialog("Setup Tel Aviv City",
                "This will replace placeholder buildings under the 'City' object with POLYGRUNT Low Poly assets arranged like the Azrieli area. Continue?",
                "Yes", "Cancel"))
                return;

            const string polygruntBase = "Assets/POLYGRUNT - Low Poly City Pack [3D Art]/Prefabs/";
            const string launcherPrefabPath = "Assets/Low Poly Missile Laucher/Missile.prefab";

            float scale = CalculatePolygruntScaleFactor(polygruntBase);

            var cityParent = GameObject.Find("City");
            if (cityParent == null)
            {
                cityParent = new GameObject("City");
                cityParent.transform.position = Vector3.zero;
            }

            ClearPlaceholderBuildings(cityParent.transform);

            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.parent = cityParent.transform;
            ground.transform.localScale = new Vector3(80f, 0.2f, 80f);
            ground.transform.position = new Vector3(0f, -0.1f, 0f);
            SetPlaceholderColor(ground, new Color(0.45f, 0.52f, 0.42f));

            // --- Azrieli Cluster (center) ---
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Office/building_office_four_sided_01_large_grey.prefab",
                "Azrieli_Round", new Vector3(0f, 0f, 1f), 0f, scale);
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Office/building_office_four_sided_02_large_blue.prefab",
                "Azrieli_Square", new Vector3(-4f, 0f, -1f), 45f, scale);
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Office/building_office_four_sided_03_large.prefab",
                "Azrieli_Triangle", new Vector3(3f, 0f, -1.5f), -30f, scale);

            // --- North offices (facing incoming missiles) ---
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Office/building_office_01_large_grey.prefab",
                "Office_N1", new Vector3(-10f, 0f, 14f), 0f, scale);
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Office/building_office_02_large_grey.prefab",
                "Office_N2", new Vector3(-3f, 0f, 16f), 90f, scale);
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Office/building_office_03_large.prefab",
                "Office_N3", new Vector3(5f, 0f, 15f), 180f, scale);
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Office/building_office_corner_01_large_grey.prefab",
                "Office_N4", new Vector3(13f, 0f, 12f), 270f, scale);

            // --- Medium offices (inner ring) ---
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Office/building_office_01_medium_grey.prefab",
                "Office_M1", new Vector3(-7f, 0f, 6f), 15f, scale);
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Office/building_office_02_medium_grey.prefab",
                "Office_M2", new Vector3(8f, 0f, 5f), 200f, scale);
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Office/building_office_corner_02_medium_grey.prefab",
                "Office_M3", new Vector3(6f, 0f, -5f), 120f, scale);
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Office/building_office_four_sided_01_medium_grey.prefab",
                "Office_M4", new Vector3(-8f, 0f, -3f), 60f, scale);

            // --- East apartments (HaShalom area) ---
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Apartment/building_apartment_03_stack_red.prefab",
                "Apartment_E1", new Vector3(16f, 0f, 6f), 0f, scale);
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Apartment/building_apartment_02_stack_grey.prefab",
                "Apartment_E2", new Vector3(18f, 0f, -2f), 90f, scale);
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Apartment/building_apartment_corner_01_stack_green.prefab",
                "Apartment_E3", new Vector3(15f, 0f, -8f), 0f, scale);

            // --- West apartments (museum / residential area) ---
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Apartment/building_apartment_03_grey.prefab",
                "Apartment_W1", new Vector3(-16f, 0f, 9f), 180f, scale);
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Apartment/building_apartment_corner_02_stack_green.prefab",
                "Apartment_W2", new Vector3(-18f, 0f, 2f), 90f, scale);
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Apartment/building_apartment_01_green.prefab",
                "Apartment_W3", new Vector3(-14f, 0f, -6f), 0f, scale);

            // --- South shops (Sarona area) ---
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Shops/shop_01_medium.prefab",
                "Shop_S1", new Vector3(-6f, 0f, -12f), 0f, scale);
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Shops/shop_03_medium.prefab",
                "Shop_S2", new Vector3(0f, 0f, -11f), 90f, scale);
            PlacePrefab(cityParent.transform, polygruntBase + "Buildings/Shops/shop_05_medium.prefab",
                "Shop_S3", new Vector3(6f, 0f, -13f), 180f, scale);

            // --- Ayalon Highway (road segments running north-south at X=10) ---
            var roadsParent = new GameObject("Roads");
            roadsParent.transform.parent = cityParent.transform;
            roadsParent.transform.localPosition = Vector3.zero;

            for (int i = -3; i <= 3; i++)
            {
                float z = i * 5f * scale * 70f;
                PlacePrefab(roadsParent.transform, polygruntBase + "Environment/road_white_lines_01.prefab",
                    $"Road_{i + 4}", new Vector3(10f, 0.01f, z), 0f, scale);
            }

            // --- Sidewalks along the road ---
            for (int i = -2; i <= 2; i++)
            {
                float z = i * 5f * scale * 70f;
                PlacePrefab(roadsParent.transform, polygruntBase + "Environment/sidewalk_01.prefab",
                    $"Sidewalk_L_{i + 3}", new Vector3(8f, 0.01f, z), 0f, scale);
                PlacePrefab(roadsParent.transform, polygruntBase + "Environment/sidewalk_01.prefab",
                    $"Sidewalk_R_{i + 3}", new Vector3(12f, 0.01f, z), 180f, scale);
            }

            // --- Props ---
            var propsParent = new GameObject("Props");
            propsParent.transform.parent = cityParent.transform;
            propsParent.transform.localPosition = Vector3.zero;

            PlacePrefab(propsParent.transform, polygruntBase + "Props/traffic_light_01.prefab",
                "TrafficLight_1", new Vector3(9f, 0f, 8f), 0f, scale);
            PlacePrefab(propsParent.transform, polygruntBase + "Props/traffic_light_01.prefab",
                "TrafficLight_2", new Vector3(9f, 0f, -4f), 180f, scale);
            PlacePrefab(propsParent.transform, polygruntBase + "Props/traffic_light_02.prefab",
                "TrafficLight_3", new Vector3(11f, 0f, 2f), 90f, scale);
            PlacePrefab(propsParent.transform, polygruntBase + "Props/traffic_light_02.prefab",
                "TrafficLight_4", new Vector3(11f, 0f, -10f), 270f, scale);

            PlacePrefab(propsParent.transform, polygruntBase + "Environment/tree_01.prefab",
                "Tree_1", new Vector3(-2f, 0f, -10f), 0f, scale);
            PlacePrefab(propsParent.transform, polygruntBase + "Environment/tree_02.prefab",
                "Tree_2", new Vector3(3f, 0f, -9f), 45f, scale);
            PlacePrefab(propsParent.transform, polygruntBase + "Environment/tree_03.prefab",
                "Tree_3", new Vector3(-12f, 0f, -3f), 120f, scale);
            PlacePrefab(propsParent.transform, polygruntBase + "Environment/tree_04.prefab",
                "Tree_4", new Vector3(14f, 0f, 3f), 200f, scale);
            PlacePrefab(propsParent.transform, polygruntBase + "Environment/tree_01.prefab",
                "Tree_5", new Vector3(-5f, 0f, 8f), 90f, scale);
            PlacePrefab(propsParent.transform, polygruntBase + "Environment/tree_02.prefab",
                "Tree_6", new Vector3(7f, 0f, 10f), 270f, scale);
            PlacePrefab(propsParent.transform, polygruntBase + "Environment/tree_03.prefab",
                "Tree_7", new Vector3(-15f, 0f, 12f), 60f, scale);
            PlacePrefab(propsParent.transform, polygruntBase + "Environment/tree_04.prefab",
                "Tree_8", new Vector3(18f, 0f, 8f), 150f, scale);

            PlacePrefab(propsParent.transform, polygruntBase + "Props/parkbench_01.prefab",
                "Bench_1", new Vector3(-3f, 0f, -11f), 0f, scale);
            PlacePrefab(propsParent.transform, polygruntBase + "Props/parkbench_02.prefab",
                "Bench_2", new Vector3(4f, 0f, -10f), 90f, scale);

            PlacePrefab(propsParent.transform, polygruntBase + "Props/light_pole_01.prefab",
                "LightPole_1", new Vector3(9f, 0f, 12f), 0f, scale);
            PlacePrefab(propsParent.transform, polygruntBase + "Props/light_pole_01.prefab",
                "LightPole_2", new Vector3(9f, 0f, 4f), 0f, scale);
            PlacePrefab(propsParent.transform, polygruntBase + "Props/light_pole_01.prefab",
                "LightPole_3", new Vector3(9f, 0f, -6f), 0f, scale);
            PlacePrefab(propsParent.transform, polygruntBase + "Props/light_pole_01.prefab",
                "LightPole_4", new Vector3(9f, 0f, -14f), 0f, scale);

            // --- Vehicles (parked/on road) ---
            var vehiclesParent = new GameObject("Vehicles");
            vehiclesParent.transform.parent = cityParent.transform;
            vehiclesParent.transform.localPosition = Vector3.zero;

            PlacePrefab(vehiclesParent.transform, polygruntBase + "Vehicles/Fixed Wheels/sedan_fixed_wheels_white.prefab",
                "Car_1", new Vector3(10f, 0.05f, 6f), 0f, scale);
            PlacePrefab(vehiclesParent.transform, polygruntBase + "Vehicles/Fixed Wheels/sedan_fixed_wheels_blue.prefab",
                "Car_2", new Vector3(10f, 0.05f, -5f), 0f, scale);
            PlacePrefab(vehiclesParent.transform, polygruntBase + "Vehicles/Fixed Wheels/sedan_fixed_wheels_yellow.prefab",
                "Car_3", new Vector3(10f, 0.05f, 12f), 180f, scale);
            PlacePrefab(vehiclesParent.transform, polygruntBase + "Vehicles/Fixed Wheels/bus_fixed_wheels_green.prefab",
                "Bus_1", new Vector3(10f, 0.05f, -10f), 0f, scale);

            // --- Launchers ---
            var launcher1 = GameObject.Find("Launcher_1");
            var launcher2 = GameObject.Find("Launcher_2");

            if (launcher1 == null)
            {
                launcher1 = new GameObject("Launcher_1");
                launcher1.transform.parent = cityParent.transform;
                launcher1.transform.position = new Vector3(-8f, 0f, -18f);
            }
            if (launcher2 == null)
            {
                launcher2 = new GameObject("Launcher_2");
                launcher2.transform.parent = cityParent.transform;
                launcher2.transform.position = new Vector3(8f, 0f, -18f);
            }

            var launcherPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(launcherPrefabPath);
            if (launcherPrefab != null)
            {
                PlaceLauncherModel(launcher1.transform, launcherPrefab, scale);
                PlaceLauncherModel(launcher2.transform, launcherPrefab, scale);
            }
            else
            {
                Debug.LogWarning($"[SetupTelAvivCity] Launcher prefab not found at {launcherPrefabPath}. Launchers left empty.");
            }

            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            Debug.Log($"[SetupTelAvivCity] Tel Aviv city placed with scale factor {scale:F4}. Remember to save the scene (Ctrl+S).");
        }

        private static float CalculatePolygruntScaleFactor(string polygruntBase)
        {
            const float targetHeight = 14f;
            const float fallbackScale = 0.15f;

            string refPath = polygruntBase + "Buildings/Office/building_office_four_sided_01_large_grey.prefab";
            var refPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(refPath);
            if (refPrefab == null)
            {
                Debug.LogWarning("[CalculatePolygruntScaleFactor] Reference building not found, using fallback scale.");
                return fallbackScale;
            }

            var meshFilter = refPrefab.GetComponentInChildren<MeshFilter>();
            if (meshFilter == null || meshFilter.sharedMesh == null)
            {
                Debug.LogWarning("[CalculatePolygruntScaleFactor] No mesh found on reference building, using fallback scale.");
                return fallbackScale;
            }

            float rawHeight = meshFilter.sharedMesh.bounds.size.y;
            if (rawHeight < 0.01f)
            {
                Debug.LogWarning("[CalculatePolygruntScaleFactor] Mesh height too small, using fallback scale.");
                return fallbackScale;
            }

            float computed = targetHeight / rawHeight;
            Debug.Log($"[CalculatePolygruntScaleFactor] Raw height={rawHeight:F2}, target={targetHeight}, scale={computed:F4}");
            return computed;
        }

        private static void ClearPlaceholderBuildings(Transform cityParent)
        {
            var toDestroy = new System.Collections.Generic.List<GameObject>();
            for (int i = 0; i < cityParent.childCount; i++)
            {
                var child = cityParent.GetChild(i).gameObject;
                string name = child.name;
                if (name == "Launcher_1" || name == "Launcher_2")
                    continue;
                toDestroy.Add(child);
            }
            foreach (var obj in toDestroy)
                Object.DestroyImmediate(obj);
        }

        private static GameObject PlacePrefab(Transform parent, string prefabPath, string name,
            Vector3 position, float yRotation, float scaleFactor)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogWarning($"[PlacePrefab] Prefab not found: {prefabPath}");
                return null;
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            instance.name = name;
            instance.transform.localPosition = position;
            instance.transform.localRotation = Quaternion.Euler(0f, yRotation, 0f);
            instance.transform.localScale = Vector3.one * scaleFactor;
            return instance;
        }

        private static void PlaceLauncherModel(Transform launcherParent, GameObject launcherPrefab, float scaleFactor)
        {
            foreach (Transform child in launcherParent)
                Object.DestroyImmediate(child.gameObject);

            var model = (GameObject)PrefabUtility.InstantiatePrefab(launcherPrefab, launcherParent);
            model.name = "LauncherModel";
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = Vector3.one * scaleFactor * 2f;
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
            var missileConfig = CreateAssetIfNeeded<IronDome.Data.MissileConfig>(
                "Assets/_Project/ScriptableObjects/MissileConfigs/DefaultMissile.asset");
            missileConfig.speed = 4f;
            missileConfig.rotationSpeed = 2f;
            missileConfig.scoreValue = 100;
            missileConfig.explosionRadius = 3f;
            missileConfig.colliderRadius = 1.5f;
            EditorUtility.SetDirty(missileConfig);

            var interceptorConfig = CreateAssetIfNeeded<IronDome.Data.InterceptorConfig>(
                "Assets/_Project/ScriptableObjects/MissileConfigs/DefaultInterceptor.asset");
            interceptorConfig.orbitSpeed = 30f;
            interceptorConfig.orbitAltitude = 15f;
            interceptorConfig.orbitRadius = 25f;
            interceptorConfig.flightSpeed = 25f;
            interceptorConfig.turnSpeed = 150f;
            interceptorConfig.selectionColliderRadius = 5f;
            interceptorConfig.interceptionColliderRadius = 4f;
            interceptorConfig.maxFlightDistance = 150f;
            interceptorConfig.replacementDelay = 2f;
            interceptorConfig.launchArcDuration = 1.5f;
            interceptorConfig.aimAssistConeAngle = 45f;
            interceptorConfig.aimAssistStrength = 0.7f;
            interceptorConfig.aimAssistMinStrength = 0.15f;
            interceptorConfig.aimAssistDecayPerWave = 0.05f;
            interceptorConfig.aimAssistRange = 120f;
            EditorUtility.SetDirty(interceptorConfig);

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

        private static Shader FindSafeShader(string preferred)
        {
            var shader = Shader.Find(preferred);
            if (shader != null) return shader;
            shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader != null) return shader;
            shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader != null) return shader;
            return Shader.Find("Unlit/Color");
        }

        private static void SetPlaceholderColor(GameObject obj, Color color)
        {
            var renderer = obj.GetComponent<Renderer>();
            if (renderer != null)
            {
                var shader = FindSafeShader("Universal Render Pipeline/Lit");
                var mat = new Material(shader);
                mat.color = color;
                renderer.sharedMaterial = mat;
            }
        }

        private static void CreateManagers()
        {
            var managersObj = new GameObject("--- MANAGERS ---");

            // -- Load ScriptableObject configs --
            var difficultyConfig = AssetDatabase.LoadAssetAtPath<IronDome.Data.DifficultyConfig>(
                "Assets/_Project/ScriptableObjects/DifficultyConfigs/DefaultDifficulty.asset");
            var missileConfig = AssetDatabase.LoadAssetAtPath<IronDome.Data.MissileConfig>(
                "Assets/_Project/ScriptableObjects/MissileConfigs/DefaultMissile.asset");
            var interceptorConfig = AssetDatabase.LoadAssetAtPath<IronDome.Data.InterceptorConfig>(
                "Assets/_Project/ScriptableObjects/MissileConfigs/DefaultInterceptor.asset");
            var missilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Project/Prefabs/Missiles/BallisticMissile.prefab");
            var interceptorPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Project/Prefabs/Missiles/Interceptor.prefab");

            // -- GameManager + ScoreManager --
            var gameManagerObj = new GameObject("GameManager");
            gameManagerObj.transform.parent = managersObj.transform;
            var gmComp = gameManagerObj.AddComponent<GameManager>();
            var scoreComp = gameManagerObj.AddComponent<ScoreManager>();

            var gmSO = new SerializedObject(gmComp);
            if (difficultyConfig != null)
                gmSO.FindProperty("difficultyConfig").objectReferenceValue = difficultyConfig;
            gmSO.FindProperty("scoreManager").objectReferenceValue = scoreComp;
            gmSO.ApplyModifiedProperties();

            // -- MissileSpawner + ObjectPool --
            var missileSpawnerObj = new GameObject("MissileSpawner");
            missileSpawnerObj.transform.parent = managersObj.transform;
            var poolComp = missileSpawnerObj.AddComponent<ObjectPool>();
            var spawnerComp = missileSpawnerObj.AddComponent<MissileSpawner>();

            var poolSO = new SerializedObject(poolComp);
            if (missilePrefab != null)
                poolSO.FindProperty("prefab").objectReferenceValue = missilePrefab;
            poolSO.ApplyModifiedProperties();

            var spawnerSO = new SerializedObject(spawnerComp);
            spawnerSO.FindProperty("missilePool").objectReferenceValue = poolComp;
            if (difficultyConfig != null)
                spawnerSO.FindProperty("difficultyConfig").objectReferenceValue = difficultyConfig;
            if (missileConfig != null)
                spawnerSO.FindProperty("missileConfig").objectReferenceValue = missileConfig;
            spawnerSO.ApplyModifiedProperties();

            // -- InterceptorManager --
            var interceptorManagerObj = new GameObject("InterceptorManager");
            interceptorManagerObj.transform.parent = managersObj.transform;
            var intMgrComp = interceptorManagerObj.AddComponent<InterceptorManager>();

            var launcher1 = GameObject.Find("Launcher_1");
            var launcher2 = GameObject.Find("Launcher_2");

            var intMgrSO = new SerializedObject(intMgrComp);
            if (interceptorConfig != null)
                intMgrSO.FindProperty("interceptorConfig").objectReferenceValue = interceptorConfig;
            if (interceptorPrefab != null)
                intMgrSO.FindProperty("interceptorPrefab").objectReferenceValue = interceptorPrefab;

            var launchersProp = intMgrSO.FindProperty("launcherPositions");
            int launcherCount = (launcher1 != null ? 1 : 0) + (launcher2 != null ? 1 : 0);
            launchersProp.arraySize = launcherCount;
            int idx = 0;
            if (launcher1 != null)
                launchersProp.GetArrayElementAtIndex(idx++).objectReferenceValue = launcher1.transform;
            if (launcher2 != null)
                launchersProp.GetArrayElementAtIndex(idx++).objectReferenceValue = launcher2.transform;
            intMgrSO.ApplyModifiedProperties();

            // -- Camera --
            var cameraObj = new GameObject("MainCamera");
            cameraObj.transform.parent = managersObj.transform;
            cameraObj.tag = "MainCamera";
            var cam = cameraObj.AddComponent<Camera>();
            cameraObj.AddComponent<AudioListener>();
            cameraObj.AddComponent<CameraController>();

            // -- InterceptorSelection --
            var selectionObj = new GameObject("InterceptorSelection");
            selectionObj.transform.parent = managersObj.transform;
            var selComp = selectionObj.AddComponent<InterceptorSelectionHandler>();

            var selSO = new SerializedObject(selComp);
            selSO.FindProperty("interceptorManager").objectReferenceValue = intMgrComp;
            selSO.FindProperty("mainCamera").objectReferenceValue = cam;
            selSO.ApplyModifiedProperties();

            // -- FlightInputHandler --
            var flightInputObj = new GameObject("FlightInputHandler");
            flightInputObj.transform.parent = managersObj.transform;
            var flightComp = flightInputObj.AddComponent<FlightInputHandler>();

            var flightSO = new SerializedObject(flightComp);
            flightSO.FindProperty("interceptorManager").objectReferenceValue = intMgrComp;
            flightSO.ApplyModifiedProperties();

            // -- CityLifeManager --
            var cityLife = new GameObject("CityLifeManager");
            cityLife.transform.parent = managersObj.transform;
            cityLife.AddComponent<CityLifeManager>();

            // -- AudioManager --
            var audioManagerObj = new GameObject("AudioManager");
            audioManagerObj.transform.parent = managersObj.transform;
            var audioMgrComp = audioManagerObj.AddComponent<AudioManager>();

            var sfxSource = audioManagerObj.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            var uiSource = audioManagerObj.AddComponent<AudioSource>();
            uiSource.playOnAwake = false;
            uiSource.spatialBlend = 0f;
            var ambientSource = audioManagerObj.AddComponent<AudioSource>();
            ambientSource.playOnAwake = false;
            ambientSource.loop = true;
            ambientSource.spatialBlend = 0f;

            var audioSO = new SerializedObject(audioMgrComp);
            audioSO.FindProperty("sfxSource").objectReferenceValue = sfxSource;
            audioSO.FindProperty("uiSource").objectReferenceValue = uiSource;
            audioSO.FindProperty("ambientSource").objectReferenceValue = ambientSource;

            var soundLib = AssetDatabase.LoadAssetAtPath<IronDome.Data.SoundLibrary>(
                "Assets/_Project/ScriptableObjects/AudioConfigs/DefaultSoundLibrary.asset");
            if (soundLib == null)
            {
                soundLib = CreateAssetIfNeeded<IronDome.Data.SoundLibrary>(
                    "Assets/_Project/ScriptableObjects/AudioConfigs/DefaultSoundLibrary.asset");
            }
            if (soundLib != null)
                audioSO.FindProperty("soundLibrary").objectReferenceValue = soundLib;
            audioSO.ApplyModifiedProperties();

            // -- ExplosionManager --
            var explosionMgrObj = new GameObject("ExplosionManager");
            explosionMgrObj.transform.parent = managersObj.transform;
            var explMgrComp = explosionMgrObj.AddComponent<ExplosionManager>();

            var interceptionVFXPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Project/Prefabs/VFX/InterceptionExplosion.prefab");
            var cityHitVFXPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Project/Prefabs/VFX/CityHitExplosion.prefab");

            var explSO = new SerializedObject(explMgrComp);
            if (interceptionVFXPrefab != null)
                explSO.FindProperty("interceptionExplosionPrefab").objectReferenceValue = interceptionVFXPrefab;
            if (cityHitVFXPrefab != null)
                explSO.FindProperty("cityHitExplosionPrefab").objectReferenceValue = cityHitVFXPrefab;
            explSO.ApplyModifiedProperties();
        }

        private static void CreatePlaceholderPrefabs()
        {
            EnsureFolderExists("Assets/_Project/Prefabs/Missiles");
            EnsureFolderExists("Assets/_Project/Prefabs/VFX");

            var missilePrefab = CreateMissilePrefab();
            PrefabUtility.SaveAsPrefabAsset(missilePrefab, "Assets/_Project/Prefabs/Missiles/BallisticMissile.prefab");
            Object.DestroyImmediate(missilePrefab);

            var interceptorPrefab = CreateInterceptorPrefab();
            PrefabUtility.SaveAsPrefabAsset(interceptorPrefab, "Assets/_Project/Prefabs/Missiles/Interceptor.prefab");
            Object.DestroyImmediate(interceptorPrefab);

            var interceptionVFX = CreateInterceptionExplosionPrefab();
            PrefabUtility.SaveAsPrefabAsset(interceptionVFX, "Assets/_Project/Prefabs/VFX/InterceptionExplosion.prefab");
            Object.DestroyImmediate(interceptionVFX);

            var cityHitVFX = CreateCityHitExplosionPrefab();
            PrefabUtility.SaveAsPrefabAsset(cityHitVFX, "Assets/_Project/Prefabs/VFX/CityHitExplosion.prefab");
            Object.DestroyImmediate(cityHitVFX);
        }

        private static GameObject CreateMissilePrefab()
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            obj.name = "BallisticMissile";
            obj.layer = LayerMask.NameToLayer("BallisticMissile");
            obj.transform.localScale = new Vector3(1.0f, 3.0f, 1.0f);

            Object.DestroyImmediate(obj.GetComponent<CapsuleCollider>());

            var triggerCollider = obj.AddComponent<SphereCollider>();
            triggerCollider.isTrigger = true;
            triggerCollider.radius = 1.5f;

            var rb = obj.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            var missileComp = obj.AddComponent<BallisticMissile>();

            var missileConfig = AssetDatabase.LoadAssetAtPath<IronDome.Data.MissileConfig>(
                "Assets/_Project/ScriptableObjects/MissileConfigs/DefaultMissile.asset");
            if (missileConfig != null)
            {
                var so = new SerializedObject(missileComp);
                so.FindProperty("config").objectReferenceValue = missileConfig;
                so.ApplyModifiedProperties();
            }

            SetPlaceholderColor(obj, new Color(0.05f, 0.05f, 0.05f));

            var trail = obj.AddComponent<TrailRenderer>();
            trail.time = 2f;
            trail.startWidth = 0.6f;
            trail.endWidth = 0.1f;
            trail.material = new Material(FindSafeShader("Universal Render Pipeline/Unlit"));
            trail.startColor = new Color(0.15f, 0.02f, 0.02f, 0.9f);
            trail.endColor = new Color(0.05f, 0.05f, 0.05f, 0f);
            trail.minVertexDistance = 0.5f;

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
            interceptCollider.radius = 4f;

            var rb = obj.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            var selectableChild = new GameObject("SelectionCollider");
            selectableChild.transform.parent = obj.transform;
            selectableChild.layer = LayerMask.NameToLayer("Selectable");
            var selectionCollider = selectableChild.AddComponent<SphereCollider>();
            selectionCollider.radius = 5f;

            var intComp = obj.AddComponent<InterceptorController>();

            var interceptorConfig = AssetDatabase.LoadAssetAtPath<IronDome.Data.InterceptorConfig>(
                "Assets/_Project/ScriptableObjects/MissileConfigs/DefaultInterceptor.asset");
            if (interceptorConfig != null)
            {
                var so = new SerializedObject(intComp);
                so.FindProperty("config").objectReferenceValue = interceptorConfig;
                so.ApplyModifiedProperties();
            }

            var trail = obj.AddComponent<TrailRenderer>();
            trail.time = 0.8f;
            trail.startWidth = 0.25f;
            trail.endWidth = 0.02f;
            trail.material = new Material(FindSafeShader("Universal Render Pipeline/Unlit"));
            trail.startColor = new Color(0.8f, 0.9f, 1f, 0.9f);
            trail.endColor = new Color(0.5f, 0.7f, 1f, 0f);
            trail.minVertexDistance = 0.3f;

            return obj;
        }

        [MenuItem("IronDome/Setup UI Canvas")]
        public static void SetupUICanvas()
        {
            CreateUI();
            Debug.Log("UI Canvas created with all panels. Wire up remaining references in the Inspector.");
        }

        private static void CreateUI()
        {
            var canvasObj = new GameObject("GameCanvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();

            // -- Main Menu Panel --
            var menuPanel = CreatePanel(canvasObj.transform, "MainMenuPanel");
            var menuScreen = menuPanel.AddComponent<MainMenuScreen>();

            var titleTMP = CreateTMPText(menuPanel.transform, "TitleText", "IRON DOME DEFENDER",
                new Vector2(0, 120), 60, FontStyles.Bold, TextAlignmentOptions.Center);

            var tapTMP = CreateTMPText(menuPanel.transform, "TapToPlayText", "TAP TO PLAY",
                new Vector2(0, -20), 36, FontStyles.Normal, TextAlignmentOptions.Center);

            var highScoreTMP = CreateTMPText(menuPanel.transform, "HighScoreText", "",
                new Vector2(0, -100), 28, FontStyles.Normal, TextAlignmentOptions.Center);

            var menuSO = new SerializedObject(menuScreen);
            menuSO.FindProperty("titleText").objectReferenceValue = titleTMP;
            menuSO.FindProperty("tapToPlayText").objectReferenceValue = tapTMP;
            menuSO.FindProperty("highScoreText").objectReferenceValue = highScoreTMP;
            var scoreManager = Object.FindAnyObjectByType<ScoreManager>();
            if (scoreManager != null)
                menuSO.FindProperty("scoreManager").objectReferenceValue = scoreManager;
            menuSO.ApplyModifiedProperties();

            // -- HUD Panel --
            var hudPanel = CreatePanel(canvasObj.transform, "HUDPanel");
            var hudManager = hudPanel.AddComponent<HUDManager>();

            var scoreTMP = CreateTMPText(hudPanel.transform, "ScoreText", "0",
                new Vector2(0, -40), 48, FontStyles.Bold, TextAlignmentOptions.Center);
            var scoreRect = scoreTMP.GetComponent<RectTransform>();
            scoreRect.anchorMin = new Vector2(0.5f, 1f);
            scoreRect.anchorMax = new Vector2(0.5f, 1f);
            scoreRect.anchoredPosition = new Vector2(0, -40);

            var waveTMP = CreateTMPText(hudPanel.transform, "WaveText", "WAVE 1",
                new Vector2(0, -90), 28, FontStyles.Normal, TextAlignmentOptions.Center);
            var waveRect = waveTMP.GetComponent<RectTransform>();
            waveRect.anchorMin = new Vector2(0.5f, 1f);
            waveRect.anchorMax = new Vector2(0.5f, 1f);
            waveRect.anchoredPosition = new Vector2(0, -90);
            waveTMP.gameObject.SetActive(false);

            var streakTMP = CreateTMPText(hudPanel.transform, "StreakText", "",
                new Vector2(0, -130), 24, FontStyles.Italic, TextAlignmentOptions.Center);
            var streakRect = streakTMP.GetComponent<RectTransform>();
            streakRect.anchorMin = new Vector2(0.5f, 1f);
            streakRect.anchorMax = new Vector2(0.5f, 1f);
            streakRect.anchoredPosition = new Vector2(0, -130);
            streakTMP.color = new Color(1f, 0.8f, 0.2f);
            streakTMP.gameObject.SetActive(false);

            var hudSO = new SerializedObject(hudManager);
            hudSO.FindProperty("scoreText").objectReferenceValue = scoreTMP;
            hudSO.FindProperty("waveText").objectReferenceValue = waveTMP;
            hudSO.FindProperty("streakText").objectReferenceValue = streakTMP;
            hudSO.ApplyModifiedProperties();

            hudPanel.SetActive(false);

            // -- Game Over Panel --
            var gameOverPanel = CreatePanel(canvasObj.transform, "GameOverPanel");

            var darkOverlay = new GameObject("DarkOverlay");
            darkOverlay.transform.SetParent(gameOverPanel.transform, false);
            var overlayImg = darkOverlay.AddComponent<Image>();
            overlayImg.color = new Color(0, 0, 0, 0.7f);
            var overlayRect = darkOverlay.GetComponent<RectTransform>();
            overlayRect.anchorMin = Vector2.zero;
            overlayRect.anchorMax = Vector2.one;
            overlayRect.sizeDelta = Vector2.zero;

            var gameOverScreen = gameOverPanel.AddComponent<GameOverScreen>();

            var gameOverTitle = CreateTMPText(gameOverPanel.transform, "GameOverTitle", "GAME OVER",
                new Vector2(0, 150), 64, FontStyles.Bold, TextAlignmentOptions.Center);

            var finalScoreTMP = CreateTMPText(gameOverPanel.transform, "FinalScoreText", "0",
                new Vector2(0, 60), 48, FontStyles.Bold, TextAlignmentOptions.Center);

            var bestScoreTMP = CreateTMPText(gameOverPanel.transform, "HighScoreText", "BEST: 0",
                new Vector2(0, 10), 28, FontStyles.Normal, TextAlignmentOptions.Center);

            var waveReachedTMP = CreateTMPText(gameOverPanel.transform, "WaveReachedText", "WAVE 1",
                new Vector2(0, -30), 24, FontStyles.Normal, TextAlignmentOptions.Center);

            var newHighTMP = CreateTMPText(gameOverPanel.transform, "NewHighScoreText", "NEW HIGH SCORE!",
                new Vector2(0, -70), 32, FontStyles.Bold, TextAlignmentOptions.Center);
            newHighTMP.color = new Color(1f, 0.85f, 0.1f);
            newHighTMP.gameObject.SetActive(false);

            var playAgainBtn = CreateButton(gameOverPanel.transform, "PlayAgainButton", "PLAY AGAIN",
                new Vector2(0, -140), new Vector2(300, 60));

            var mainMenuBtn = CreateButton(gameOverPanel.transform, "MainMenuButton", "MAIN MENU",
                new Vector2(0, -220), new Vector2(200, 45));

            var goSO = new SerializedObject(gameOverScreen);
            goSO.FindProperty("finalScoreText").objectReferenceValue = finalScoreTMP;
            goSO.FindProperty("highScoreText").objectReferenceValue = bestScoreTMP;
            goSO.FindProperty("waveReachedText").objectReferenceValue = waveReachedTMP;
            goSO.FindProperty("newHighScoreText").objectReferenceValue = newHighTMP;
            goSO.FindProperty("playAgainButton").objectReferenceValue = playAgainBtn.GetComponent<Button>();
            goSO.FindProperty("mainMenuButton").objectReferenceValue = mainMenuBtn.GetComponent<Button>();
            if (scoreManager != null)
                goSO.FindProperty("scoreManager").objectReferenceValue = scoreManager;
            goSO.ApplyModifiedProperties();

            gameOverPanel.SetActive(false);

            // -- Alert Panel --
            var alertPanel = CreatePanel(canvasObj.transform, "AlertPanel");
            var alertNotification = alertPanel.AddComponent<AlertNotification>();

            var phoneFrame = new GameObject("PhoneFrame");
            phoneFrame.transform.SetParent(alertPanel.transform, false);
            var phoneImg = phoneFrame.AddComponent<Image>();
            phoneImg.color = new Color(0.15f, 0.15f, 0.15f, 0.95f);
            var phoneRect = phoneFrame.GetComponent<RectTransform>();
            phoneRect.anchorMin = new Vector2(1f, 1f);
            phoneRect.anchorMax = new Vector2(1f, 1f);
            phoneRect.pivot = new Vector2(1f, 1f);
            phoneRect.sizeDelta = new Vector2(400, 120);
            phoneRect.anchoredPosition = new Vector2(400, 0);

            var alertTitle = CreateTMPText(phoneFrame.transform, "AlertTitleText",
                "\u05d4\u05ea\u05e8\u05d0\u05d4 - \u05d9\u05e8\u05d9 \u05e8\u05e7\u05d8\u05d5\u05ea",
                new Vector2(0, 15), 24, FontStyles.Bold, TextAlignmentOptions.Center);
            alertTitle.color = Color.white;
            alertTitle.enableAutoSizing = true;
            alertTitle.fontSizeMin = 14;
            alertTitle.fontSizeMax = 24;

            var alertSubtitle = CreateTMPText(phoneFrame.transform, "AlertSubtitleText",
                "Alert - Rocket Fire",
                new Vector2(0, -25), 18, FontStyles.Normal, TextAlignmentOptions.Center);
            alertSubtitle.color = new Color(0.8f, 0.8f, 0.8f);

            var alertSO = new SerializedObject(alertNotification);
            alertSO.FindProperty("phoneFrame").objectReferenceValue = phoneRect;
            alertSO.ApplyModifiedProperties();

            alertPanel.SetActive(false);

            // -- Flight Controls (Joystick + Self-Destruct) --
            var flightControlsPanel = CreatePanel(canvasObj.transform, "FlightControlsPanel");

            var joystickBG = new GameObject("JoystickBackground");
            joystickBG.transform.SetParent(flightControlsPanel.transform, false);
            var jsBGImg = joystickBG.AddComponent<Image>();
            jsBGImg.color = new Color(1, 1, 1, 0.3f);
            var jsBGRect = joystickBG.GetComponent<RectTransform>();
            jsBGRect.anchorMin = new Vector2(0, 0);
            jsBGRect.anchorMax = new Vector2(0, 0);
            jsBGRect.pivot = new Vector2(0, 0);
            jsBGRect.sizeDelta = new Vector2(200, 200);
            jsBGRect.anchoredPosition = new Vector2(40, 40);

            var joystickHandle = new GameObject("JoystickHandle");
            joystickHandle.transform.SetParent(joystickBG.transform, false);
            var jsHandleImg = joystickHandle.AddComponent<Image>();
            jsHandleImg.color = new Color(1, 1, 1, 0.7f);
            var jsHandleRect = joystickHandle.GetComponent<RectTransform>();
            jsHandleRect.sizeDelta = new Vector2(80, 80);
            jsHandleRect.anchoredPosition = Vector2.zero;

            var joystickComp = flightControlsPanel.AddComponent<VirtualJoystick>();
            var jsSO = new SerializedObject(joystickComp);
            jsSO.FindProperty("background").objectReferenceValue = jsBGRect;
            jsSO.FindProperty("handle").objectReferenceValue = jsHandleRect;
            var flightHandler = Object.FindAnyObjectByType<FlightInputHandler>();
            if (flightHandler != null)
                jsSO.FindProperty("flightInputHandler").objectReferenceValue = flightHandler;
            jsSO.ApplyModifiedProperties();

            var detonateContainer = new GameObject("DetonateButtonContainer");
            detonateContainer.transform.SetParent(flightControlsPanel.transform, false);
            var detContainerRect = detonateContainer.GetComponent<RectTransform>();
            if (detContainerRect == null)
                detContainerRect = detonateContainer.AddComponent<RectTransform>();
            detContainerRect.anchorMin = new Vector2(1, 0);
            detContainerRect.anchorMax = new Vector2(1, 0);
            detContainerRect.pivot = new Vector2(1, 0);
            detContainerRect.sizeDelta = new Vector2(140, 140);
            detContainerRect.anchoredPosition = new Vector2(-40, 40);

            var detonateBtn = CreateButton(detonateContainer.transform, "DetonateButton", "X",
                Vector2.zero, new Vector2(120, 120));
            var detBtnImg = detonateBtn.GetComponent<Image>();
            detBtnImg.color = new Color(0.8f, 0.2f, 0.2f, 0.8f);
            var detBtnRect = detonateBtn.GetComponent<RectTransform>();
            detBtnRect.anchoredPosition = Vector2.zero;
            var detText = detonateBtn.GetComponentInChildren<TextMeshProUGUI>();
            if (detText != null) detText.fontSize = 48;

            var selfDestruct = flightControlsPanel.AddComponent<SelfDestructButton>();
            var sdSO = new SerializedObject(selfDestruct);
            sdSO.FindProperty("button").objectReferenceValue = detonateBtn.GetComponent<Button>();
            var intManager = Object.FindAnyObjectByType<InterceptorManager>();
            if (intManager != null)
                sdSO.FindProperty("interceptorManager").objectReferenceValue = intManager;
            sdSO.FindProperty("buttonContainer").objectReferenceValue = detonateContainer;
            sdSO.ApplyModifiedProperties();

            joystickBG.SetActive(false);
            joystickHandle.SetActive(false);
            detonateContainer.SetActive(false);

            // -- UIManager --
            var uiManager = canvasObj.AddComponent<UIManager>();
            var uiSO = new SerializedObject(uiManager);
            uiSO.FindProperty("mainMenuPanel").objectReferenceValue = menuPanel;
            uiSO.FindProperty("hudPanel").objectReferenceValue = hudPanel;
            uiSO.FindProperty("gameOverPanel").objectReferenceValue = gameOverPanel;
            uiSO.FindProperty("alertPanel").objectReferenceValue = alertPanel;
            uiSO.ApplyModifiedProperties();

            // -- EventSystem --
            if (Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystem.AddComponent<InputSystemUIInputModule>();
            }

            Debug.Log("UI Canvas created with Main Menu, HUD, Game Over, Alert, and Flight Controls panels.");
        }

        private static GameObject CreatePanel(Transform parent, string name)
        {
            var panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
            rect.anchoredPosition = Vector2.zero;
            return panel;
        }

        private static TextMeshProUGUI CreateTMPText(Transform parent, string name, string text,
            Vector2 position, float fontSize, FontStyles style, TextAlignmentOptions alignment)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var tmp = obj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.alignment = alignment;
            tmp.color = Color.white;
            var rect = obj.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(800, fontSize + 20);
            rect.anchoredPosition = position;
            return tmp;
        }

        private static GameObject CreateButton(Transform parent, string name, string label,
            Vector2 position, Vector2 size)
        {
            var btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent, false);
            var img = btnObj.AddComponent<Image>();
            img.color = new Color(0.2f, 0.5f, 0.8f, 0.9f);
            var btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = img;
            var rect = btnObj.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.anchoredPosition = position;

            var textObj = new GameObject("Text");
            textObj.transform.SetParent(btnObj.transform, false);
            var tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 24;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            var textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;

            return btnObj;
        }

        private static GameObject CreateInterceptionExplosionPrefab()
        {
            var obj = new GameObject("InterceptionExplosion");
            var ps = obj.AddComponent<ParticleSystem>();

            var main = ps.main;
            main.duration = 0.5f;
            main.startLifetime = 0.4f;
            main.startSpeed = 8f;
            main.startSize = 0.6f;
            main.maxParticles = 30;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = true;
            main.loop = false;
            main.stopAction = ParticleSystemStopAction.Disable;
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(1f, 0.8f, 0.2f, 1f),
                new Color(1f, 0.5f, 0.1f, 1f)
            );

            var emission = ps.emission;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 25) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.5f;

            var sizeOverLife = ps.sizeOverLifetime;
            sizeOverLife.enabled = true;
            sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));

            var colorOverLife = ps.colorOverLifetime;
            colorOverLife.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(new Color(1f, 0.9f, 0.4f), 0f), new GradientColorKey(new Color(1f, 0.3f, 0.05f), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
            );
            colorOverLife.color = grad;

            var renderer = obj.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(FindSafeShader("Universal Render Pipeline/Unlit"));
            renderer.material.color = new Color(1f, 0.7f, 0.3f);

            var light = ps.lights;
            light.enabled = true;
            light.ratio = 0.1f;
            light.intensity = new ParticleSystem.MinMaxCurve(2f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));
            light.range = new ParticleSystem.MinMaxCurve(5f);
            light.maxLights = 1;

            return obj;
        }

        private static GameObject CreateCityHitExplosionPrefab()
        {
            var obj = new GameObject("CityHitExplosion");
            var ps = obj.AddComponent<ParticleSystem>();

            var main = ps.main;
            main.duration = 1f;
            main.startLifetime = 0.8f;
            main.startSpeed = 12f;
            main.startSize = 1f;
            main.maxParticles = 50;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = true;
            main.loop = false;
            main.stopAction = ParticleSystemStopAction.Disable;
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(1f, 0.3f, 0.05f, 1f),
                new Color(0.9f, 0.15f, 0.02f, 1f)
            );

            var emission = ps.emission;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 45) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 1f;

            var sizeOverLife = ps.sizeOverLifetime;
            sizeOverLife.enabled = true;
            sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1.5f, 1f, 0f));

            var colorOverLife = ps.colorOverLifetime;
            colorOverLife.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(new Color(1f, 0.6f, 0.1f), 0f), new GradientColorKey(new Color(0.3f, 0.1f, 0.05f), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
            );
            colorOverLife.color = grad;

            var renderer = obj.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(FindSafeShader("Universal Render Pipeline/Unlit"));
            renderer.material.color = new Color(1f, 0.4f, 0.1f);

            return obj;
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

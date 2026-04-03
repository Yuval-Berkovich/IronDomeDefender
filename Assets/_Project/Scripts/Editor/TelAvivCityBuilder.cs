#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace IronDome.Editor
{
    /// <summary>
    /// Procedurally builds a Tel Aviv–style low-poly city using the POLYGRUNT asset pack.
    /// Menu: IronDome ▶ Build Tel Aviv City
    ///
    /// Layout (top-down):
    ///   West (-X) = Mediterranean sea
    ///   East (+X) = direction missiles approach from
    ///   Center     = Azrieli / downtown core (tall offices)
    ///   Inner ring = medium offices + tall apartments
    ///   Outer ring = residential apartments + houses + shops
    ///
    /// One click generates the full city. Re-running clears and rebuilds.
    /// </summary>
    public static class TelAvivCityBuilder
    {
        // ── Asset base path ──────────────────────────────────────────────
        private const string PG = "Assets/POLYGRUNT - Low Poly City Pack [3D Art]/Prefabs/";

        // ── Grid parameters ───────────────────────────────────────────────
        // 5×5 blocks.  Change SPACING to spread/tighten the city.
        private const int   COLS    = 5;
        private const int   ROWS    = 5;
        private const float SPACING = 22f;   // world units, center-to-center of adjacent blocks

        // ── Seeded random so each rebuild is identical ────────────────────
        private static System.Random _rng;

        // ─────────────────────────────────────────────────────────────────
        [MenuItem("IronDome/Build Tel Aviv City")]
        public static void BuildTelAvivCity()
        {
            if (!EditorUtility.DisplayDialog(
                "Build Tel Aviv City",
                "This will clear the existing 'City' object and rebuild it using POLYGRUNT assets.\n\nContinue?",
                "Build", "Cancel")) return;

            _rng = new System.Random(42); // deterministic seed

            // ── Parent object ─────────────────────────────────────────────
            var cityGO = GameObject.Find("City");
            if (cityGO != null) Undo.DestroyObjectImmediate(cityGO);
            cityGO = new GameObject("City");
            Undo.RegisterCreatedObjectUndo(cityGO, "Build Tel Aviv City");

            // ── Ground plane ──────────────────────────────────────────────
            PlaceGround(cityGO.transform);

            // ── Sea to the west ───────────────────────────────────────────
            PlaceSea(cityGO.transform);

            // ── Road grid ─────────────────────────────────────────────────
            var roadsGO = new GameObject("Roads");
            roadsGO.transform.parent = cityGO.transform;
            PlaceRoads(roadsGO.transform);

            // ── Buildings ─────────────────────────────────────────────────
            var buildingsGO = new GameObject("Buildings");
            buildingsGO.transform.parent = cityGO.transform;
            PlaceBuildings(buildingsGO.transform);

            // ── Props (trees, poles, bus stops, billboards) ───────────────
            var propsGO = new GameObject("Props");
            propsGO.transform.parent = cityGO.transform;
            PlaceProps(propsGO.transform);

            // ── Parked & moving vehicles ──────────────────────────────────
            var vehiclesGO = new GameObject("Vehicles");
            vehiclesGO.transform.parent = cityGO.transform;
            PlaceVehicles(vehiclesGO.transform);

            // ── Clouds ────────────────────────────────────────────────────
            PlaceClouds(cityGO.transform);

            // ── Launchers ─────────────────────────────────────────────────
            EnsureLaunchers(cityGO.transform);

            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            Debug.Log("[TelAvivCityBuilder] City built. Press Ctrl+S to save the scene.");
        }

        // ═══════════════════════════════════════════════════════════════════
        // Ground
        // ═══════════════════════════════════════════════════════════════════
        private static void PlaceGround(Transform parent)
        {
            // A flat concrete-grey ground covering the whole city footprint
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.parent = parent;
            // Plane default is 10×10 units; scale to cover city + sea
            ground.transform.localScale  = new Vector3(16f, 1f, 16f); // 160×160
            ground.transform.localPosition = new Vector3(-10f, -0.05f, 0f);
            SetColor(ground, new Color(0.55f, 0.54f, 0.52f));
        }

        // ═══════════════════════════════════════════════════════════════════
        // Sea
        // ═══════════════════════════════════════════════════════════════════
        private static void PlaceSea(Transform parent)
        {
            // Try POLYGRUNT sea prefab first, fall back to a blue plane
            var seaPrefab = Load(PG + "Environment/sea.prefab");
            if (seaPrefab != null)
            {
                var sea = Place(parent, seaPrefab, "Sea",
                    new Vector3(-75f, -0.1f, 0f), 0f);
                sea.transform.localScale = new Vector3(5f, 1f, 8f);
            }
            else
            {
                var sea = GameObject.CreatePrimitive(PrimitiveType.Plane);
                sea.name = "Sea";
                sea.transform.parent = parent;
                sea.transform.localScale  = new Vector3(6f, 1f, 16f);
                sea.transform.localPosition = new Vector3(-75f, -0.15f, 0f);
                SetColor(sea, new Color(0.18f, 0.45f, 0.72f));
            }

            // Beach strip between sea and city
            var beach = GameObject.CreatePrimitive(PrimitiveType.Plane);
            beach.name = "Beach";
            beach.transform.parent = parent;
            beach.transform.localScale  = new Vector3(2f, 1f, 16f);
            beach.transform.localPosition = new Vector3(-55f, -0.05f, 0f);
            SetColor(beach, new Color(0.88f, 0.82f, 0.65f));
        }

        // ═══════════════════════════════════════════════════════════════════
        // Road grid
        // ═══════════════════════════════════════════════════════════════════
        private static void PlaceRoads(Transform parent)
        {
            // Actual road tile prefabs (confirmed to exist)
            string[] hRoads = {
                PG + "Environment/road_white_lines_01.prefab",
                PG + "Environment/road_white_lines_02.prefab",
                PG + "Environment/road_01.prefab",
            };
            string[] vRoads = {
                PG + "Environment/road_02.prefab",
                PG + "Environment/road_03.prefab",
                PG + "Environment/road_white_lines_01.prefab",
            };

            // Road extent: go slightly beyond the building grid
            float halfW = (COLS / 2f) * SPACING + SPACING * 0.7f;
            float halfH = (ROWS / 2f) * SPACING + SPACING * 0.7f;

            int tileIdx = 0;

            // Horizontal roads (along X axis, placed at each row boundary)
            for (int row = -ROWS / 2; row <= ROWS / 2; row++)
            {
                float z = row * SPACING;
                var rdPfb = Load(hRoads[tileIdx % hRoads.Length]);
                tileIdx++;

                if (rdPfb == null) continue;

                // Tile the road across the X extent
                float roadTileWidth = 8f; // approximate POLYGRUNT road tile length
                int tilesNeeded = Mathf.CeilToInt((halfW * 2f) / roadTileWidth) + 2;
                for (int t = -tilesNeeded / 2; t <= tilesNeeded / 2; t++)
                {
                    float x = t * roadTileWidth;
                    Place(parent, rdPfb, $"Road_H_r{row}_t{t}",
                          new Vector3(x, 0.01f, z), 0f);
                }
            }

            // Vertical roads (along Z axis, placed at each column boundary)
            for (int col = -COLS / 2; col <= COLS / 2; col++)
            {
                float x = col * SPACING;
                var rdPfb = Load(vRoads[tileIdx % vRoads.Length]);
                tileIdx++;

                if (rdPfb == null) continue;

                int tilesNeeded = Mathf.CeilToInt((halfH * 2f) / 8f) + 2;
                for (int t = -tilesNeeded / 2; t <= tilesNeeded / 2; t++)
                {
                    float z = t * 8f;
                    Place(parent, rdPfb, $"Road_V_c{col}_t{t}",
                          new Vector3(x, 0.01f, z), 90f);
                }
            }

            // Sidewalks on the main road (column 0 = center north-south avenue)
            var swPfb = Load(PG + "Environment/sidewalk_01.prefab");
            if (swPfb != null)
            {
                for (int t = -6; t <= 6; t++)
                {
                    float z = t * 8f;
                    Place(parent, swPfb, $"SW_L_{t}", new Vector3(-3.5f, 0.01f, z), 90f);
                    Place(parent, swPfb, $"SW_R_{t}", new Vector3( 3.5f, 0.01f, z), 270f);
                }
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        // Buildings  (5×5 grid)
        // ═══════════════════════════════════════════════════════════════════
        private static void PlaceBuildings(Transform parent)
        {
            // Confirmed existing office prefabs (large)
            string[] officeLarge = {
                PG + "Buildings/Office/building_office_01_large_grey.prefab",
                PG + "Buildings/Office/building_office_02_large_grey.prefab",
                PG + "Buildings/Office/building_office_01_large_orange.prefab",
                PG + "Buildings/Office/building_office_02_large_blue.prefab",
                PG + "Buildings/Office/building_office_03_large.prefab",
            };
            string[] officeMedium = {
                PG + "Buildings/Office/building_office_01_medium_grey.prefab",
                PG + "Buildings/Office/building_office_02_medium_grey.prefab",
                PG + "Buildings/Office/building_office_01_medium_orange.prefab",
                PG + "Buildings/Office/building_office_02_medium_red.prefab",
                PG + "Buildings/Office/building_office_03_medium.prefab",
            };
            string[] apartmentTall = {
                PG + "Buildings/Apartment/building_apartment_03_stack_grey.prefab",
                PG + "Buildings/Apartment/building_apartment_03_stack_green.prefab",
                PG + "Buildings/Apartment/building_apartment_02_stack_red.prefab",
                PG + "Buildings/Apartment/building_apartment_02_stack_yellow.prefab",
                PG + "Buildings/Apartment/building_apartment_03_stack_red.prefab",
                PG + "Buildings/Apartment/building_apartment_corner_01_stack_grey.prefab",
            };
            string[] apartmentShort = {
                PG + "Buildings/Apartment/building_apartment_01_grey.prefab",
                PG + "Buildings/Apartment/building_apartment_01_green.prefab",
                PG + "Buildings/Apartment/building_apartment_02_yellow.prefab",
                PG + "Buildings/Apartment/building_apartment_01_red.prefab",
                PG + "Buildings/Apartment/building_apartment_corner_02_green.prefab",
            };
            string[] residential = {
                PG + "Buildings/house_01_blue.prefab",
                PG + "Buildings/house_01_green.prefab",
                PG + "Buildings/house_01_red.prefab",
                PG + "Buildings/house_01_yellow.prefab",
                PG + "Buildings/super_market.prefab",
                PG + "Buildings/Shops/shop_01_medium.prefab",
                PG + "Buildings/Shops/shop_03_medium.prefab",
            };

            // Special landmarks (placed only once)
            string cityHall    = PG + "Buildings/city_hall.prefab";
            string hospital    = PG + "Buildings/hospital.prefab";
            string police      = PG + "Buildings/police_station.prefab";
            string fire        = PG + "Buildings/fire_station.prefab";

            int halfC = COLS / 2; // 2
            int halfR = ROWS / 2; // 2

            for (int col = -halfC; col <= halfC; col++)
            {
                for (int row = -halfR; row <= halfR; row++)
                {
                    float x = col * SPACING;
                    float z = row * SPACING;
                    float rot = RandChoice(new float[] { 0f, 90f, 180f, 270f });

                    int dist = Mathf.Abs(col) + Mathf.Abs(row); // Manhattan distance from center

                    string prefabPath;
                    string goName;

                    if (col == 0 && row == 0)
                    {
                        // Downtown center: city hall or the tallest office
                        prefabPath = cityHall;
                        goName = "CityHall";
                        rot = 0f;
                    }
                    else if (col == -halfC && row == -halfR)
                    {
                        prefabPath = hospital;
                        goName = "Hospital";
                        rot = 0f;
                    }
                    else if (col == halfC && row == -halfR)
                    {
                        prefabPath = police;
                        goName = "PoliceStation";
                        rot = 180f;
                    }
                    else if (col == halfC && row == halfR)
                    {
                        prefabPath = fire;
                        goName = "FireStation";
                        rot = 90f;
                    }
                    else if (dist == 1)
                    {
                        // Inner ring: large offices
                        prefabPath = RandPath(officeLarge);
                        goName = $"Office_L_{col}_{row}";
                    }
                    else if (dist == 2)
                    {
                        // Mid ring: medium offices + tall apartments (50/50)
                        prefabPath = _rng.Next(2) == 0 ? RandPath(officeMedium) : RandPath(apartmentTall);
                        goName = $"Mid_{col}_{row}";
                    }
                    else
                    {
                        // Outer ring: residential / short apartments
                        prefabPath = _rng.Next(3) == 0 ? RandPath(residential) : RandPath(apartmentShort);
                        goName = $"Residential_{col}_{row}";
                    }

                    var pfb = Load(prefabPath);

                    // Fallback: if prefab missing, try a confirmed-safe apartment
                    if (pfb == null)
                        pfb = Load(PG + "Buildings/Apartment/building_apartment_01_grey.prefab");

                    if (pfb != null)
                    {
                        // Place with slight random offset inside the block to break uniformity
                        float jx = (float)(_rng.NextDouble() * 2 - 1) * 1.5f;
                        float jz = (float)(_rng.NextDouble() * 2 - 1) * 1.5f;
                        Place(parent, pfb, goName, new Vector3(x + jx, 0f, z + jz), rot);
                    }
                    else
                    {
                        Debug.LogWarning($"[CityBuilder] Could not load any building for cell ({col},{row}).");
                    }
                }
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        // Props
        // ═══════════════════════════════════════════════════════════════════
        private static void PlaceProps(Transform parent)
        {
            var treePrefabs = new string[]
            {
                PG + "Environment/tree_01.prefab",
                PG + "Environment/tree_02.prefab",
                PG + "Environment/tree_03.prefab",
                PG + "Environment/tree_04.prefab",
            };

            string lightPole  = PG + "Props/light_pole_01.prefab";
            string lightPole2 = PG + "Props/light_pole_02.prefab";
            string busStop    = PG + "Props/city_bus_stop.prefab";
            string billboard  = PG + "Props/Billboards/billboard_big_body.prefab";
            string hydrant    = PG + "Props/hydrant.prefab";

            // Trees – line both sides of the main north-south avenue (x≈±4.5)
            var treePfb = Load(RandPath(treePrefabs));
            if (treePfb != null)
            {
                for (int i = -5; i <= 5; i++)
                {
                    float z = i * 8f;
                    Place(parent, Load(RandPath(treePrefabs)) ?? treePfb,
                          $"Tree_L_{i}", new Vector3(-4.5f, 0f, z), (float)(_rng.NextDouble() * 360));
                    Place(parent, Load(RandPath(treePrefabs)) ?? treePfb,
                          $"Tree_R_{i}", new Vector3( 4.5f, 0f, z), (float)(_rng.NextDouble() * 360));
                }
            }

            // Trees scattered in the outer quarters
            foreach (var pos in new[] {
                new Vector3(-38f, 0f,  35f), new Vector3(-35f, 0f, -30f),
                new Vector3( 38f, 0f,  32f), new Vector3( 36f, 0f, -36f),
                new Vector3(-20f, 0f,  40f), new Vector3( 22f, 0f, -40f),
                new Vector3(-42f, 0f,   5f), new Vector3(-40f, 0f, -10f),
                new Vector3(  8f, 0f,  40f), new Vector3(-10f, 0f,  42f),
            })
            {
                var pfb = Load(RandPath(treePrefabs));
                if (pfb != null)
                    Place(parent, pfb, "ScatterTree", pos, (float)(_rng.NextDouble() * 360));
            }

            // Light poles along roads
            var polePfb = Load(lightPole) ?? Load(lightPole2);
            if (polePfb != null)
            {
                float[] poleZ = { -38f, -22f, -8f, 8f, 22f, 38f };
                foreach (float z in poleZ)
                {
                    Place(parent, polePfb, $"Pole_L_{z}", new Vector3(-3f, 0f, z), 0f);
                    Place(parent, polePfb, $"Pole_R_{z}", new Vector3( 3f, 0f, z), 180f);
                }
            }

            // Bus stops at major intersections
            var busPfb = Load(busStop);
            if (busPfb != null)
            {
                Place(parent, busPfb, "BusStop_N", new Vector3( 3.5f, 0f,  22f), 270f);
                Place(parent, busPfb, "BusStop_S", new Vector3(-3.5f, 0f, -22f), 90f);
                Place(parent, busPfb, "BusStop_E", new Vector3( 22f,  0f,  3.5f), 180f);
                Place(parent, busPfb, "BusStop_W", new Vector3(-22f,  0f, -3.5f), 0f);
            }

            // Billboards on the eastern edge (visible from the missile approach direction)
            var bbPfb = Load(billboard);
            if (bbPfb != null)
            {
                Place(parent, bbPfb, "Billboard_1", new Vector3( 48f, 0f,  15f), 270f);
                Place(parent, bbPfb, "Billboard_2", new Vector3( 48f, 0f, -15f), 270f);
            }

            // Fire hydrants scattered on sidewalks
            var hPfb = Load(hydrant);
            if (hPfb != null)
            {
                foreach (var p in new[] {
                    new Vector3( 3.5f, 0f,  10f), new Vector3(-3.5f, 0f, -10f),
                    new Vector3( 3.5f, 0f, -25f), new Vector3(-3.5f, 0f,  25f),
                })
                    Place(parent, hPfb, "Hydrant", p, 0f);
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        // Vehicles
        // ═══════════════════════════════════════════════════════════════════
        private static void PlaceVehicles(Transform parent)
        {
            string[] cars = {
                PG + "Vehicles/Fixed Wheels/sedan_fixed_wheels_white.prefab",
                PG + "Vehicles/Fixed Wheels/sedan_fixed_wheels_blue.prefab",
                PG + "Vehicles/Fixed Wheels/sedan_fixed_wheels_yellow.prefab",
                PG + "Vehicles/Fixed Wheels/hatchback_fixed_wheels_green.prefab",
                PG + "Vehicles/Fixed Wheels/suv_fixed_wheels_black.prefab",
                PG + "Vehicles/Fixed Wheels/suv_fixed_wheels_grey.prefab",
                PG + "Vehicles/Fixed Wheels/taxi_01_fixed_wheels_yellow.prefab",
                PG + "Vehicles/Fixed Wheels/taxi_02_fixed_wheels_black.prefab",
            };

            string busPath = PG + "Vehicles/Fixed Wheels/bus_fixed_wheels_green.prefab";

            // Cars parked or driving on the main avenue (x≈1.5, pointing along Z)
            for (int i = -5; i <= 5; i++)
            {
                float z = i * 8f + (float)(_rng.NextDouble() * 2 - 1);
                var pfb = Load(RandPath(cars));
                if (pfb != null)
                    Place(parent, pfb, $"Car_{i}", new Vector3(1.5f, 0.05f, z), 0f);
            }

            // A bus on the cross street
            var bus = Load(busPath);
            if (bus != null)
            {
                Place(parent, bus, "Bus_1", new Vector3(-10f, 0.05f,  2f), 90f);
                Place(parent, bus, "Bus_2", new Vector3( 10f, 0.05f, -2f), 270f);
            }

            // Scattered parked cars in residential zones
            var parked = new (float x, float z, float rot)[]
            {
                ( 19f, 26f,  0f), (-19f,-26f,  0f),
                ( 26f, 12f, 90f), (-26f,-12f, 90f),
                (-19f, 26f, 180f),( 19f,-26f,180f),
                (-26f, 12f,270f), ( 26f,-12f,270f),
                ( 34f,  8f, 90f), (-34f,- 8f,270f),
            };
            foreach (var (px, pz, prot) in parked)
            {
                var pfb = Load(RandPath(cars));
                if (pfb != null)
                    Place(parent, pfb, "Parked", new Vector3(px, 0.05f, pz), prot);
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        // Clouds
        // ═══════════════════════════════════════════════════════════════════
        private static void PlaceClouds(Transform parent)
        {
            string[] cloudPaths = {
                PG + "Environment/clouds_01.prefab",
                PG + "Environment/clouds_02.prefab",
                PG + "Environment/clouds_03.prefab",
            };

            var positions = new Vector3[]
            {
                new Vector3(-30f, 50f, -60f),
                new Vector3( 20f, 55f,  70f),
                new Vector3( 60f, 48f, -20f),
                new Vector3(-60f, 52f,  30f),
                new Vector3(  5f, 58f,  50f),
            };

            foreach (var (pos, i) in positions.WithIndex())
            {
                var pfb = Load(cloudPaths[i % cloudPaths.Length]);
                if (pfb != null)
                    Place(parent, pfb, $"Cloud_{i}", pos, (float)(_rng.NextDouble() * 360));
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        // Launchers (Iron Dome batteries)
        // ═══════════════════════════════════════════════════════════════════
        private static void EnsureLaunchers(Transform cityParent)
        {
            // Place launchers at the southern end of the city (facing the incoming missiles from east)
            var positions = new (string name, Vector3 pos)[]
            {
                ("Launcher_1", new Vector3(-12f, 0f, -40f)),
                ("Launcher_2", new Vector3( 12f, 0f, -40f)),
            };

            foreach (var (lname, lpos) in positions)
            {
                var existing = GameObject.Find(lname);
                if (existing == null)
                {
                    existing = new GameObject(lname);
                    existing.transform.parent = cityParent;
                    existing.transform.position = lpos;
                    Debug.Log($"[CityBuilder] Created {lname} at {lpos}");
                }

                // Try to attach the launcher mesh if available
                string launcherPath = "Assets/Low Poly Missile Laucher/Missile.prefab";
                var launcherMesh = AssetDatabase.LoadAssetAtPath<GameObject>(launcherPath);
                if (launcherMesh != null && existing.transform.childCount == 0)
                {
                    var mesh = (GameObject)PrefabUtility.InstantiatePrefab(launcherMesh, existing.transform);
                    mesh.name = "LauncherMesh";
                    mesh.transform.localPosition = Vector3.zero;
                    mesh.transform.localRotation = Quaternion.identity;
                }
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        // Helpers
        // ═══════════════════════════════════════════════════════════════════
        private static GameObject Load(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        private static GameObject Place(Transform parent, GameObject prefab, string name,
                                         Vector3 position, float yRot)
        {
            if (prefab == null) return null;
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.name = name;
            go.transform.localPosition = position;
            go.transform.localRotation = Quaternion.Euler(0f, yRot, 0f);
            return go;
        }

        private static void SetColor(GameObject go, Color color)
        {
            var rend = go.GetComponent<Renderer>();
            if (rend == null) return;
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var mat = rend.sharedMaterial != null ? new Material(rend.sharedMaterial) : new Material(shader);
            mat.color = color;
            rend.sharedMaterial = mat;
        }

        private static string RandPath(string[] paths)
        {
            return paths[_rng.Next(paths.Length)];
        }

        private static T RandChoice<T>(T[] choices)
        {
            return choices[_rng.Next(choices.Length)];
        }
    }

    // ── Extension so we can use (item, index) foreach ────────────────────
    internal static class EnumerableExtensions
    {
        public static IEnumerable<(T item, int index)> WithIndex<T>(this IEnumerable<T> source)
        {
            int i = 0;
            foreach (var item in source)
                yield return (item, i++);
        }
    }
}
#endif

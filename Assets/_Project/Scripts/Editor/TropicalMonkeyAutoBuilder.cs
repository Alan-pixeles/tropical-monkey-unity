#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TropicalMonkey.Core;
using TropicalMonkey.Enemies;
using TropicalMonkey.Mechanics;
using TropicalMonkey.Player;
using TropicalMonkey.UI;

namespace TropicalMonkey.EditorTools
{
    /// <summary>
    /// Constructor Automático de 1 Clic para Unity.
    /// Genera toda la escena "Nivel 1-1: Costa Palmera", iluminación tropical, materiales,
    /// mono protagonista, barriles cañón, liana, bananas, cangrejo y HUD móvil 16:9.
    /// </summary>
    public static class TropicalMonkeyAutoBuilder
    {
        private const string MaterialsPath = "Assets/_Project/Art/Materials/World1_Coast";
        private const string ScenePath = "Assets/_Project/Scenes/Level_1_1_CostaPalmera.unity";

        [MenuItem("Tropical Monkey/1. Construir Nivel 1-1 (Costa Palmera)", false, 1)]
        public static void BuildLevel1CostaPalmera()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            EnsureDirectory(MaterialsPath);
            EnsureDirectory("Assets/_Project/Scenes");

            // 1. Materiales estilizados (compatibles con URP y Built-in)
            Material matWood = CreateStylizedMaterial("M_WoodPlanks", new Color(0.55f, 0.34f, 0.18f), 0.25f);
            Material matWoodDark = CreateStylizedMaterial("M_WoodDark", new Color(0.36f, 0.21f, 0.11f), 0.2f);
            Material matGrass = CreateStylizedMaterial("M_TropicalGrass", new Color(0.28f, 0.72f, 0.20f), 0.3f);
            Material matRock = CreateStylizedMaterial("M_CliffRock", new Color(0.47f, 0.33f, 0.21f), 0.15f);
            Material matSand = CreateStylizedMaterial("M_BeachSand", new Color(0.93f, 0.82f, 0.56f), 0.15f);
            Material matOcean = CreateStylizedMaterial("M_TurquoiseOcean", new Color(0.08f, 0.68f, 0.78f), 0.82f);
            Material matBanana = CreateStylizedMaterial("M_GoldenBanana", new Color(1f, 0.86f, 0.12f), 0.7f, new Color(0.85f, 0.65f, 0f) * 1.4f);
            Material matIron = CreateStylizedMaterial("M_BarrelIron", new Color(0.22f, 0.23f, 0.26f), 0.65f);
            Material matStar = CreateStylizedMaterial("M_BarrelStar", new Color(1f, 0.82f, 0.08f), 0.6f, new Color(0.7f, 0.45f, 0f));
            Material matVine = CreateStylizedMaterial("M_JungleVine", new Color(0.22f, 0.52f, 0.14f), 0.25f);
            Material matMonkeyFur = CreateStylizedMaterial("M_MonkeyFur", new Color(0.46f, 0.24f, 0.10f), 0.25f);
            Material matMonkeySkin = CreateStylizedMaterial("M_MonkeySkin", new Color(0.93f, 0.76f, 0.58f), 0.25f);
            Material matBandana = CreateStylizedMaterial("M_RedBandana", new Color(0.88f, 0.14f, 0.14f), 0.35f);
            Material matCrab = CreateStylizedMaterial("M_HermitCrab", new Color(0.88f, 0.32f, 0.15f), 0.4f);
            Material matVolcano = CreateStylizedMaterial("M_DistantVolcano", new Color(0.36f, 0.32f, 0.34f), 0.1f);
            Material matLava = CreateStylizedMaterial("M_VolcanoLava", new Color(1f, 0.35f, 0.05f), 0.5f, new Color(1f, 0.3f, 0f) * 2f);

            // 2. Iluminación Tropical (como la Imagen 1: Costa Palmera)
            SetupTropicalLighting();

            // 3. GameManager y Punto de Reaparición
            GameObject gmObj = new GameObject("GameManager");
            GameManager gameManager = gmObj.AddComponent<GameManager>();
            GameObject spawnPoint = new GameObject("RespawnPoint");
            spawnPoint.transform.position = new Vector3(0f, 3.5f, 0f);
            gameManager.SetRespawnPoint(spawnPoint.transform);

            // 4. Protagonista (Mono 2.5D)
            MonkeyController monkey = CreateStylizedMonkey(new Vector3(0f, 3.5f, 0f), matMonkeyFur, matMonkeySkin, matBandana);

            // 5. Cámara 2.5D (FOV 30° con seguimiento suave)
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            Camera cam = camObj.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.24f, 0.65f, 0.96f);
            camObj.AddComponent<AudioListener>();
            CameraFollow25D camFollow = camObj.AddComponent<CameraFollow25D>();
            camFollow.SetTarget(monkey.transform);

            // 6. Entorno del Nivel 1-1: Costa Palmera
            GameObject levelRoot = new GameObject("Level_1_1_Environment");

            // Acantilado inicial y muelle de madera
            CreateCliffBlock("StartCliff", new Vector3(-2f, -1.5f, 0f), new Vector3(10f, 5f, 3.2f), matRock, matGrass, levelRoot.transform);
            CreateWoodPlatform("StartDock", new Vector3(4.5f, 1.2f, 0f), new Vector3(4.5f, 0.5f, 2.6f), matWood, matWoodDark, levelRoot.transform);

            // Puente colgante descendente
            for (int i = 0; i < 6; i++)
            {
                float x = 7.2f + i * 0.85f;
                float y = 1.0f - i * 0.14f;
                CreateBox("BridgePlank_" + i, new Vector3(x, y, 0f), new Vector3(0.75f, 0.22f, 2.2f), matWood, levelRoot.transform, true);
            }

            // Plataforma central del primer Barril Cañón
            CreateWoodPlatform("BarrelDock_01", new Vector3(13.8f, 0.0f, 0f), new Vector3(5.2f, 0.5f, 2.6f), matWood, matWoodDark, levelRoot.transform);

            // Barril Cañón vertical (Estrella) lanzando hacia el arco de bananas y la liana
            CreateBarrelCannon("StarBarrel_01", new Vector3(13.8f, 1.3f, 0f), new Vector2(0.75f, 1.05f), 17.5f, false, matWood, matIron, matStar, levelRoot.transform);

            // Arco de 7 Bananas brillantes sobre la bahía
            for (int i = 0; i < 7; i++)
            {
                float t = i / 6f;
                float bx = Mathf.Lerp(15.8f, 25.0f, t);
                float by = 3.2f + Mathf.Sin(t * Mathf.PI) * 3.8f;
                CreateBanana("Banana_Arc_" + (i + 1), new Vector3(bx, by, 0f), matBanana, levelRoot.transform);
            }

            // Liana colgante sobre el vacío
            CreateSwingingVine("TropicalVine_01", new Vector3(20.5f, 10.5f, 0f), 5.2f, matVine, levelRoot.transform);

            // Playa inferior con Cangrejo Ermitaño
            CreateBox("BeachGround", new Vector3(23f, -2.2f, 0f), new Vector3(14f, 1.2f, 3.5f), matSand, levelRoot.transform, true);
            CreateHermitCrab("HermitCrab_01", new Vector3(22.5f, -1.1f, 0f), matCrab, matWoodDark, levelRoot.transform);

            // Plataforma elevada de madera derecha + Cañón montado
            CreateWoodPlatform("HighDock_Right", new Vector3(29.5f, 2.6f, 0f), new Vector3(6.5f, 0.5f, 2.6f), matWood, matWoodDark, levelRoot.transform);
            CreateBarrelCannon("MountedCannon_02", new Vector3(31.2f, 3.9f, 0f), new Vector2(0.9f, 0.85f), 19.5f, false, matWood, matIron, matStar, levelRoot.transform);

            // Acantilado final con barriles y bananas de recompensa
            CreateCliffBlock("GoalCliff", new Vector3(41f, 2.0f, 0f), new Vector3(12f, 6f, 3.2f), matRock, matGrass, levelRoot.transform);
            for (int i = 0; i < 5; i++)
            {
                CreateBanana("Banana_Goal_" + (i + 1), new Vector3(37f + i * 1.6f, 6.2f, 0f), matBanana, levelRoot.transform);
            }

            // 7. Fondo Parallax 3D (Océano, Palmeras y Volcán lejano)
            BuildParallaxBackground(levelRoot.transform, matOcean, matSand, matWood, matGrass, matVolcano, matLava);

            // 8. HUD Móvil 16:9 (D-Pad, Botones A/B, Bananas, Corazones, Puntaje y Pausa)
            CreateMobileHUD(monkey, gameManager);

            // Guardar escena y agregar a Build Settings
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog(
                "¡Nivel 1-1: Costa Palmera Listo!",
                "La escena completa se construyó y guardó en:\n" + ScenePath +
                "\n\nPresiona el botón PLAY (▶) arriba para probar:\n" +
                "• Flechas / A-D o D-Pad táctil: Moverse\n" +
                "• Espacio o Botón A: Saltar / Disparar Barril / Soltar Liana\n" +
                "• Shift o Botón B: Voltereta",
                "¡A jugar!"
            );
        }

        [MenuItem("Tropical Monkey/2. Configurar Ajustes Android (16:9 Horizontal)", false, 2)]
        public static void ConfigureAndroidSettings()
        {
            PlayerSettings.companyName = "TropicalStudio";
            PlayerSettings.productName = "Tropical Monkey Adventure";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;

            EditorUtility.DisplayDialog(
                "Configuración Android Lista",
                "Se configuró la orientación horizontal 16:9 y Android API 24+.\n" +
                "Para exportar el APK, ve a File > Build Profiles (o Build Settings) > Android > Build.",
                "Entendido"
            );
        }

        #region Constructores de Elementos

        private static void SetupTropicalLighting()
        {
            GameObject lightObj = new GameObject("Directional Light (Tropical Sun)");
            Light sun = lightObj.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.95f, 0.84f);
            sun.intensity = 1.35f;
            sun.shadows = LightShadows.Soft;
            lightObj.transform.rotation = Quaternion.Euler(42f, -32f, 0f);

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.30f, 0.66f, 1.0f);
            RenderSettings.ambientEquatorColor = new Color(0.66f, 0.90f, 0.81f);
            RenderSettings.ambientGroundColor = new Color(0.29f, 0.23f, 0.17f);
        }

        private static MonkeyController CreateStylizedMonkey(Vector3 position, Material fur, Material skin, Material bandana)
        {
            GameObject player = new GameObject("Monkey_Player");
            player.transform.position = position;

            CapsuleCollider col = player.AddComponent<CapsuleCollider>();
            col.height = 1.3f;
            col.radius = 0.38f;
            col.center = new Vector3(0f, 0.65f, 0f);

            Rigidbody rb = player.AddComponent<Rigidbody>();
            rb.mass = 1f;

            GameObject groundCheck = new GameObject("GroundCheck");
            groundCheck.transform.SetParent(player.transform);
            groundCheck.transform.localPosition = new Vector3(0f, 0.05f, 0f);

            // Modelo visual temporal estilizado (hasta importar el .fbx de Blender)
            GameObject visual = new GameObject("VisualModel");
            visual.transform.SetParent(player.transform);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);

            // Torso y barriga
            CreatePart(PrimitiveType.Capsule, "Body", new Vector3(0f, 0.55f, 0f), new Vector3(0.52f, 0.42f, 0.45f), fur, visual.transform);
            CreatePart(PrimitiveType.Sphere, "Belly", new Vector3(0f, 0.52f, 0.16f), new Vector3(0.36f, 0.42f, 0.25f), skin, visual.transform);
            // Cabeza y hocico
            CreatePart(PrimitiveType.Sphere, "Head", new Vector3(0f, 1.05f, 0.04f), new Vector3(0.56f, 0.52f, 0.52f), fur, visual.transform);
            CreatePart(PrimitiveType.Sphere, "Snout", new Vector3(0f, 0.98f, 0.26f), new Vector3(0.34f, 0.26f, 0.24f), skin, visual.transform);
            // Pañuelo rojo icónico
            CreatePart(PrimitiveType.Cylinder, "Bandana", new Vector3(0f, 1.18f, 0.04f), new Vector3(0.58f, 0.08f, 0.55f), bandana, visual.transform);
            GameObject knot = CreatePart(PrimitiveType.Cube, "BandanaTail", new Vector3(0f, 1.14f, -0.32f), new Vector3(0.14f, 0.08f, 0.34f), bandana, visual.transform);
            knot.transform.localRotation = Quaternion.Euler(-20f, 0f, 0f);
            // Cola
            GameObject tail = CreatePart(PrimitiveType.Cylinder, "Tail", new Vector3(0f, 0.45f, -0.38f), new Vector3(0.1f, 0.38f, 0.1f), fur, visual.transform);
            tail.transform.localRotation = Quaternion.Euler(55f, 0f, 0f);

            MonkeyController controller = player.AddComponent<MonkeyController>();
            controller.AssignSetupReferences(visual.transform, groundCheck.transform);

            return controller;
        }

        private static void CreateCliffBlock(string name, Vector3 pos, Vector3 size, Material rock, Material grass, Transform parent)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent);
            root.transform.position = pos;

            CreateBox("RockBase", Vector3.zero, size, rock, root.transform, true);
            CreateBox("GrassTop", new Vector3(0f, size.y * 0.5f + 0.15f, 0f), new Vector3(size.x + 0.2f, 0.35f, size.z + 0.2f), grass, root.transform, false);
        }

        private static void CreateWoodPlatform(string name, Vector3 pos, Vector3 size, Material wood, Material darkWood, Transform parent)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent);
            root.transform.position = pos;

            CreateBox("Deck", Vector3.zero, size, wood, root.transform, true);
            // Pilares de soporte
            CreateBox("Pillar_L", new Vector3(-size.x * 0.4f, -2.5f, 0f), new Vector3(0.35f, 5f, 0.35f), darkWood, root.transform, false);
            CreateBox("Pillar_R", new Vector3(size.x * 0.4f, -2.5f, 0f), new Vector3(0.35f, 5f, 0.35f), darkWood, root.transform, false);
        }

        private static void CreateBarrelCannon(string name, Vector3 pos, Vector2 dir, float speed, bool autoFire, Material wood, Material iron, Material star, Transform parent)
        {
            GameObject barrel = new GameObject(name);
            barrel.transform.SetParent(parent);
            barrel.transform.position = pos;

            SphereCollider trigger = barrel.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 0.85f;

            CreatePart(PrimitiveType.Cylinder, "Body", Vector3.zero, new Vector3(1.05f, 0.68f, 1.05f), wood, barrel.transform);
            CreatePart(PrimitiveType.Cylinder, "RingTop", new Vector3(0f, 0.42f, 0f), new Vector3(1.08f, 0.08f, 1.08f), iron, barrel.transform);
            CreatePart(PrimitiveType.Cylinder, "RingBot", new Vector3(0f, -0.42f, 0f), new Vector3(1.08f, 0.08f, 1.08f), iron, barrel.transform);
            CreatePart(PrimitiveType.Cube, "StarEmblem", new Vector3(0f, 0f, -0.52f), new Vector3(0.45f, 0.45f, 0.08f), star, barrel.transform).transform.localRotation = Quaternion.Euler(0f, 0f, 45f);

            BarrelCannon cannon = barrel.AddComponent<BarrelCannon>();
            cannon.Configure(dir, speed, autoFire);
        }

        private static void CreateSwingingVine(string name, Vector3 topPos, float length, Material vineMat, Transform parent)
        {
            GameObject pivot = new GameObject(name);
            pivot.transform.SetParent(parent);
            pivot.transform.position = topPos;

            CreatePart(PrimitiveType.Cylinder, "VineRope", new Vector3(0f, -length * 0.5f, 0f), new Vector3(0.14f, length * 0.5f, 0.14f), vineMat, pivot.transform);

            GameObject handle = new GameObject("GrabHandle");
            handle.transform.SetParent(pivot.transform);
            handle.transform.localPosition = new Vector3(0f, -length, 0f);
            SphereCollider col = handle.AddComponent<SphereCollider>();
            col.isTrigger = true;
            col.radius = 0.85f;
            handle.AddComponent<VineGrabTrigger>();

            VineSwing swing = pivot.AddComponent<VineSwing>();
            swing.SetGrabHandle(handle.transform);
        }

        private static void CreateBanana(string name, Vector3 pos, Material bananaMat, Transform parent)
        {
            GameObject banana = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            banana.name = name;
            banana.transform.SetParent(parent);
            banana.transform.position = pos;
            banana.transform.localScale = new Vector3(0.32f, 0.48f, 0.32f);
            banana.transform.localRotation = Quaternion.Euler(0f, 0f, -25f);
            banana.GetComponent<Renderer>().sharedMaterial = bananaMat;
            banana.GetComponent<Collider>().isTrigger = true;
            banana.AddComponent<BananaCollectible>();
        }

        private static void CreateHermitCrab(string name, Vector3 pos, Material crabMat, Material shellMat, Transform parent)
        {
            GameObject crab = new GameObject(name);
            crab.transform.SetParent(parent);
            crab.transform.position = pos;

            BoxCollider col = crab.AddComponent<BoxCollider>();
            col.size = new Vector3(1.1f, 0.85f, 1.0f);

            CreatePart(PrimitiveType.Sphere, "Shell", new Vector3(0f, 0.18f, 0f), new Vector3(0.95f, 0.78f, 0.9f), shellMat, crab.transform);
            CreatePart(PrimitiveType.Sphere, "Body", new Vector3(0.2f, -0.15f, 0f), new Vector3(0.85f, 0.45f, 0.75f), crabMat, crab.transform);
            crab.AddComponent<HermitCrabEnemy>();
        }

        private static void BuildParallaxBackground(Transform parent, Material ocean, Material sand, Material trunk, Material leaves, Material volcano, Material lava)
        {
            GameObject bg = new GameObject("ParallaxBackground_3D");
            bg.transform.SetParent(parent);

            // Océano turquesa
            CreateBox("OceanPlane", new Vector3(22f, -4.5f, 16f), new Vector3(140f, 0.5f, 45f), ocean, bg.transform, false);
            // Isla lejana con Volcán humeante (referencia Imagen 1 y 3)
            CreatePart(PrimitiveType.Cylinder, "VolcanoIsland", new Vector3(26f, -3.5f, 28f), new Vector3(22f, 1.2f, 14f), sand, bg.transform);
            GameObject volc = CreatePart(PrimitiveType.Cylinder, "DistantVolcano", new Vector3(28f, 3.5f, 30f), new Vector3(11f, 7.5f, 11f), volcano, bg.transform);
            volc.transform.localScale = new Vector3(11f, 7.5f, 11f);
            CreatePart(PrimitiveType.Sphere, "VolcanoCraterGlow", new Vector3(28f, 10.8f, 30f), new Vector3(3.2f, 1.2f, 3.2f), lava, bg.transform);

            // Palmeras decorativas en el plano medio
            float[] palmX = { -3f, 8f, 28f, 38f };
            foreach (float px in palmX)
            {
                GameObject palm = new GameObject("PalmTree_" + px);
                palm.transform.SetParent(bg.transform);
                palm.transform.position = new Vector3(px, 0.5f, 3.5f);
                CreatePart(PrimitiveType.Cylinder, "Trunk", new Vector3(0f, 3.2f, 0f), new Vector3(0.45f, 3.4f, 0.45f), trunk, palm.transform);
                CreatePart(PrimitiveType.Sphere, "Canopy", new Vector3(0f, 6.8f, 0f), new Vector3(4.2f, 1.3f, 3.8f), leaves, palm.transform);
            }
        }

        private static void CreateMobileHUD(MonkeyController monkey, GameManager gameManager)
        {
            // EventSystem necesario para botones táctiles
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();

            GameObject canvasObj = new GameObject("Canvas_MobileHUD");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();
            MobileHUDController hud = canvasObj.AddComponent<MobileHUDController>();

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

            // Arriba Izquierda: Bananas y Corazones
            Text bananaTxt = CreateHUDText("BananaCounter", "🍌 x 0", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(130f, -60f), 46, TextAnchor.MiddleLeft, uiFont, canvasObj.transform);
            Text heartTxt = CreateHUDText("HeartCounter", "❤ x 3", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(360f, -60f), 46, TextAnchor.MiddleLeft, uiFont, canvasObj.transform);

            // Arriba Centro: Título del Nivel
            GameObject titleBg = CreateUIPanel("LevelTitleBG", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -55f), new Vector2(620f, 68f), new Color(0f, 0f, 0f, 0.45f), canvasObj.transform);
            Text titleTxt = CreateHUDText("LevelTitle", "NIVEL 1-1: COSTA PALMERA", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 36, TextAnchor.MiddleCenter, uiFont, titleBg.transform);

            // Arriba Derecha: Puntaje y Botón Pausa
            Text scoreTxt = CreateHUDText("ScoreText", "00,000", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-210f, -60f), 46, TextAnchor.MiddleRight, uiFont, canvasObj.transform);
            GameObject pauseBtnObj = CreateUIPanel("PauseButton", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-70f, -60f), new Vector2(84f, 84f), new Color(1f, 1f, 1f, 0.3f), canvasObj.transform);
            CreateHUDText("PauseIcon", "II", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 38, TextAnchor.MiddleCenter, uiFont, pauseBtnObj.transform);
            Button pauseBtn = pauseBtnObj.AddComponent<Button>();
            UnityEventTools.AddPersistentListener(pauseBtn.onClick, hud.OnPauseButtonClicked);

            // Panel de Pausa (oculto al inicio)
            GameObject pauseOverlay = CreateUIPanel("PauseOverlay", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(540f, 240f), new Color(0f, 0f, 0f, 0.75f), canvasObj.transform);
            CreateHUDText("PauseLabel", "JUEGO EN PAUSA", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 44, TextAnchor.MiddleCenter, uiFont, pauseOverlay.transform);
            pauseOverlay.SetActive(false);

            hud.AssignUIReferences(bananaTxt, heartTxt, titleTxt, scoreTxt, pauseOverlay);

            // Abajo Izquierda: D-Pad Táctil
            GameObject dpadObj = CreateUIPanel("Touch_DPad", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(210f, 200f), new Vector2(290f, 290f), new Color(1f, 1f, 1f, 0.22f), canvasObj.transform);
            CreateHUDText("DPadLabel", "◀   ▶", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 62, TextAnchor.MiddleCenter, uiFont, dpadObj.transform);
            DPadController dpad = dpadObj.AddComponent<DPadController>();
            dpad.AssignMonkey(monkey);

            // Abajo Derecha: Botón A (Salto) y Botón B (Voltereta)
            GameObject btnA = CreateUIPanel("Touch_ButtonA", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-150f, 250f), new Vector2(150f, 150f), new Color(1f, 1f, 1f, 0.28f), canvasObj.transform);
            CreateHUDText("LabelA", "A", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 60, TextAnchor.MiddleCenter, uiFont, btnA.transform);
            TouchButton touchA = btnA.AddComponent<TouchButton>();
            touchA.onButtonDown = new UnityEngine.Events.UnityEvent();
            touchA.onButtonUp = new UnityEngine.Events.UnityEvent();
            UnityEventTools.AddPersistentListener(touchA.onButtonDown, monkey.OnJumpButtonDown);
            UnityEventTools.AddPersistentListener(touchA.onButtonUp, monkey.OnJumpButtonUp);

            GameObject btnB = CreateUIPanel("Touch_ButtonB", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-315f, 130f), new Vector2(150f, 150f), new Color(1f, 1f, 1f, 0.28f), canvasObj.transform);
            CreateHUDText("LabelB", "B", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 60, TextAnchor.MiddleCenter, uiFont, btnB.transform);
            TouchButton touchB = btnB.AddComponent<TouchButton>();
            touchB.onButtonDown = new UnityEngine.Events.UnityEvent();
            UnityEventTools.AddPersistentListener(touchB.onButtonDown, monkey.OnActionButtonBDown);
        }

        #endregion

        #region Helpers de Utilidad

        private static GameObject CreateBox(string name, Vector3 pos, Vector3 scale, Material mat, Transform parent, bool keepCollider)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!keepCollider) Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        private static GameObject CreatePart(PrimitiveType type, string name, Vector3 localPos, Vector3 scale, Material mat, Transform parent)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        private static GameObject CreateUIPanel(string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size, Color color, Transform parent)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            Image img = go.AddComponent<Image>();
            img.color = color;
            return go;
        }

        private static Text CreateHUDText(string name, string content, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, int fontSize, TextAnchor align, Font font, Transform parent)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(460f, 80f);

            Text txt = go.AddComponent<Text>();
            txt.text = content;
            txt.font = font;
            txt.fontSize = fontSize;
            txt.fontStyle = FontStyle.Bold;
            txt.alignment = align;
            txt.color = Color.white;

            Outline outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.85f);
            outline.effectDistance = new Vector2(2.5f, -2.5f);
            return txt;
        }

        private static Material CreateStylizedMaterial(string matName, Color albedo, float smoothness, Color? emission = null)
        {
            string assetPath = $"{MaterialsPath}/{matName}.mat";
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            if (existing != null) return existing;

            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Material mat = new Material(shader);
            mat.color = albedo;

            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", albedo);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);

            if (emission.HasValue)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission.Value);
            }

            AssetDatabase.CreateAsset(mat, assetPath);
            return mat;
        }

        private static void EnsureDirectory(string path)
        {
            string[] parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }
                current = next;
            }
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (EditorBuildSettingsScene s in scenes)
            {
                if (s.path == scenePath) return;
            }
            scenes.Insert(0, new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        #endregion
    }
}
#endif

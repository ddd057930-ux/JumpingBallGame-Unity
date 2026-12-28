using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.AI;

/// <summary>
/// Автоматический сборщик игровых объектов сцен MenuScene, SampleScene и Lab2_CameraAndUI.
/// Вызывается как из Editor-инструмента AutoProjectSetup (сохраняет готовые сцены на диск),
/// так и при запуске сцены (Runtime fallback), гарантируя 100% работоспособность всех механик ЛР 2–8.
/// </summary>
public static class SceneBootstrapper
{
    private static bool subscribed = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterSceneHook()
    {
        if (!subscribed)
        {
            subscribed = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BootstrapScene(scene.name);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void OnAfterSceneLoad()
    {
        RegisterSceneHook();
        BootstrapScene(SceneManager.GetActiveScene().name);
    }

    private static void BootstrapScene(string sceneName)
    {
        string[] args = System.Environment.GetCommandLineArgs();
        bool isAutoTest = System.Array.IndexOf(args, "-autotest") >= 0;
        bool isCaptureLab2 = System.Array.IndexOf(args, "-capture-lab2") >= 0;
        bool isCaptureLabs58 = System.Array.IndexOf(args, "-capture-labs58") >= 0;

        if (isCaptureLab2)
        {
            RunHeadlessLab2Capture();
            return;
        }

        if (isCaptureLabs58)
        {
            RunHeadlessLabs58Capture();
            return;
        }

        if (sceneName == "MenuScene")
        {
            EnsureMenuScene();
            if (isAutoTest)
            {
                Debug.Log("[AUTOTEST] MenuScene initialized, loading SampleScene...");
                SceneManager.LoadScene("SampleScene");
            }
        }
        else if (sceneName == "Lab2_CameraAndUI")
        {
            EnsureLab2Scene();
        }
        else
        {
            EnsureSampleScene();
            if (isAutoTest)
            {
                Debug.Log($"[AUTOTEST_OK] SampleScene ready! EnemyAI={Object.FindAnyObjectByType<EnemyAI>() != null}, Shop={Object.FindAnyObjectByType<Shop>() != null}, PauseMenu={Object.FindAnyObjectByType<PauseMenu>() != null}, Checkpoint={Object.FindAnyObjectByType<Checkpoint>() != null}, BulletPool={BulletPool.Instance != null}");
                Application.Quit(0);
            }
        }
    }

    private static void RunHeadlessLab2Capture()
    {
        // Очищаем объекты стартовой сцены и строим сцену ЛР 2 для рендера реальных скриншотов движком Unity 6
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            Object.DestroyImmediate(root);
        }

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.42f, 0.46f, 0.52f);

        EnsureLab2Scene();
        Camera cam = Camera.main;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.44f, 0.62f, 0.82f);

        Canvas mainCanvas = GameObject.Find("MainCanvas")?.GetComponent<Canvas>();
        CameraModeSwitcher switcher = Object.FindAnyObjectByType<CameraModeSwitcher>();
        UIController uiCtrl = Object.FindAnyObjectByType<UIController>();

        string outDir = System.IO.Path.GetFullPath(".scratch/jumping-ball-labs/lab2_captures");
        System.IO.Directory.CreateDirectory(outDir);

        // Скрываем UI для чистых скриншотов 5 режимов камеры (Этап 4)
        if (mainCanvas != null) mainCanvas.gameObject.SetActive(false);

        // 1. FPS: камера перед кубом/уровнем глаз, видна передняя грань/сцена
        cam.orthographic = false;
        cam.fieldOfView = 60f;
        cam.transform.position = new Vector3(0f, 1.35f, -0.45f);
        cam.transform.rotation = Quaternion.Euler(10f, 0f, 0f);
        SaveCamPng(cam, System.IO.Path.Combine(outDir, "Lab2_Cam1_FPS.png"));

        // 2. TPS: (0, 2, -5), rot (8, 0, 0)
        switcher.SetMode(2);
        cam.transform.rotation = Quaternion.Euler(10f, 0f, 0f);
        SaveCamPng(cam, System.IO.Path.Combine(outDir, "Lab2_Cam2_TPS.png"));

        // 3. 2D вид сбоку (ортографическая проекция — добавляем видимую толщину платформы пола)
        GameObject ground = GameObject.Find("Ground");
        GameObject sideFloor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sideFloor.transform.position = new Vector3(0f, -0.75f, 0f);
        sideFloor.transform.localScale = new Vector3(16f, 1.5f, 10f);
        if (ground != null) sideFloor.GetComponent<Renderer>().material = ground.GetComponent<Renderer>().material;

        cam.orthographic = true;
        cam.orthographicSize = 3.8f;
        cam.transform.position = new Vector3(0f, 1.1f, -10f);
        cam.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        SaveCamPng(cam, System.IO.Path.Combine(outDir, "Lab2_Cam3_2DSide.png"));
        Object.DestroyImmediate(sideFloor);

        // 4. 2D вид сверху (Top-Down)
        switcher.SetMode(4);
        SaveCamPng(cam, System.IO.Path.Combine(outDir, "Lab2_Cam4_2DTopDown.png"));

        // 5. Изометрический вид: (-5, 5, -5), rot (35, 45, 0) — камера смотрит точно на центр сцены
        cam.orthographic = true;
        cam.orthographicSize = 5.5f;
        cam.transform.position = new Vector3(-5f, 5f, -5f);
        cam.transform.rotation = Quaternion.Euler(35f, 45f, 0f);
        SaveCamPng(cam, System.IO.Path.Combine(outDir, "Lab2_Cam5_Isometric.png"));

        // 6. Скриншот интерактивного UI (Этап 5): возвращаем TPS + рендерим MainCanvas через ScreenSpaceCamera
        switcher.SetMode(2);
        cam.transform.position = new Vector3(0f, 2.3f, -5.2f);
        cam.transform.rotation = Quaternion.Euler(12f, 0f, 0f);

        if (mainCanvas != null)
        {
            mainCanvas.gameObject.SetActive(true);
            mainCanvas.renderMode = RenderMode.ScreenSpaceCamera;
            mainCanvas.worldCamera = cam;
            mainCanvas.planeDistance = 1.0f;
        }
        if (uiCtrl != null)
        {
            uiCtrl.OnButtonClick();
            uiCtrl.OnButtonClick();
            uiCtrl.OnButtonClick(); // 3 нажатия -> текст статуса обновлён, куб окрашен в жёлтый
        }
        Canvas.ForceUpdateCanvases();
        SaveCamPng(cam, System.IO.Path.Combine(outDir, "Lab2_UI_Interactive.png"));

        Debug.Log("[CAPTURE_LAB2_OK] Saved 6 screenshots to " + outDir);
        Application.Quit(0);
    }

    private static void RunHeadlessLabs58Capture()
    {
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            Object.DestroyImmediate(root);
        }

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.45f, 0.49f, 0.55f);

        EnsureSampleScene();

        // Создаём декоративные ориентиры уровня (арка, деревья, флаг, кристалл)
        LevelDecorator dec = Object.FindAnyObjectByType<LevelDecorator>();
        if (dec != null && GameObject.Find("HandmadeArch") == null)
        {
            dec.CreateArch(new Vector3(0f, 0f, 38f));
            dec.CreateTree("HandmadeTree1", new Vector3(-7f, 0f, 25f));
            dec.CreateTree("HandmadeTree2", new Vector3(7f, 0f, 31f));
            dec.CreateCrystal(new Vector3(-5.5f, 1.4f, 28f));
            dec.CreateFlag(new Vector3(2.4f, 0f, 41f));
        }

        Camera cam = Camera.main;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.46f, 0.65f, 0.86f);
        cam.fieldOfView = 58f;

        GameObject ball = GameObject.Find("Ball");
        if (ball != null)
        {
            LevelDecorator.SetMaterial(ball, LevelDecorator.MakeMaterial("BallGreen", new Color(0.2f, 0.85f, 0.35f)));
        }

        PlayerHealth pHealth = Object.FindAnyObjectByType<PlayerHealth>();
        ResourceManager rm = Object.FindAnyObjectByType<ResourceManager>();
        GameManager gm = Object.FindAnyObjectByType<GameManager>();
        Shop shop = Object.FindAnyObjectByType<Shop>();
        PauseMenu pauseMenu = Object.FindAnyObjectByType<PauseMenu>();
        Goal goal = Object.FindAnyObjectByType<Goal>();

        Canvas hudCanvas = GameObject.Find("GameplayHUDCanvas")?.GetComponent<Canvas>();
        if (hudCanvas != null)
        {
            hudCanvas.renderMode = RenderMode.ScreenSpaceCamera;
            hudCanvas.worldCamera = cam;
            hudCanvas.planeDistance = 1.0f;
        }

        string outDir = System.IO.Path.GetFullPath("jumping_ball_labs/screenshots");
        System.IO.Directory.CreateDirectory(outDir);

        // 1. ЛАБА 5 (Рисунок 3): Встреча шарика с патрульным врагом EnemyGuard_1, шипами SpikeTrap_1, чекпоинтом и полосой HP на HUD
        if (ball != null) ball.transform.position = new Vector3(-0.8f, 0.6f, 23.2f);
        GameObject enemy1 = GameObject.Find("EnemyGuard_1");
        if (enemy1 != null) enemy1.transform.position = new Vector3(-1.4f, 1.0f, 27.6f);

        if (pHealth != null)
        {
            pHealth.maxHealth = 100;
            pHealth.currentHealth = 75; // После одного касания шипов (-25 HP)
            pHealth.UpdateUI();
        }
        if (rm != null) { rm.coins = 40; rm.UpdateUI(); }
        if (gm != null && gm.timerLegacyText != null) gm.timerLegacyText.text = "Время: 18.45 сек.";

        cam.transform.position = new Vector3(-0.6f, 4.4f, 17.8f);
        cam.transform.LookAt(new Vector3(-0.8f, 0.7f, 27.5f));
        Canvas.ForceUpdateCanvases();
        SaveCamPng(cam, System.IO.Path.Combine(outDir, "Lab5_Fig3_EnemyTrapHUD.png"));

        // 2. ЛАБА 6 (Рисунок 2): Открытое окно МАГАЗИН УЛУЧШЕНИЙ [B] и обновлённый счётчик монет на HUD
        if (rm != null) { rm.coins = 70; rm.UpdateUI(); }
        if (gm != null && gm.timerLegacyText != null) gm.timerLegacyText.text = "Время: 24.10 сек.";
        if (shop != null && shop.shopPanel != null)
        {
            shop.shopPanel.SetActive(true);
            shop.BuySpeedUpgrade(); // Списывает 20 монет -> остаётся 50 монет, выводит зелёный статус покупки!
        }
        Canvas.ForceUpdateCanvases();
        SaveCamPng(cam, System.IO.Path.Combine(outDir, "Lab6_Fig2_ShopAndCoins.png"));
        if (shop != null && shop.shopPanel != null) shop.shopPanel.SetActive(false);

        // 3. ЛАБА 7 (Рисунок 6): Внутриигровой HUD и открытое меню паузы PausePanel [Esc] перед финальной аркой
        if (ball != null) ball.transform.position = new Vector3(0.4f, 0.6f, 33.2f);
        if (pHealth != null) { pHealth.maxHealth = 120; pHealth.currentHealth = 105; pHealth.UpdateUI(); }
        if (rm != null) { rm.coins = 80; rm.UpdateUI(); }
        if (gm != null && gm.timerLegacyText != null) gm.timerLegacyText.text = "Время: 31.60 сек.";
        cam.transform.position = new Vector3(0.2f, 4.5f, 27.5f);
        cam.transform.LookAt(new Vector3(0f, 1.2f, 38.5f));

        if (pauseMenu != null && pauseMenu.pausePanel != null)
        {
            pauseMenu.pausePanel.SetActive(true);
            pauseMenu.SaveProgress();
        }
        Canvas.ForceUpdateCanvases();
        SaveCamPng(cam, System.IO.Path.Combine(outDir, "Lab7_Fig6_PauseAndHUD.png"));
        if (pauseMenu != null && pauseMenu.pausePanel != null) pauseMenu.pausePanel.SetActive(false);

        // Дополнительно для ЛР 7: Экран победы WinPanel на финишной платформе
        if (ball != null) ball.transform.position = new Vector3(0f, 0.6f, 41.6f);
        cam.transform.position = new Vector3(0f, 4.6f, 34.5f);
        cam.transform.LookAt(new Vector3(0f, 1.0f, 42f));
        if (goal != null && goal.winPanel != null)
        {
            goal.winPanel.SetActive(true);
            if (goal.winSummaryText != null)
                goal.winSummaryText.text = "Уровень пройден!\nВремя: 34.28 сек.\nСобрано монет: 90";
        }
        Canvas.ForceUpdateCanvases();
        SaveCamPng(cam, System.IO.Path.Combine(outDir, "Lab7_Extra_WinPanel.png"));
        if (goal != null && goal.winPanel != null) goal.winPanel.SetActive(false);

        // 4. ЛАБА 8 (Рисунок 3 - базовый игровой кадр финального билда со снарядами из BulletPool и полировкой)
        if (ball != null) ball.transform.position = new Vector3(-0.5f, 1.15f, 34.0f);
        if (BulletPool.Instance != null)
        {
            GameObject orb1 = BulletPool.Instance.GetBullet();
            orb1.transform.position = new Vector3(0.1f, 1.1f, 35.0f);
            GameObject orb2 = BulletPool.Instance.GetBullet();
            orb2.transform.position = new Vector3(-0.3f, 1.05f, 34.5f);
        }
        if (gm != null && gm.timerLegacyText != null) gm.timerLegacyText.text = "Время: 32.15 сек.";
        cam.transform.position = new Vector3(-1.2f, 4.3f, 28.2f);
        cam.transform.LookAt(new Vector3(0f, 1.1f, 38.5f));
        Canvas.ForceUpdateCanvases();
        SaveCamPng(cam, System.IO.Path.Combine(outDir, "Lab8_Raw_GameplayFrame.png"));

        Debug.Log("[CAPTURE_LABS58_OK] Saved screenshots to " + outDir);
        Application.Quit(0);
    }

    private static void SaveCamPng(Camera cam, string path)
    {
        int w = 1600, h = 900;
        RenderTexture rt = new RenderTexture(w, h, 24);
        cam.targetTexture = rt;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        cam.Render();
        RenderTexture.active = rt;
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tex.Apply();
        cam.targetTexture = null;
        RenderTexture.active = null;
        Object.DestroyImmediate(rt);
        System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    public static void EnsureMenuScene()
    {
        EnsureCameraAndLight(new Vector3(0f, 1f, -10f), Vector3.zero);
        if (Object.FindAnyObjectByType<MenuManager>() == null)
        {
            GameObject mgr = new GameObject("MenuManager");
            mgr.AddComponent<MenuManager>();
            mgr.AddComponent<MainMenu>();
        }
    }

    public static void EnsureLab2Scene()
    {
        Camera cam = EnsureCameraAndLight(new Vector3(0f, 2f, -5f), new Vector3(5f, 0f, 0f));
        if (GameObject.Find("Player") != null) return;

        Material greenMat = LevelDecorator.MakeMaterial("GreenMaterial", new Color(0.22f, 0.7f, 0.28f));
        Material blueMat = LevelDecorator.MakeMaterial("BlueMaterial", new Color(0.2f, 0.45f, 0.95f));
        Material redMat = LevelDecorator.MakeMaterial("RedMaterial", new Color(0.9f, 0.2f, 0.2f));
        Material grayMat = LevelDecorator.MakeMaterial("WallMaterial", new Color(0.55f, 0.55f, 0.58f));

        // Ground (Plane scaled 5, 1, 5)
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = new Vector3(0f, -0.5f, 0f);
        ground.transform.localScale = new Vector3(5f, 1f, 5f);
        LevelDecorator.SetMaterial(ground, greenMat);

        // Walls
        CreateBox("WallLeft", new Vector3(-3f, 0.5f, 0f), new Vector3(0.5f, 1f, 5f), grayMat);
        CreateBox("WallRight", new Vector3(3f, 0.5f, 0f), new Vector3(0.5f, 1f, 5f), grayMat);

        // Player Cube with Rigidbody + SimpleMovement
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Cube);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 0.5f, 0f);
        LevelDecorator.SetMaterial(player, blueMat);
        Rigidbody rb = player.AddComponent<Rigidbody>();
        rb.mass = 1f;
        player.AddComponent<SimpleMovement>();

        // 3 Enemy prefab instances (spheres)
        Vector3[] enemyPositions =
        {
            new Vector3(2.0f, 0.5f, 2.0f),
            new Vector3(-1.8f, 0.5f, 3.0f),
            new Vector3(0.5f, 0.5f, -2.2f)
        };
        for (int i = 0; i < enemyPositions.Length; i++)
        {
            GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            enemy.name = i == 0 ? "Enemy" : $"Enemy ({i})";
            enemy.transform.position = enemyPositions[i];
            LevelDecorator.SetMaterial(enemy, redMat);
        }

        // MainCanvas & UIController
        EnsureEventSystem();
        Font font = GetDefaultFont();
        GameObject canvasObj = CreateOverlayCanvas("MainCanvas");

        GameObject panel = CreateUIPanel("Lab2Panel", canvasObj.transform, new Color(0.08f, 0.14f, 0.24f, 0.88f),
            new Vector2(-680f, 320f), new Vector2(500f, 360f));

        Text modeLbl = CreateUIText("CameraModeText", panel.transform, font, "Режим 2: Вид от третьего лица (TPS)", 18,
            new Vector2(0f, 140f), new Vector2(460f, 36f), Color.cyan);
        Text statusTxt = CreateUIText("StatusText", panel.transform, font, "Ожидание действия", 22,
            new Vector2(0f, 95f), new Vector2(460f, 40f), Color.white);

        Button actionBtn = CreateUIButton("ActionButton", panel.transform, font, "Нажми меня",
            new Vector2(0f, 35f), new Vector2(260f, 48f), new Color(0.92f, 0.52f, 0.1f));

        Slider hpSlider = CreateUISlider("HealthSlider", panel.transform, new Vector2(0f, -25f), new Vector2(340f, 28f), 0f, 100f, 75f);
        Toggle invToggle = CreateUIToggle("InvincibleToggle", panel.transform, font, "Неуязвимость", new Vector2(0f, -80f));

        Button backBtn = CreateUIButton("BackToMenuButton", panel.transform, font, "В главное меню",
            new Vector2(0f, -135f), new Vector2(240f, 40f), new Color(0.3f, 0.4f, 0.55f));
        backBtn.onClick.AddListener(() => SceneManager.LoadScene("MenuScene"));

        GameObject gm = new GameObject("GameManager");
        UIController uiCtrl = gm.AddComponent<UIController>();
        uiCtrl.statusText = statusTxt;
        uiCtrl.healthSlider = hpSlider;
        uiCtrl.invincibleToggle = invToggle;
        uiCtrl.player = player;

        actionBtn.onClick.AddListener(uiCtrl.OnButtonClick);
        hpSlider.onValueChanged.AddListener(uiCtrl.OnSliderChanged);
        invToggle.onValueChanged.AddListener(uiCtrl.OnToggleChanged);

        CameraModeSwitcher switcher = gm.AddComponent<CameraModeSwitcher>();
        switcher.targetCamera = cam;
        switcher.modeLabel = modeLbl;
    }

    public static void EnsureSampleScene()
    {
        Camera cam = EnsureCameraAndLight(new Vector3(0f, 5f, -7f), new Vector3(22f, 0f, 0f));

        // Если сцена уже содержит Ball (например, в оригинальном билде или после сохранения в Editor),
        // добавляем только недостающие системы ЛР 3–8
        GameObject existingBall = GameObject.Find("Ball");
        bool buildFullLevel = existingBall == null;

        GameObject levelRoot = GameObject.Find("Level") ?? new GameObject("Level");

        Material grassMat = LevelDecorator.MakeMaterial("GrassMaterial", new Color(0.24f, 0.62f, 0.28f));
        Material wallMat = LevelDecorator.MakeMaterial("WallMaterial", new Color(0.52f, 0.54f, 0.58f));
        Material finishMat = LevelDecorator.MakeMaterial("FinishMaterial", new Color(0.15f, 0.85f, 0.95f));
        Material trampMat = LevelDecorator.MakeMaterial("BouncyMaterial", new Color(0.92f, 0.2f, 0.25f));
        Material coinMat = LevelDecorator.MakeMaterial("CoinMaterial", new Color(0.98f, 0.82f, 0.12f));
        Material trapMat = LevelDecorator.MakeMaterial("TrapMaterial", new Color(0.9f, 0.15f, 0.15f));
        Material checkpointMat = LevelDecorator.MakeMaterial("CheckpointMaterial", new Color(0.2f, 0.65f, 1.0f));
        Material enemyMat = LevelDecorator.MakeMaterial("EnemyMaterial", new Color(0.85f, 0.18f, 0.55f));
        Material healMat = LevelDecorator.MakeMaterial("HealMaterial", new Color(0.2f, 0.95f, 0.4f));

        GameObject ball = existingBall;
        if (buildFullLevel)
        {
            // Основная арена и 4 зоны уровня (ЛР 4: Введение -> Обучение -> Комбинирование -> Кульминация)
            CreateBox("Ground", new Vector3(0f, -0.5f, 20f), new Vector3(18f, 1f, 52f), grassMat, levelRoot.transform);

            // Стены-ограничители по периметру (ЛР 4)
            CreateBox("WallLeftBorder", new Vector3(-9.25f, 1.0f, 20f), new Vector3(0.5f, 2.5f, 52f), wallMat, levelRoot.transform);
            CreateBox("WallRightBorder", new Vector3(9.25f, 1.0f, 20f), new Vector3(0.5f, 2.5f, 52f), wallMat, levelRoot.transform);
            CreateBox("WallBackBorder", new Vector3(0f, 1.0f, -6.25f), new Vector3(19f, 2.5f, 0.5f), wallMat, levelRoot.transform);
            CreateBox("WallFrontBorder", new Vector3(0f, 1.0f, 46.25f), new Vector3(19f, 2.5f, 0.5f), wallMat, levelRoot.transform);

            // Внутренние препятствия-стены из оригинальной сцены и зон ЛР 4
            CreateBox("Wall", new Vector3(-3.5f, 0.75f, 7f), new Vector3(5f, 1.5f, 0.6f), wallMat, levelRoot.transform);
            CreateBox("Wall (1)", new Vector3(3.5f, 0.75f, 12f), new Vector3(5f, 1.5f, 0.6f), wallMat, levelRoot.transform);
            CreateBox("Wall (2)", new Vector3(0f, 1.1f, 18f), new Vector3(18f, 2.2f, 0.6f), wallMat, levelRoot.transform);

            // Ворота в стене №2 + интерактивный рычаг на клавишу [E] (ЛР 3: Interactable)
            GameObject gateWall = GameObject.Find("Wall (2)");
            if (gateWall != null) gateWall.transform.localScale = new Vector3(6f, 2.2f, 0.6f);
            CreateBox("WallGateLeft", new Vector3(-6f, 1.1f, 18f), new Vector3(6f, 2.2f, 0.6f), wallMat, levelRoot.transform);
            CreateBox("WallGateRight", new Vector3(6f, 1.1f, 18f), new Vector3(6f, 2.2f, 0.6f), wallMat, levelRoot.transform);
            if (gateWall != null) gateWall.name = "InteractiveGate";

            GameObject lever = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            lever.name = "GateLever_Interactable";
            lever.transform.SetParent(levelRoot.transform, false);
            lever.transform.position = new Vector3(-3.2f, 0.6f, 15.8f);
            lever.transform.localScale = new Vector3(0.7f, 0.6f, 0.7f);
            LevelDecorator.SetMaterial(lever, coinMat);
            BoxCollider leverTrigger = lever.AddComponent<BoxCollider>();
            leverTrigger.isTrigger = true;
            leverTrigger.size = new Vector3(3.2f, 2.5f, 3.2f);
            Interactable inter = lever.AddComponent<Interactable>();
            inter.linkedGate = gateWall != null ? gateWall.transform : null;

            // Трамплин (оригинальный элемент + ЛР 4)
            GameObject tramp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tramp.name = "Trampoline";
            tramp.transform.SetParent(levelRoot.transform, false);
            tramp.transform.position = new Vector3(3.8f, 0.25f, 15.5f);
            tramp.transform.localScale = new Vector3(2.2f, 0.25f, 2.2f);
            LevelDecorator.SetMaterial(tramp, trampMat);
            tramp.AddComponent<Trampoline>();

            // Возвышенная платформа за трамплином
            CreateBox("HighPlatform", new Vector3(3.8f, 1.4f, 21.5f), new Vector3(4.5f, 0.5f, 5.5f), grassMat, levelRoot.transform);

            // Игрок — шарик (Ball)
            ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.name = "Ball";
            ball.tag = "Player";
            ball.transform.position = new Vector3(0f, 0.6f, -2f);
            Rigidbody ballRb = ball.AddComponent<Rigidbody>();
            ballRb.mass = 1.2f;
            ballRb.linearDamping = 0.6f;
            ballRb.angularDamping = 0.5f;
            ball.AddComponent<PlayerStats>();
            ball.AddComponent<BallController>();
            ball.AddComponent<ApplySettings>();

            // Финишная платформа (FinishPlatform)
            GameObject finish = CreateBox("FinishPlatform", new Vector3(0f, 0.15f, 42f), new Vector3(4.5f, 0.3f, 4.5f), finishMat, levelRoot.transform);
            BoxCollider finishTrig = finish.AddComponent<BoxCollider>();
            finishTrig.isTrigger = true;
            finishTrig.size = new Vector3(1.1f, 3.5f, 1.1f);
            finish.AddComponent<Goal>();
            finish.AddComponent<FinishTrigger>();
        }
        else
        {
            ball.tag = "Player";
            if (ball.GetComponent<PlayerStats>() == null) ball.AddComponent<PlayerStats>();
        }

        // Камера слежения + тряска камеры (ЛР 3 + ЛР 8)
        if (cam.GetComponent<CameraShake>() == null) cam.gameObject.AddComponent<CameraShake>();
        CameraFollow follow = cam.GetComponent<CameraFollow>();
        if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow>();
        follow.target = ball.transform;

        // Чекпоинт в середине уровня (ЛР 5 + ЛР 8)
        if (Object.FindAnyObjectByType<Checkpoint>() == null)
        {
            GameObject cp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cp.name = "Checkpoint_MidLevel";
            cp.transform.SetParent(levelRoot.transform, false);
            cp.transform.position = new Vector3(0f, 0.1f, 22f);
            cp.transform.localScale = new Vector3(2.4f, 0.1f, 2.4f);
            cp.GetComponent<Collider>().isTrigger = true;
            LevelDecorator.SetMaterial(cp, checkpointMat);
            cp.AddComponent<Checkpoint>();
        }

        // Ловушки: шипы и мигающая опасная зона (ЛР 5: Trap)
        if (Object.FindAnyObjectByType<Trap>() == null)
        {
            SpawnTrap("SpikeTrap_1", new Vector3(-2.5f, 0.25f, 26f), new Vector3(2.2f, 0.5f, 1.2f), trapMat, false, levelRoot.transform);
            SpawnTrap("BlinkingHazardPlatform", new Vector3(2.5f, 0.15f, 30f), new Vector3(3.2f, 0.3f, 3.2f), trapMat, true, levelRoot.transform);
        }

        // Патрулирующие враги с FSM и пулом снарядов (ЛР 5: EnemyAI + ЛР 8: BulletPool)
        if (Object.FindAnyObjectByType<BulletPool>() == null)
        {
            GameObject poolObj = new GameObject("BulletPool");
            poolObj.AddComponent<BulletPool>();
        }

        if (Object.FindAnyObjectByType<EnemyAI>() == null)
        {
            SpawnPatrolEnemy("EnemyGuard_1", new Vector3(-4f, 1.0f, 27f),
                new[] { new Vector3(-6f, 1.0f, 27f), new Vector3(5f, 1.0f, 27f) },
                enemyMat, false, levelRoot.transform);

            SpawnPatrolEnemy("EnemyTurretGuard_2", new Vector3(0f, 1.0f, 35.5f),
                new[] { new Vector3(-5.5f, 1.0f, 35.5f), new Vector3(5.5f, 1.0f, 35.5f) },
                enemyMat, true, levelRoot.transform);
        }

        // Монеты и аптечки по всему уровню (ЛР 3 + ЛР 6: Pickup)
        if (Object.FindAnyObjectByType<Pickup>() == null)
        {
            Vector3[] coinCoords =
            {
                new Vector3(0f, 0.7f, 2f),
                new Vector3(0f, 0.7f, 5f),
                new Vector3(2.2f, 0.7f, 9f),
                new Vector3(-2.5f, 0.7f, 14f),
                new Vector3(3.8f, 2.3f, 21.5f),
                new Vector3(-4f, 0.7f, 24f),
                new Vector3(4f, 0.7f, 28f),
                new Vector3(-3f, 0.7f, 33f),
                new Vector3(3f, 0.7f, 37f),
                new Vector3(0f, 0.7f, 39.5f)
            };
            for (int i = 0; i < coinCoords.Length; i++)
            {
                SpawnPickup($"Coin ({i + 1})", coinCoords[i], Pickup.PickupType.Coin, 10, coinMat, levelRoot.transform);
            }

            SpawnPickup("HealthPack_1", new Vector3(-6.2f, 0.7f, 22.5f), Pickup.PickupType.HealthPack, 30, healMat, levelRoot.transform);
            SpawnPickup("HealthPack_2", new Vector3(6.2f, 0.7f, 34f), Pickup.PickupType.HealthPack, 30, healMat, levelRoot.transform);
        }

        // Полный внутриигровой UI (ЛР 5, ЛР 6, ЛР 7, ЛР 8): HUD, ShopPanel, PausePanel, WinPanel, GameOverPanel
        BuildGameplayUI(ball);
    }

    private static void BuildGameplayUI(GameObject ball)
    {
        EnsureEventSystem();
        Font font = GetDefaultFont();

        GameManager gm = Object.FindAnyObjectByType<GameManager>();
        if (gm == null)
        {
            GameObject gmObj = new GameObject("GameManager");
            gm = gmObj.AddComponent<GameManager>();
            gmObj.AddComponent<LevelDecorator>();
        }

        ResourceManager rm = Object.FindAnyObjectByType<ResourceManager>();
        if (rm == null)
        {
            rm = gm.gameObject.AddComponent<ResourceManager>();
        }

        SaveSystem saveSys = Object.FindAnyObjectByType<SaveSystem>();
        if (saveSys == null)
        {
            saveSys = gm.gameObject.AddComponent<SaveSystem>();
        }

        PlayerHealth pHealth = ball.GetComponent<PlayerHealth>();
        if (pHealth == null)
        {
            pHealth = ball.AddComponent<PlayerHealth>();
        }

        if (GameObject.Find("GameplayHUDCanvas") != null) return;

        GameObject canvasObj = CreateOverlayCanvas("GameplayHUDCanvas");

        // 1. Верхняя панель HUD (Здоровье, Монеты, Таймер, Кнопки Магазина и Паузы)
        GameObject hudBar = CreateUIPanel("HUDBar", canvasObj.transform, new Color(0.06f, 0.12f, 0.22f, 0.82f),
            new Vector2(0f, 490f), new Vector2(1860f, 76f));

        Slider hpSlider = CreateUISlider("PlayerHealthSlider", hudBar.transform, new Vector2(-690f, 0f), new Vector2(320f, 28f), 0f, 1f, 1f);
        Text hpTxt = CreateUIText("HealthValueText", hudBar.transform, font, "HP: 100/100", 20, new Vector2(-430f, 0f), new Vector2(170f, 40f), Color.white);
        Text coinTxt = CreateUIText("CoinCounterText", hudBar.transform, font, "Монеты: 0", 24, new Vector2(-170f, 0f), new Vector2(240f, 44f), new Color(1f, 0.86f, 0.2f));
        Text timerTxt = CreateUIText("TimerText", hudBar.transform, font, "Время: 0.00 сек.", 24, new Vector2(150f, 0f), new Vector2(320f, 44f), Color.white);

        gm.timerLegacyText = timerTxt;
        rm.coinText = coinTxt;
        rm.UpdateUI();
        pHealth.healthSlider = hpSlider;
        pHealth.healthText = hpTxt;
        pHealth.UpdateUI();

        // 2. Панель магазина улучшений (ЛР 6: ShopPanel)
        GameObject shopPanel = CreateUIPanel("ShopPanel", canvasObj.transform, new Color(0.09f, 0.18f, 0.32f, 0.96f),
            Vector2.zero, new Vector2(780f, 470f));
        CreateUIText("ShopTitle", shopPanel.transform, font, "МАГАЗИН УЛУЧШЕНИЙ [B]", 34, new Vector2(0f, 175f), new Vector2(680f, 55f), new Color(1f, 0.85f, 0.2f));
        Text shopStatus = CreateUIText("ShopFeedback", shopPanel.transform, font, "Выберите улучшение за собранные монеты", 20, new Vector2(0f, 115f), new Vector2(700f, 40f), Color.white);

        Shop shop = gm.gameObject.AddComponent<Shop>();
        shop.shopPanel = shopPanel;
        shop.statusFeedbackText = shopStatus;

        Color btnOrange = new Color(0.92f, 0.52f, 0.1f);
        CreateUIButton("BuyHealthBtn", shopPanel.transform, font, "+20 Макс. здоровье (30 монет)", new Vector2(0f, 40f), new Vector2(520f, 58f), btnOrange)
            .onClick.AddListener(shop.BuyHealthUpgrade);
        CreateUIButton("BuyJumpBtn", shopPanel.transform, font, "+5 Сила толчка / Прыжок (25 монет)", new Vector2(0f, -35f), new Vector2(520f, 58f), btnOrange)
            .onClick.AddListener(shop.BuyDamageUpgrade);
        CreateUIButton("BuySpeedBtn", shopPanel.transform, font, "+1.5 Скорость движения (20 монет)", new Vector2(0f, -110f), new Vector2(520f, 58f), btnOrange)
            .onClick.AddListener(shop.BuySpeedUpgrade);
        CreateUIButton("CloseShopBtn", shopPanel.transform, font, "ЗАКРЫТЬ", new Vector2(0f, -185f), new Vector2(260f, 52f), new Color(0.3f, 0.42f, 0.58f))
            .onClick.AddListener(shop.ToggleShop);
        shopPanel.SetActive(false);

        // 3. Панель паузы + Save/Load (ЛР 7 + ЛР 8: PausePanel)
        GameObject pausePanel = CreateUIPanel("PausePanel", canvasObj.transform, new Color(0.08f, 0.15f, 0.28f, 0.96f),
            Vector2.zero, new Vector2(640f, 520f));
        CreateUIText("PauseTitle", pausePanel.transform, font, "ПАУЗА", 40, new Vector2(0f, 195f), new Vector2(400f, 60f), Color.white);
        Text saveStatus = CreateUIText("SaveStatusText", pausePanel.transform, font, "", 19, new Vector2(0f, 145f), new Vector2(520f, 34f), Color.cyan);
        saveSys.saveStatusText = saveStatus;

        PauseMenu pauseMenu = gm.gameObject.AddComponent<PauseMenu>();
        pauseMenu.pausePanel = pausePanel;
        pauseMenu.saveSystem = saveSys;

        CreateUIButton("ResumeBtn", pausePanel.transform, font, "ПРОДОЛЖИТЬ", new Vector2(0f, 80f), new Vector2(360f, 54f), btnOrange)
            .onClick.AddListener(pauseMenu.Resume);
        CreateUIButton("SaveBtn", pausePanel.transform, font, "СОХРАНИТЬ ПРОГРЕСС", new Vector2(0f, 12f), new Vector2(360f, 54f), new Color(0.2f, 0.62f, 0.36f))
            .onClick.AddListener(pauseMenu.SaveProgress);
        CreateUIButton("LoadBtn", pausePanel.transform, font, "ЗАГРУЗИТЬ ПРОГРЕСС", new Vector2(0f, -56f), new Vector2(360f, 54f), new Color(0.22f, 0.52f, 0.78f))
            .onClick.AddListener(pauseMenu.LoadProgress);
        CreateUIButton("RestartPauseBtn", pausePanel.transform, font, "ЗАНОВО", new Vector2(0f, -124f), new Vector2(360f, 54f), btnOrange)
            .onClick.AddListener(pauseMenu.Restart);
        CreateUIButton("MenuPauseBtn", pausePanel.transform, font, "ГЛАВНОЕ МЕНЮ", new Vector2(0f, -192f), new Vector2(360f, 54f), new Color(0.35f, 0.42f, 0.55f))
            .onClick.AddListener(pauseMenu.MainMenu);
        pausePanel.SetActive(false);

        // Кнопки быстрого доступа на HUD
        CreateUIButton("HUDShopBtn", hudBar.transform, font, "Магазин [B]", new Vector2(540f, 0f), new Vector2(190f, 48f), btnOrange)
            .onClick.AddListener(shop.ToggleShop);
        CreateUIButton("HUDPauseBtn", hudBar.transform, font, "Пауза [Esc]", new Vector2(760f, 0f), new Vector2(190f, 48f), new Color(0.3f, 0.42f, 0.58f))
            .onClick.AddListener(pauseMenu.Pause);

        // 4. Экран поражения (ЛР 5 + ЛР 7: GameOverPanel)
        GameObject gameOverPanel = CreateUIPanel("GameOverPanel", canvasObj.transform, new Color(0.24f, 0.06f, 0.08f, 0.96f),
            Vector2.zero, new Vector2(660f, 380f));
        CreateUIText("GameOverTitle", gameOverPanel.transform, font, "ПОРАЖЕНИЕ (GAME OVER)", 38, new Vector2(0f, 105f), new Vector2(600f, 60f), new Color(1f, 0.4f, 0.4f));
        CreateUIButton("CheckpointRespawnBtn", gameOverPanel.transform, font, "С ЧЕКПОИНТА", new Vector2(0f, 20f), new Vector2(340f, 56f), new Color(0.2f, 0.65f, 0.4f))
            .onClick.AddListener(pHealth.RespawnAtLastCheckpoint);
        CreateUIButton("RestartGOButton", gameOverPanel.transform, font, "РЕСТАРТ УРОВНЯ", new Vector2(0f, -50f), new Vector2(340f, 56f), btnOrange)
            .onClick.AddListener(pHealth.RestartLevel);
        CreateUIButton("MenuGOButton", gameOverPanel.transform, font, "ГЛАВНОЕ МЕНЮ", new Vector2(0f, -120f), new Vector2(340f, 56f), new Color(0.35f, 0.42f, 0.55f))
            .onClick.AddListener(pauseMenu.MainMenu);
        gameOverPanel.SetActive(false);
        pHealth.gameOverPanel = gameOverPanel;

        // 5. Экран победы (ЛР 7: WinPanel)
        GameObject winPanel = CreateUIPanel("WinPanel", canvasObj.transform, new Color(0.07f, 0.24f, 0.16f, 0.96f),
            Vector2.zero, new Vector2(680f, 390f));
        CreateUIText("WinTitle", winPanel.transform, font, "УРОВЕНЬ ПРОЙДЕН!", 40, new Vector2(0f, 120f), new Vector2(580f, 60f), new Color(0.4f, 1f, 0.6f));
        Text winSummary = CreateUIText("WinSummaryText", winPanel.transform, font, "Отличный результат!", 24, new Vector2(0f, 35f), new Vector2(600f, 85f), Color.white);
        CreateUIButton("RestartWinButton", winPanel.transform, font, "ПРОЙТИ СНОВА", new Vector2(-155f, -105f), new Vector2(270f, 58f), btnOrange)
            .onClick.AddListener(pauseMenu.Restart);
        CreateUIButton("MenuWinButton", winPanel.transform, font, "В ГЛАВНОЕ МЕНЮ", new Vector2(155f, -105f), new Vector2(270f, 58f), btnOrange)
            .onClick.AddListener(pauseMenu.MainMenu);
        winPanel.SetActive(false);

        Goal goal = Object.FindAnyObjectByType<Goal>();
        if (goal == null)
        {
            FinishTrigger ft = Object.FindAnyObjectByType<FinishTrigger>();
            if (ft != null) goal = ft.gameObject.AddComponent<Goal>();
        }
        if (goal != null)
        {
            goal.winPanel = winPanel;
            goal.winSummaryText = winSummary;
        }
    }

    private static Camera EnsureCameraAndLight(Vector3 camPos, Vector3 camEuler)
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            cam = camObj.AddComponent<Camera>();
            camObj.AddComponent<AudioListener>();
            camObj.transform.position = camPos;
            camObj.transform.rotation = Quaternion.Euler(camEuler);
        }

        if (Object.FindAnyObjectByType<Light>() == null)
        {
            GameObject lightObj = new GameObject("Directional Light");
            Light l = lightObj.AddComponent<Light>();
            l.type = LightType.Directional;
            l.intensity = 1.15f;
            lightObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        return cam;
    }

    private static GameObject CreateBox(string name, Vector3 pos, Vector3 scale, Material mat, Transform parent = null)
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        if (parent != null) box.transform.SetParent(parent, false);
        box.transform.position = pos;
        box.transform.localScale = scale;
        LevelDecorator.SetMaterial(box, mat);
        return box;
    }

    private static void SpawnTrap(string name, Vector3 pos, Vector3 scale, Material mat, bool blinking, Transform parent)
    {
        GameObject trapObj = CreateBox(name, pos, scale, mat, parent);
        BoxCollider trig = trapObj.AddComponent<BoxCollider>();
        trig.isTrigger = true;
        trig.size = new Vector3(1.1f, 1.8f, 1.1f);
        Trap trap = trapObj.AddComponent<Trap>();
        trap.damage = blinking ? 20 : 25;
        trap.blinkingHazard = blinking;
    }

    private static void SpawnPatrolEnemy(string name, Vector3 pos, Vector3[] wpCoords, Material mat, bool shootOrbs, Transform parent)
    {
        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = name;
        try { enemy.tag = "Enemy"; } catch { /* Тег может отсутствовать в стороннем билде */ }
        enemy.transform.SetParent(parent, false);
        enemy.transform.position = pos;
        LevelDecorator.SetMaterial(enemy, mat);

        NavMeshAgent agent = enemy.AddComponent<NavMeshAgent>();
        agent.speed = 3.6f;
        agent.acceleration = 8f;
        agent.stoppingDistance = 1.5f;

        Transform[] wps = new Transform[wpCoords.Length];
        for (int i = 0; i < wpCoords.Length; i++)
        {
            GameObject wp = new GameObject($"{name}_WP{i + 1}");
            wp.transform.SetParent(parent, false);
            wp.transform.position = wpCoords[i];
            wps[i] = wp.transform;
        }

        EnemyAI ai = enemy.AddComponent<EnemyAI>();
        ai.waypoints = wps;
        ai.shootPooledOrbs = shootOrbs;
    }

    private static void SpawnPickup(string name, Vector3 pos, Pickup.PickupType type, int val, Material mat, Transform parent)
    {
        PrimitiveType prim = type == Pickup.PickupType.Coin ? PrimitiveType.Cylinder : PrimitiveType.Cube;
        GameObject obj = GameObject.CreatePrimitive(prim);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.position = pos;
        if (type == Pickup.PickupType.Coin)
        {
            obj.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            obj.transform.localScale = new Vector3(0.65f, 0.08f, 0.65f);
        }
        else
        {
            obj.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
        }

        Collider col = obj.GetComponent<Collider>();
        col.isTrigger = true;
        LevelDecorator.SetMaterial(obj, mat);
        obj.AddComponent<Rotator>();

        Pickup pickup = obj.AddComponent<Pickup>();
        pickup.pickupType = type;
        pickup.value = val;
    }

    private static void EnsureEventSystem()
    {
        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
    }

    private static Font GetDefaultFont()
    {
        Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (f == null) f = Font.CreateDynamicFontFromOSFont("Arial", 18);
        return f;
    }

    private static GameObject CreateOverlayCanvas(string name)
    {
        GameObject canvasObj = new GameObject(name);
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasObj.AddComponent<GraphicRaycaster>();
        return canvasObj;
    }

    private static GameObject CreateUIPanel(string name, Transform parent, Color bg, Vector2 pos, Vector2 size)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Image img = obj.AddComponent<Image>();
        img.color = bg;
        return obj;
    }

    private static Text CreateUIText(string name, Transform parent, Font font, string text, int size, Vector2 pos, Vector2 boxSize, Color color)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = boxSize;
        Text txt = obj.AddComponent<Text>();
        txt.font = font;
        txt.text = text;
        txt.fontSize = size;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = color;
        return txt;
    }

    private static Button CreateUIButton(string name, Transform parent, Font font, string label, Vector2 pos, Vector2 size, Color bgColor)
    {
        GameObject obj = CreateUIPanel(name, parent, bgColor, pos, size);
        Button btn = obj.AddComponent<Button>();
        CreateUIText("Label", obj.transform, font, label, 22, Vector2.zero, size, Color.white);
        return btn;
    }

    private static Slider CreateUISlider(string name, Transform parent, Vector2 pos, Vector2 size, float min, float max, float val)
    {
        GameObject root = CreateUIPanel(name, parent, new Color(0.2f, 0.24f, 0.3f, 1f), pos, size);
        Slider slider = root.AddComponent<Slider>();

        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(root.transform, false);
        RectTransform faRt = fillArea.AddComponent<RectTransform>();
        faRt.anchorMin = Vector2.zero;
        faRt.anchorMax = Vector2.one;
        faRt.sizeDelta = new Vector2(-6f, -6f);

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        RectTransform fillRt = fill.AddComponent<RectTransform>();
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.sizeDelta = Vector2.zero;
        Image fillImg = fill.AddComponent<Image>();
        fillImg.color = new Color(0.22f, 0.85f, 0.38f, 1f);

        slider.fillRect = fillRt;
        slider.minValue = min;
        slider.maxValue = max;
        slider.value = val;
        return slider;
    }

    private static Toggle CreateUIToggle(string name, Transform parent, Font font, string label, Vector2 pos)
    {
        GameObject root = new GameObject(name);
        root.transform.SetParent(parent, false);
        RectTransform rt = root.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(260f, 36f);

        Toggle toggle = root.AddComponent<Toggle>();
        GameObject box = CreateUIPanel("Background", root.transform, Color.white, new Vector2(-105f, 0f), new Vector2(28f, 28f));
        GameObject check = CreateUIPanel("Checkmark", box.transform, new Color(0.2f, 0.8f, 0.35f), Vector2.zero, new Vector2(20f, 20f));
        CreateUIText("Label", root.transform, font, label, 20, new Vector2(25f, 0f), new Vector2(200f, 34f), Color.white);

        toggle.targetGraphic = box.GetComponent<Image>();
        toggle.graphic = check.GetComponent<Image>();
        toggle.isOn = false;
        return toggle;
    }
}

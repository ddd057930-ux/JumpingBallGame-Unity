#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class BuildAndCaptureTools
{
    static BuildAndCaptureTools()
    {
        EditorApplication.delayCall += RunFirstTimeAutoSetup;
    }

    private static void RunFirstTimeAutoSetup()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (!File.Exists("Assets/_Materials/GrassMaterial.mat"))
        {
            SetupAllProjectAssetsAndScenes();
        }
    }

    [MenuItem("JumpingBallGame/1. Собрать все сцены, материалы и префабы (ЛР 2-8)")]
    public static void SetupAllProjectAssetsAndScenes()
    {
        EnsureFolders();
        CreateMaterialsAndPrefabs();

        // 1. MenuScene
        var menuScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SceneBootstrapper.EnsureMenuScene();
        MenuManager mm = Object.FindAnyObjectByType<MenuManager>();
        if (mm != null && GameObject.Find("MainMenuPanel") == null) mm.BuildMenu();
        EditorSceneManager.SaveScene(menuScene, "Assets/Scenes/MenuScene.unity");

        // 2. Lab2_CameraAndUI
        var lab2Scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SceneBootstrapper.EnsureLab2Scene();
        EditorSceneManager.SaveScene(lab2Scene, "Assets/Scenes/Lab2_CameraAndUI.unity");

        // 3. SampleScene (основная сцена ЛР 3-8)
        var sampleScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SceneBootstrapper.EnsureSampleScene();
        MarkGroundNavigationStatic();
        EditorSceneManager.SaveScene(sampleScene, "Assets/Scenes/SampleScene.unity");

        // Build Settings
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MenuScene.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/SampleScene.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Lab2_CameraAndUI.unity", true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[JumpingBallGame] Все сцены, материалы и префабы для ЛР 2–8 успешно собраны!");
    }

    [MenuItem("JumpingBallGame/2. Снять скриншоты камер и сцен в папку Screenshots/")]
    public static void CaptureAllReportScreenshots()
    {
        string outDir = Path.Combine(Directory.GetParent(Application.dataPath)!.FullName, "Screenshots");
        Directory.CreateDirectory(outDir);

        // Скриншоты 5 режимов камеры из ЛР 2
        EditorSceneManager.OpenScene("Assets/Scenes/Lab2_CameraAndUI.unity");
        CameraModeSwitcher switcher = Object.FindAnyObjectByType<CameraModeSwitcher>();
        Camera cam = Camera.main;
        if (switcher != null && cam != null)
        {
            string[] names = { "Lab2_Cam1_FPS", "Lab2_Cam2_TPS", "Lab2_Cam3_2DSide", "Lab2_Cam4_2DTopDown", "Lab2_Cam5_Isometric" };
            for (int i = 1; i <= 5; i++)
            {
                switcher.SetMode(i);
                RenderCameraToPng(cam, Path.Combine(outDir, names[i - 1] + ".png"));
            }
        }

        // Скриншот основной игровой сцены SampleScene
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        if (Camera.main != null)
        {
            RenderCameraToPng(Camera.main, Path.Combine(outDir, "SampleScene_Overview.png"));
        }

        Debug.Log("[JumpingBallGame] Скриншоты сохранены в: " + outDir);
        EditorUtility.RevealInFinder(outDir);
    }

    [MenuItem("JumpingBallGame/3. Собрать финальный билд Windows (.exe)")]
    public static void BuildWindowsExecutable()
    {
        if (!File.Exists("Assets/_Materials/GrassMaterial.mat"))
        {
            SetupAllProjectAssetsAndScenes();
        }

        string projectRoot = Directory.GetParent(Application.dataPath)!.FullName;
        string buildFolder = Path.Combine(projectRoot, "Build");
        Directory.CreateDirectory(buildFolder);
        string exePath = Path.Combine(buildFolder, "JumpingBallGame.exe");

        BuildPlayerOptions opts = new BuildPlayerOptions
        {
            scenes = new[]
            {
                "Assets/Scenes/MenuScene.unity",
                "Assets/Scenes/SampleScene.unity",
                "Assets/Scenes/Lab2_CameraAndUI.unity"
            },
            locationPathName = exePath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(opts);
        Debug.Log($"[JumpingBallGame] Сборка завершена: {report.summary.result} -> {exePath}");
        if (File.Exists(exePath))
        {
            EditorUtility.RevealInFinder(exePath);
        }
    }

    private static void EnsureFolders()
    {
        if (!AssetDatabase.IsValidFolder("Assets/_Materials"))
            AssetDatabase.CreateFolder("Assets", "_Materials");
        if (!AssetDatabase.IsValidFolder("Assets/_Prefabs"))
            AssetDatabase.CreateFolder("Assets", "_Prefabs");
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");
    }

    private static void CreateMaterialsAndPrefabs()
    {
        SaveMaterial("GrassMaterial", new Color(0.24f, 0.62f, 0.28f));
        SaveMaterial("GreenMaterial", new Color(0.22f, 0.7f, 0.28f));
        SaveMaterial("BlueMaterial", new Color(0.2f, 0.45f, 0.95f));
        SaveMaterial("RedMaterial", new Color(0.9f, 0.2f, 0.2f));
        SaveMaterial("FinishMaterial", new Color(0.15f, 0.85f, 0.95f));
        SaveMaterial("BouncyMaterial", new Color(0.92f, 0.2f, 0.25f));
        SaveMaterial("CoinMaterial", new Color(0.98f, 0.82f, 0.12f));
        SaveMaterial("WallMaterial", new Color(0.52f, 0.54f, 0.58f));

        // Префаб врага (ЛР 2 / ЛР 5)
        CreateSimplePrefab("Enemy", PrimitiveType.Sphere, "Assets/_Materials/RedMaterial.mat");
        // Префаб монеты (ЛР 3 / ЛР 6)
        CreateCoinPrefab();
    }

    private static Material SaveMaterial(string name, Color color)
    {
        string path = $"Assets/_Materials/{name}.mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;

        Material mat = LevelDecorator.MakeMaterial(name, color);
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    private static void CreateSimplePrefab(string name, PrimitiveType prim, string matPath)
    {
        string prefabPath = $"Assets/_Prefabs/{name}.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null) return;

        GameObject temp = GameObject.CreatePrimitive(prim);
        temp.name = name;
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat != null) temp.GetComponent<Renderer>().sharedMaterial = mat;
        PrefabUtility.SaveAsPrefabAsset(temp, prefabPath);
        Object.DestroyImmediate(temp);
    }

    private static void CreateCoinPrefab()
    {
        string prefabPath = "Assets/_Prefabs/Coin.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null) return;

        GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        temp.name = "Coin";
        temp.transform.localScale = new Vector3(0.65f, 0.08f, 0.65f);
        temp.GetComponent<Collider>().isTrigger = true;
        Material mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Materials/CoinMaterial.mat");
        if (mat != null) temp.GetComponent<Renderer>().sharedMaterial = mat;
        temp.AddComponent<Rotator>();
        temp.AddComponent<Pickup>();
        PrefabUtility.SaveAsPrefabAsset(temp, prefabPath);
        Object.DestroyImmediate(temp);
    }

    private static void MarkGroundNavigationStatic()
    {
        GameObject ground = GameObject.Find("Ground");
        if (ground != null)
        {
            GameObjectUtility.SetStaticEditorFlags(ground, StaticEditorFlags.BatchingStatic);
        }
    }

    private static void RenderCameraToPng(Camera cam, string outPath)
    {
        int w = 1920, h = 1080;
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
        File.WriteAllBytes(outPath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }
}
#endif

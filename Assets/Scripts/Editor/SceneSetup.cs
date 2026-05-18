#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public static class SceneSetup
{
    [MenuItem("TankBattle/Setup All Scenes")]
    public static void SetupAllScenes()
    {
        SetupGameScene();
        SetupMainMenuScene();
        Debug.Log("[TankBattle] All scenes set up! Check Assets/Scenes/");
    }

    [MenuItem("TankBattle/Setup Game Scene")]
    public static void SetupGameScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Camera
        Camera cam = Object.FindFirstObjectByType<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 8f;
        cam.backgroundColor = new Color(0.1f, 0.1f, 0.1f);
        cam.transform.position = new Vector3(0, 0, -10);

        // Managers root
        GameObject managers = new GameObject("--- Managers ---");
        CreateGameManager(managers);
        CreateScoreManager(managers);
        CreateAudioManager(managers);

        // Map root
        GameObject mapRoot = new GameObject("MapRoot");

        // Map Generator
        GameObject mapGenGo = new GameObject("MapGenerator");
        var mapGen = mapGenGo.AddComponent<MapGenerator>();
        mapGen.mapRoot = mapRoot.transform;

        // Spawn points
        GameObject spawns = new GameObject("--- SpawnPoints ---");

        var playerSpawn = new GameObject("PlayerSpawn");
        playerSpawn.transform.parent = spawns.transform;
        playerSpawn.transform.position = new Vector3(0, -6.5f, 0);

        var enemySpawn1 = new GameObject("EnemySpawn1");
        enemySpawn1.transform.parent = spawns.transform;
        enemySpawn1.transform.position = new Vector3(-6.5f, 7f, 0);

        var enemySpawn2 = new GameObject("EnemySpawn2");
        enemySpawn2.transform.parent = spawns.transform;
        enemySpawn2.transform.position = new Vector3(0f, 7f, 0);

        var enemySpawn3 = new GameObject("EnemySpawn3");
        enemySpawn3.transform.parent = spawns.transform;
        enemySpawn3.transform.position = new Vector3(6.5f, 7f, 0);

        // Base (Eagle)
        GameObject baseGo = CreateBase();

        // GameManager references
        var gm = Object.FindFirstObjectByType<GameManager>();
        if (gm != null)
        {
            gm.playerSpawnPoint = playerSpawn.transform;
            gm.enemySpawnPoints = new Transform[]
            {
                enemySpawn1.transform, enemySpawn2.transform, enemySpawn3.transform
            };
            gm.baseTransform = baseGo.transform;
        }

        // Canvas / UI
        CreateGameUI();

        // Lighting
        CreateLighting();

        // Save scene
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/GameScene.unity");
        Debug.Log("[TankBattle] GameScene saved to Assets/Scenes/GameScene.unity");
    }

    static void CreateGameManager(GameObject parent)
    {
        var go = new GameObject("GameManager");
        go.transform.parent = parent.transform;
        go.AddComponent<GameManager>();
    }

    static void CreateScoreManager(GameObject parent)
    {
        var go = new GameObject("ScoreManager");
        go.transform.parent = parent.transform;
        go.AddComponent<ScoreManager>();
    }

    static void CreateAudioManager(GameObject parent)
    {
        var go = new GameObject("AudioManager");
        go.transform.parent = parent.transform;
        go.AddComponent<AudioManager>();
    }

    static GameObject CreateBase()
    {
        var go = new GameObject("Base");
        go.transform.position = new Vector3(0, -7.5f, 0);
        go.tag = "Base";

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = CreateSquareSprite(new Color(1f, 0.6f, 0f));
        sr.sortingLayerName = "Units";
        sr.color = new Color(1f, 0.6f, 0f);

        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1f, 1f);
        col.isTrigger = true;
        go.AddComponent<Base>();

        var label = new GameObject("Label");
        label.transform.parent = go.transform;
        label.transform.localPosition = new Vector3(0, -0.8f, 0);

        return go;
    }

    static void CreateGameUI()
    {
        var canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGo.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1280, 720);
        canvasGo.AddComponent<GraphicRaycaster>();

        // HUD Panel
        var hudPanel = CreatePanel(canvasGo.transform, "HUDPanel", new Vector2(1, 1), new Vector2(0, 0), new Vector2(0, 0), new Vector2(1, 1));
        hudPanel.GetComponent<Image>().color = new Color(0, 0, 0, 0);

        var scoreText = CreateTMPText(hudPanel.transform, "ScoreText", "SCORE\n000000",
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(10, -10), new Vector2(150, 60));

        var hiText = CreateTMPText(hudPanel.transform, "HiScoreText", "HI-SCORE\n000000",
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -10), new Vector2(200, 60));
        hiText.alignment = TextAlignmentOptions.Center;

        var livesText = CreateTMPText(hudPanel.transform, "LivesText", "LIVES\n3",
            new Vector2(1, 1), new Vector2(1, 1), new Vector2(-10, -10), new Vector2(100, 60));
        livesText.alignment = TextAlignmentOptions.Right;

        var stageText = CreateTMPText(hudPanel.transform, "StageText", "STAGE\n01",
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(-10, 60), new Vector2(100, 60));
        stageText.alignment = TextAlignmentOptions.Right;

        var enemyText = CreateTMPText(hudPanel.transform, "EnemyText", "ENEMY\n20",
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(-10, 10), new Vector2(100, 50));
        enemyText.alignment = TextAlignmentOptions.Right;

        // Stage Announcement Panel
        var announcePanel = CreatePanel(canvasGo.transform, "StageAnnouncementPanel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-200, -40), new Vector2(400, 80));
        announcePanel.GetComponent<Image>().color = new Color(0, 0, 0, 0.8f);
        var announceText = CreateTMPText(announcePanel.transform, "AnnouncementText", "STAGE  1",
            new Vector2(0, 0), new Vector2(1, 1), Vector2.zero, Vector2.zero);
        announceText.alignment = TextAlignmentOptions.Center;
        announceText.fontSize = 36;
        var announceFitter = announceText.GetComponent<RectTransform>();
        announceFitter.anchorMin = Vector2.zero;
        announceFitter.anchorMax = Vector2.one;
        announceFitter.offsetMin = Vector2.zero;
        announceFitter.offsetMax = Vector2.zero;
        announcePanel.SetActive(false);

        // Stage Clear Panel
        var clearPanel = CreatePanel(canvasGo.transform, "StageClearPanel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-200, -60), new Vector2(400, 120));
        clearPanel.GetComponent<Image>().color = new Color(0f, 0.5f, 0f, 0.9f);
        var clearText = CreateTMPText(clearPanel.transform, "StageClearText", "STAGE COMPLETE!",
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        clearText.alignment = TextAlignmentOptions.Center;
        clearText.fontSize = 30;
        var bonusText = CreateTMPText(clearPanel.transform, "BonusText", "",
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, -40), new Vector2(0, 30));
        bonusText.alignment = TextAlignmentOptions.Center;
        clearPanel.SetActive(false);

        // Pause Panel
        var pausePanel = CreatePanel(canvasGo.transform, "PausePanel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-150, -100), new Vector2(300, 200));
        pausePanel.GetComponent<Image>().color = new Color(0, 0, 0, 0.85f);
        CreateTMPText(pausePanel.transform, "PauseTitle", "PAUSED",
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -10), new Vector2(0, 50))
            .alignment = TextAlignmentOptions.Center;
        CreateButton(pausePanel.transform, "ResumeBtn", "RESUME", new Vector2(0, -70));
        CreateButton(pausePanel.transform, "MenuBtn2", "MAIN MENU", new Vector2(0, -130));
        pausePanel.SetActive(false);

        // Game Over Panel
        var gameOverPanel = CreatePanel(canvasGo.transform, "GameOverPanel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-200, -150), new Vector2(400, 300));
        gameOverPanel.GetComponent<Image>().color = new Color(0.1f, 0f, 0f, 0.95f);
        CreateTMPText(gameOverPanel.transform, "GameOverTitle", "GAME OVER",
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -20), new Vector2(0, 60))
            .alignment = TextAlignmentOptions.Center;
        var goScore = CreateTMPText(gameOverPanel.transform, "GameOverScore", "SCORE: 000000",
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -90), new Vector2(0, 40));
        goScore.alignment = TextAlignmentOptions.Center;
        var goHi = CreateTMPText(gameOverPanel.transform, "GameOverHiScore", "HI-SCORE: 000000",
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -135), new Vector2(0, 40));
        goHi.alignment = TextAlignmentOptions.Center;
        var restartBtn = CreateButton(gameOverPanel.transform, "RestartBtn", "PLAY AGAIN", new Vector2(0, -200));
        CreateButton(gameOverPanel.transform, "MenuBtn", "MAIN MENU", new Vector2(0, -245));
        gameOverPanel.SetActive(false);

        // Wire UIManager
        var uiManagerGo = new GameObject("UIManager");
        uiManagerGo.transform.parent = canvasGo.transform;
        var ui = uiManagerGo.AddComponent<UIManager>();
        ui.hudPanel = hudPanel;
        ui.scoreText = scoreText;
        ui.highScoreText = hiText;
        ui.livesText = livesText;
        ui.stageText = stageText;
        ui.enemiesRemainingText = enemyText;
        ui.gameOverPanel = gameOverPanel;
        ui.stageClearPanel = clearPanel;
        ui.pausePanel = pausePanel;
        ui.stageAnnouncementPanel = announcePanel;
        ui.stageAnnouncementText = announcePanel.GetComponentInChildren<TextMeshProUGUI>();
        ui.stageClearText = clearText;
        ui.bonusText = bonusText;
        ui.gameOverScoreText = goScore;
        ui.gameOverHighScoreText = goHi;
        ui.restartButton = restartBtn;
    }

    static GameObject CreatePanel(Transform parent, string name, Vector2 pivot, Vector2 anchorMin,
        Vector2 anchorMax, Vector2 sizeDelta)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.pivot = pivot;
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.sizeDelta = sizeDelta;
        var img = go.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0);
        return go;
    }

    static GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 offsetMin, Vector2 offsetMax)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
        var img = go.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0);
        return go;
    }

    static TextMeshProUGUI CreateTMPText(Transform parent, string name, string text,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = 18;
        tmp.color = Color.white;
        return tmp;
    }

    static Button CreateButton(Transform parent, string name, string label, Vector2 anchoredPos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = new Vector2(200, 40);

        var img = go.AddComponent<Image>();
        img.color = new Color(0.2f, 0.2f, 0.2f);
        var btn = go.AddComponent<Button>();

        var textGo = new GameObject("Text");
        textGo.transform.SetParent(go.transform, false);
        var textRt = textGo.AddComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = Vector2.zero;
        textRt.offsetMax = Vector2.zero;
        var tmp = textGo.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 20;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;

        return btn;
    }

    static void CreateLighting()
    {
        var lightGo = new GameObject("GlobalLight");
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = Color.white;
        light.intensity = 1f;
    }

    [MenuItem("TankBattle/Setup Main Menu Scene")]
    public static void SetupMainMenuScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera cam = Object.FindFirstObjectByType<Camera>();
        cam.orthographic = true;
        cam.backgroundColor = new Color(0.05f, 0.05f, 0.1f);
        cam.transform.position = new Vector3(0, 0, -10);

        // Canvas
        var canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        canvasGo.AddComponent<GraphicRaycaster>();

        // Title
        var titleGo = new GameObject("Title");
        titleGo.transform.SetParent(canvasGo.transform, false);
        var titleRt = titleGo.AddComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0.5f, 0.5f);
        titleRt.anchorMax = new Vector2(0.5f, 0.5f);
        titleRt.anchoredPosition = new Vector2(0, 150);
        titleRt.sizeDelta = new Vector2(600, 100);
        var titleTmp = titleGo.AddComponent<TextMeshProUGUI>();
        titleTmp.text = "TANK BATTLE";
        titleTmp.fontSize = 72;
        titleTmp.alignment = TextAlignmentOptions.Center;
        titleTmp.color = new Color(1f, 0.8f, 0f);

        // Hi-Score
        var hiGo = new GameObject("HiScoreText");
        hiGo.transform.SetParent(canvasGo.transform, false);
        var hiRt = hiGo.AddComponent<RectTransform>();
        hiRt.anchorMin = new Vector2(0.5f, 0.5f);
        hiRt.anchorMax = new Vector2(0.5f, 0.5f);
        hiRt.anchoredPosition = new Vector2(0, 50);
        hiRt.sizeDelta = new Vector2(400, 40);
        var hiTmp = hiGo.AddComponent<TextMeshProUGUI>();
        hiTmp.text = "HI-SCORE: 000000";
        hiTmp.fontSize = 24;
        hiTmp.alignment = TextAlignmentOptions.Center;
        hiTmp.color = Color.white;

        // Start Button
        var startBtn = CreateButton(canvasGo.transform, "StartButton", "PLAY GAME", new Vector2(0, -40));
        var startBtnRt = startBtn.GetComponent<RectTransform>();
        startBtnRt.anchorMin = new Vector2(0.5f, 0.5f);
        startBtnRt.anchorMax = new Vector2(0.5f, 0.5f);
        startBtnRt.anchoredPosition = new Vector2(0, -40);
        startBtnRt.sizeDelta = new Vector2(250, 55);

        // Quit Button
        var quitBtn = CreateButton(canvasGo.transform, "QuitButton", "QUIT", new Vector2(0, -110));
        var quitBtnRt = quitBtn.GetComponent<RectTransform>();
        quitBtnRt.anchorMin = new Vector2(0.5f, 0.5f);
        quitBtnRt.anchorMax = new Vector2(0.5f, 0.5f);
        quitBtnRt.anchoredPosition = new Vector2(0, -110);
        quitBtnRt.sizeDelta = new Vector2(250, 55);

        // Controls hint
        var ctrlGo = new GameObject("ControlsHint");
        ctrlGo.transform.SetParent(canvasGo.transform, false);
        var ctrlRt = ctrlGo.AddComponent<RectTransform>();
        ctrlRt.anchorMin = new Vector2(0.5f, 0f);
        ctrlRt.anchorMax = new Vector2(0.5f, 0f);
        ctrlRt.anchoredPosition = new Vector2(0, 40);
        ctrlRt.sizeDelta = new Vector2(600, 30);
        var ctrlTmp = ctrlGo.AddComponent<TextMeshProUGUI>();
        ctrlTmp.text = "WASD / Arrow Keys: Move    Space: Shoot    ESC: Pause";
        ctrlTmp.fontSize = 16;
        ctrlTmp.alignment = TextAlignmentOptions.Center;
        ctrlTmp.color = new Color(0.7f, 0.7f, 0.7f);

        // MenuUI script
        var menuUiGo = new GameObject("MainMenuUI");
        menuUiGo.transform.SetParent(canvasGo.transform, false);
        var menuUI = menuUiGo.AddComponent<MainMenuUI>();
        menuUI.startButton = startBtn;
        menuUI.quitButton = quitBtn;
        menuUI.highScoreText = hiTmp;

        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainMenu.unity");
        Debug.Log("[TankBattle] MainMenu saved to Assets/Scenes/MainMenu.unity");
    }

    static Sprite CreateSquareSprite(Color color)
    {
        var tex = new Texture2D(32, 32);
        var pixels = new Color[32 * 32];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32);
    }
}
#endif

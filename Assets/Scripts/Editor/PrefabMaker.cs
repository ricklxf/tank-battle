#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

public static class PrefabMaker
{
    private const string PrefabPath = "Assets/Resources/Prefabs";
    private const string SpritePath = "Assets/Resources/Sprites";

    [MenuItem("TankBattle/Generate Prefabs")]
    public static void GenerateAllPrefabs()
    {
        AssetDatabase.Refresh();
        Directory.CreateDirectory(PrefabPath);

        CreatePlayerTankPrefab();
        CreateEnemyTankPrefabs();
        CreateBulletPrefab();
        CreateBrickWallPrefab();
        CreateSteelWallPrefab();
        CreateBasePrefab();
        CreateExplosionPrefab();

        AssetDatabase.Refresh();
        Debug.Log("[TankBattle] All prefabs generated in " + PrefabPath);
    }

    static Sprite LoadSprite(string name)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritePath}/{name}.png");
    }

    static void SavePrefab(GameObject go, string name)
    {
        string path = $"{PrefabPath}/{name}.prefab";
        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
    }

    static void CreatePlayerTankPrefab()
    {
        var go = new GameObject("PlayerTank");

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite("PlayerTank");
        sr.sortingLayerName = "Units";
        sr.sortingOrder = 1;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.9f, 0.9f);

        go.AddComponent<TankHealth>();
        var tank = go.AddComponent<PlayerTank>();

        var firePoint = new GameObject("FirePoint");
        firePoint.transform.parent = go.transform;
        firePoint.transform.localPosition = new Vector3(0, 0.55f, 0);
        tank.firePoint = firePoint.transform;
        tank.tankBodyRenderer = sr;

        go.tag = "Player";
        go.layer = LayerMask.NameToLayer("Player");

        SavePrefab(go, "PlayerTank");
    }

    static void CreateEnemyTankPrefabs()
    {
        var types = new[]
        {
            ("EnemyTank_Basic",   EnemyType.Basic,   "EnemyTank_Basic",   new Color(0.3f, 0.8f, 0.3f), 100),
            ("EnemyTank_Fast",    EnemyType.Fast,    "EnemyTank_Fast",    new Color(0.8f, 0.8f, 0.2f), 200),
            ("EnemyTank_Power",   EnemyType.Power,   "EnemyTank_Power",   new Color(0.8f, 0.3f, 0.3f), 300),
            ("EnemyTank_Armored", EnemyType.Armored, "EnemyTank_Armored", new Color(0.5f, 0.5f, 0.7f), 400),
        };

        foreach (var (prefabName, type, spriteName, color, score) in types)
        {
            var go = new GameObject(prefabName);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = LoadSprite(spriteName);
            sr.color = color;
            sr.sortingLayerName = "Units";

            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            go.AddComponent<BoxCollider2D>().size = new Vector2(0.9f, 0.9f);
            go.AddComponent<TankHealth>();
            var tank = go.AddComponent<EnemyTank>();
            tank.enemyType = type;
            tank.tankColor = color;
            tank.scoreValue = score;
            tank.tankBodyRenderer = sr;

            var firePoint = new GameObject("FirePoint");
            firePoint.transform.parent = go.transform;
            firePoint.transform.localPosition = new Vector3(0, 0.55f, 0);
            tank.firePoint = firePoint.transform;

            go.tag = "Enemy";
            go.layer = LayerMask.NameToLayer("Enemy");

            SavePrefab(go, prefabName);
        }
    }

    static void CreateBulletPrefab()
    {
        var go = new GameObject("Bullet");

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite("Bullet");
        sr.sortingLayerName = "Units";
        sr.sortingOrder = 2;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        var col = go.AddComponent<CircleCollider2D>();
        col.radius = 0.1f;
        col.isTrigger = true;

        go.AddComponent<Bullet>();
        go.tag = "Bullet";
        go.layer = LayerMask.NameToLayer("Bullet");

        SavePrefab(go, "Bullet");
    }

    static void CreateBrickWallPrefab()
    {
        var go = new GameObject("BrickWall");

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite("BrickWall");
        sr.sortingLayerName = "Map";

        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1f, 1f);

        var wall = go.AddComponent<Wall>();
        wall.isDestructible = true;
        go.tag = "BrickWall";

        SavePrefab(go, "BrickWall");
    }

    static void CreateSteelWallPrefab()
    {
        var go = new GameObject("SteelWall");

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite("SteelWall");
        sr.sortingLayerName = "Map";

        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1f, 1f);

        var wall = go.AddComponent<Wall>();
        wall.isDestructible = false;
        go.tag = "Wall";

        SavePrefab(go, "SteelWall");
    }

    static void CreateBasePrefab()
    {
        var go = new GameObject("Base");

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite("Base");
        sr.sortingLayerName = "Units";

        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1f, 1f);
        col.isTrigger = true;

        go.AddComponent<Base>();
        go.tag = "Base";

        SavePrefab(go, "Base");
    }

    static void CreateExplosionPrefab()
    {
        var go = new GameObject("Explosion");

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite("Explosion");
        sr.sortingLayerName = "Units";
        sr.sortingOrder = 5;

        var anim = go.AddComponent<ExplosionAnimation>();

        SavePrefab(go, "Explosion");
    }

    [MenuItem("TankBattle/Wire Prefabs to GameManager")]
    public static void WirePrefabsToGameManager()
    {
        var gm = Object.FindFirstObjectByType<GameManager>();
        if (gm == null)
        {
            Debug.LogWarning("No GameManager found in scene. Run Setup Game Scene first.");
            return;
        }

        gm.playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabPath}/PlayerTank.prefab");
        gm.enemyPrefabs = new GameObject[]
        {
            AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabPath}/EnemyTank_Basic.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabPath}/EnemyTank_Fast.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabPath}/EnemyTank_Power.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabPath}/EnemyTank_Armored.prefab"),
        };

        var mapGen = Object.FindFirstObjectByType<MapGenerator>();
        if (mapGen != null)
        {
            mapGen.brickPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabPath}/BrickWall.prefab");
            mapGen.steelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabPath}/SteelWall.prefab");
        }

        EditorUtility.SetDirty(gm);
        if (mapGen != null) EditorUtility.SetDirty(mapGen);
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();

        Debug.Log("[TankBattle] Prefabs wired to GameManager!");
    }

    [MenuItem("TankBattle/Full Setup (Run This First!)")]
    public static void FullSetup()
    {
        GenerateAllSprites();
        AssetDatabase.Refresh();
        GenerateAllPrefabs();
        AssetDatabase.Refresh();
        SceneSetup.SetupAllScenes();
        AssetDatabase.Refresh();
        Debug.Log("[TankBattle] Full setup complete! Open GameScene and press Play.");
    }
}
#endif

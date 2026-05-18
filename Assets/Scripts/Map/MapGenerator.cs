using UnityEngine;

public enum TileType { Empty, Brick, Steel, Water, Tree, Ice }

[System.Serializable]
public class MapData
{
    public int width = 26;
    public int height = 26;
    public TileType[] tiles;

    public MapData(int w, int h)
    {
        width = w; height = h;
        tiles = new TileType[w * h];
    }

    public TileType Get(int x, int y) => tiles[y * width + x];
    public void Set(int x, int y, TileType t) => tiles[y * width + x] = t;
}

public class MapGenerator : MonoBehaviour
{
    public static MapGenerator Instance { get; private set; }

    [Header("Tile Prefabs")]
    public GameObject brickPrefab;
    public GameObject steelPrefab;
    public GameObject waterPrefab;
    public GameObject treePrefab;
    public GameObject icePrefab;

    [Header("Map Settings")]
    public float tileSize = 1f;
    public Transform mapRoot;

    private static readonly int[][,] StageMaps = new int[][,]
    {
        new int[,]
        {
            {0,0,0,0,0,0,0,0,0,0,0,0,0},
            {0,1,1,0,1,1,0,1,1,0,1,1,0},
            {0,1,1,0,1,1,0,1,1,0,1,1,0},
            {0,0,0,0,0,0,0,0,0,0,0,0,0},
            {0,1,1,0,2,2,0,2,2,0,1,1,0},
            {0,1,1,0,2,2,0,2,2,0,1,1,0},
            {0,0,0,0,0,0,0,0,0,0,0,0,0},
            {0,1,1,0,1,1,0,1,1,0,1,1,0},
            {0,1,1,0,1,1,0,1,1,0,1,1,0},
            {0,0,0,0,0,0,0,0,0,0,0,0,0},
            {0,1,0,0,0,1,0,1,0,0,0,1,0},
            {0,0,0,1,0,0,0,0,0,1,0,0,0},
            {0,0,0,0,0,0,0,0,0,0,0,0,0},
        },
        new int[,]
        {
            {0,0,0,0,0,0,0,0,0,0,0,0,0},
            {0,2,2,0,1,1,0,1,1,0,2,2,0},
            {0,2,2,0,1,1,0,1,1,0,2,2,0},
            {0,0,0,0,0,0,0,0,0,0,0,0,0},
            {0,1,1,0,1,1,0,1,1,0,1,1,0},
            {0,1,0,0,1,0,0,0,1,0,0,1,0},
            {0,0,0,0,0,0,0,0,0,0,0,0,0},
            {0,1,1,2,1,1,0,1,1,2,1,1,0},
            {0,1,1,0,1,1,0,1,1,0,1,1,0},
            {0,0,0,0,0,0,0,0,0,0,0,0,0},
            {0,2,0,0,0,2,0,2,0,0,0,2,0},
            {0,0,1,1,1,0,0,0,1,1,1,0,0},
            {0,0,0,0,0,0,0,0,0,0,0,0,0},
        },
    };

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void GenerateMap(int stage)
    {
        ClearMap();

        int[,] layout = StageMaps[(stage - 1) % StageMaps.Length];
        int rows = layout.GetLength(0);
        int cols = layout.GetLength(1);

        float offsetX = -(cols * tileSize) / 2f + tileSize / 2f;
        float offsetY = -(rows * tileSize) / 2f + tileSize / 2f;

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                TileType type = (TileType)layout[y, x];
                if (type == TileType.Empty) continue;

                Vector3 pos = new Vector3(
                    offsetX + x * tileSize,
                    offsetY + (rows - 1 - y) * tileSize,
                    0f);

                SpawnTile(type, pos);
            }
        }

        SpawnBorder(rows, cols, offsetX, offsetY);
    }

    void SpawnTile(TileType type, Vector3 pos)
    {
        GameObject prefab = type switch
        {
            TileType.Brick => brickPrefab,
            TileType.Steel => steelPrefab,
            TileType.Water => waterPrefab,
            TileType.Tree => treePrefab,
            TileType.Ice => icePrefab,
            _ => null
        };

        if (prefab == null) return;

        Transform parent = mapRoot != null ? mapRoot : transform;
        Instantiate(prefab, pos, Quaternion.identity, parent);
    }

    void SpawnBorder(int rows, int cols, float offsetX, float offsetY)
    {
        if (steelPrefab == null) return;
        Transform parent = mapRoot != null ? mapRoot : transform;

        float left   = offsetX - tileSize;
        float right  = offsetX + cols * tileSize;
        float bottom = offsetY - tileSize;
        float top    = offsetY + rows * tileSize;

        for (int i = -1; i <= cols; i++)
        {
            float x = offsetX + i * tileSize;
            Instantiate(steelPrefab, new Vector3(x, top, 0), Quaternion.identity, parent);
            Instantiate(steelPrefab, new Vector3(x, bottom, 0), Quaternion.identity, parent);
        }
        for (int j = 0; j < rows; j++)
        {
            float y = offsetY + j * tileSize;
            Instantiate(steelPrefab, new Vector3(left, y, 0), Quaternion.identity, parent);
            Instantiate(steelPrefab, new Vector3(right, y, 0), Quaternion.identity, parent);
        }
    }

    public void ClearMap()
    {
        Transform parent = mapRoot != null ? mapRoot : transform;
        for (int i = parent.childCount - 1; i >= 0; i--)
            DestroyImmediate(parent.GetChild(i).gameObject);
    }
}

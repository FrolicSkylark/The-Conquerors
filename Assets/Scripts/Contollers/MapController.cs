using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MapController : MonoBehaviour
{
    [Header("Map File")]
    public static string mapFileName = "Maps/map3";

    [Header("Tilemaps")]
    [SerializeField] private GameObject grid;
    [SerializeField] private Tilemap baseTilemap;

    [SerializeField] private Tilemap edgeUpTilemap;
    [SerializeField] private Tilemap edgeRightTilemap;
    [SerializeField] private Tilemap edgeDownTilemap;
    [SerializeField] private Tilemap edgeLeftTilemap;

    [SerializeField] private Tilemap cornerUpRightTilemap;
    [SerializeField] private Tilemap cornerRightDownTilemap;
    [SerializeField] private Tilemap cornerDownLeftTilemap;
    [SerializeField] private Tilemap cornerLeftUpTilemap;

    [SerializeField] private Tilemap invCornerUpRightTilemap;
    [SerializeField] private Tilemap invCornerRightDownTilemap;
    [SerializeField] private Tilemap invCornerDownLeftTilemap;
    [SerializeField] private Tilemap invCornerLeftUpTilemap;

    [Header("Tile Settings")]
    public static int mapWorldWidth;
    public static int mapWorldHeight;
    private static char[,] mapGrid;

    public static char GetTile(int x, int y)
    {
        if (x < 0 || x >= mapWorldWidth || y < 0 || y >= mapWorldHeight) return ' ';
        return mapGrid[x, y];
    }

    private void Awake()
    {
        GameObject gridPrefab = Resources.Load<GameObject>("Prefabs/MapLoading/Grid");

        if (gridPrefab == null)
        {
            Debug.LogError("Could not load Grid prefab from Resources/Prefabs/MapLoading/Grid");
            return;
        }

        grid = Instantiate(gridPrefab, Vector3.zero, Quaternion.identity);

        baseTilemap = grid.transform.Find("Tilemap_Base")?.GetComponent<Tilemap>();

        edgeUpTilemap = grid.transform.Find("Tilemap_Edge_Up")?.GetComponent<Tilemap>();
        edgeRightTilemap = grid.transform.Find("Tilemap_Edge_Right")?.GetComponent<Tilemap>();
        edgeDownTilemap = grid.transform.Find("Tilemap_Edge_Down")?.GetComponent<Tilemap>();
        edgeLeftTilemap = grid.transform.Find("Tilemap_Edge_Left")?.GetComponent<Tilemap>();

        cornerUpRightTilemap = grid.transform.Find("Tilemap_Corner_UpRight")?.GetComponent<Tilemap>();
        cornerRightDownTilemap = grid.transform.Find("Tilemap_Corner_RightDown")?.GetComponent<Tilemap>();
        cornerDownLeftTilemap = grid.transform.Find("Tilemap_Corner_DownLeft")?.GetComponent<Tilemap>();
        cornerLeftUpTilemap = grid.transform.Find("Tilemap_Corner_LeftUp")?.GetComponent<Tilemap>();

        invCornerUpRightTilemap = grid.transform.Find("Tilemap_InvCorner_UpRight")?.GetComponent<Tilemap>();
        invCornerRightDownTilemap = grid.transform.Find("Tilemap_InvCorner_RightDown")?.GetComponent<Tilemap>();
        invCornerDownLeftTilemap = grid.transform.Find("Tilemap_InvCorner_DownLeft")?.GetComponent<Tilemap>();
        invCornerLeftUpTilemap = grid.transform.Find("Tilemap_InvCorner_LeftUp")?.GetComponent<Tilemap>();

        ValidateTilemaps();
    }

    void Start()
    {
        GenerateMap();
    }

    void ValidateTilemaps()
    {
        if (baseTilemap == null) Debug.LogError("Tilemap_Base not found");

        if (edgeUpTilemap == null) Debug.LogError("Tilemap_Edge_Up not found");
        if (edgeRightTilemap == null) Debug.LogError("Tilemap_Edge_Right not found");
        if (edgeDownTilemap == null) Debug.LogError("Tilemap_Edge_Down not found");
        if (edgeLeftTilemap == null) Debug.LogError("Tilemap_Edge_Left not found");

        if (cornerUpRightTilemap == null) Debug.LogError("Tilemap_Corner_UpRight not found");
        if (cornerRightDownTilemap == null) Debug.LogError("Tilemap_Corner_RightDown not found");
        if (cornerDownLeftTilemap == null) Debug.LogError("Tilemap_Corner_DownLeft not found");
        if (cornerLeftUpTilemap == null) Debug.LogError("Tilemap_Corner_LeftUp not found");

        if (invCornerUpRightTilemap == null) Debug.LogError("Tilemap_InvCorner_UpRight not found");
        if (invCornerRightDownTilemap == null) Debug.LogError("Tilemap_InvCorner_RightDown not found");
        if (invCornerDownLeftTilemap == null) Debug.LogError("Tilemap_InvCorner_DownLeft not found");
        if (invCornerLeftUpTilemap == null) Debug.LogError("Tilemap_InvCorner_LeftUp not found");
    }

    void ClearAllTilemaps()
    {
        baseTilemap?.ClearAllTiles();

        edgeUpTilemap?.ClearAllTiles();
        edgeRightTilemap?.ClearAllTiles();
        edgeDownTilemap?.ClearAllTiles();
        edgeLeftTilemap?.ClearAllTiles();

        cornerUpRightTilemap?.ClearAllTiles();
        cornerRightDownTilemap?.ClearAllTiles();
        cornerDownLeftTilemap?.ClearAllTiles();
        cornerLeftUpTilemap?.ClearAllTiles();

        invCornerUpRightTilemap?.ClearAllTiles();
        invCornerRightDownTilemap?.ClearAllTiles();
        invCornerDownLeftTilemap?.ClearAllTiles();
        invCornerLeftUpTilemap?.ClearAllTiles();
    }


    void GenerateMap()
    {
        TextAsset mapData = Resources.Load<TextAsset>(mapFileName);

        if (mapData == null)
        {
            Debug.LogError($"Map file not found: Resources/{mapFileName}.txt");
            return;
        }

        string[] lines = mapData.text.Replace("\r", "").TrimEnd('\n').Split('\n');

        mapWorldHeight = lines.Length;
        mapWorldWidth = 0;

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Length > mapWorldWidth) mapWorldWidth = lines[i].Length;
        }

        mapGrid = new char[mapWorldWidth, mapWorldHeight];

        ClearAllTilemaps();

        for (int y = 0; y < lines.Length; y++)
        {
            string line = lines[y];
            for (int x = 0; x < line.Length; x++)
            {
                char tileChar = line[x];
                mapGrid[x, y] = tileChar;

                if (ClientGameConstants.TILE_MAPPING_MAP.TryGetValue(tileChar, out TileMapping mapping))
                {
                    Vector3Int cellPos = new Vector3Int(x, -y, 0);
                    baseTilemap.SetTile(cellPos, mapping.baseTile);
                    SpawnEdgesAndCorners(tileChar, x, y, lines, cellPos, mapping);
                }
                else
                {
                    Debug.LogWarning($"No tile mapped for symbol '{tileChar}' at ({x}, {y})");
                }
            }
        }
    }

    void SpawnEdgesAndCorners(
        char tileChar,
        int x,
        int y,
        string[] lines,
        Vector3Int pos,
        TileMapping mapping
    )
    {
        bool right = CheckNeighbor(lines, x + 1, y, tileChar);
        bool down = CheckNeighbor(lines, x, y + 1, tileChar);
        bool left = CheckNeighbor(lines, x - 1, y, tileChar);
        bool up = CheckNeighbor(lines, x, y - 1, tileChar);
        bool upRight = CheckNeighbor(lines, x + 1, y - 1, tileChar);
        bool downRight = CheckNeighbor(lines, x + 1, y + 1, tileChar);
        bool downLeft = CheckNeighbor(lines, x - 1, y + 1, tileChar);
        bool upLeft = CheckNeighbor(lines, x - 1, y - 1, tileChar);

        if (mapping.edgeTile != null)
        {
            if (up) PlaceRotatedTile(edgeUpTilemap, pos, mapping.edgeTile, 0f);
            if (right) PlaceRotatedTile(edgeRightTilemap, pos, mapping.edgeTile, -90f);
            if (down) PlaceRotatedTile(edgeDownTilemap, pos, mapping.edgeTile, 180f);
            if (left) PlaceRotatedTile(edgeLeftTilemap, pos, mapping.edgeTile, 90f);
        }

        if (mapping.cornerTile != null)
        {
            if (up && right) PlaceRotatedTile(cornerUpRightTilemap, pos, mapping.cornerTile, -90f);
            if (right && down) PlaceRotatedTile(cornerRightDownTilemap, pos, mapping.cornerTile, 180f);
            if (down && left) PlaceRotatedTile(cornerDownLeftTilemap, pos, mapping.cornerTile, 90f);
            if (left && up) PlaceRotatedTile(cornerLeftUpTilemap, pos, mapping.cornerTile, 0f);
        }

        if (mapping.invertedCornerTile != null)
        {
            if (!up && !right && upRight) PlaceRotatedTile(invCornerUpRightTilemap, pos, mapping.invertedCornerTile, -90f);
            if (!right && !down && downRight) PlaceRotatedTile(invCornerRightDownTilemap, pos, mapping.invertedCornerTile, 180f);
            if (!down && !left && downLeft) PlaceRotatedTile(invCornerDownLeftTilemap, pos, mapping.invertedCornerTile, 90f);
            if (!left && !up && upLeft) PlaceRotatedTile(invCornerLeftUpTilemap, pos, mapping.invertedCornerTile, 0f);
        }
    }

    bool CheckNeighbor(string[] map, int x, int y, char tile)
    {
        if (y < 0 || y >= map.Length)
        {
            return true;
        }
        if (x < 0 || x >= map[y].Length)
        {
            return true;
        }
        return map[y][x] != tile;
    }

    void PlaceRotatedTile(Tilemap tilemap, Vector3Int pos, TileBase tile, float rotationZ)
    {
        tilemap.SetTile(pos, tile);
        tilemap.SetTransformMatrix(pos, Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0, 0, rotationZ), Vector3.one));
    }


    // [Header("Map File")]
    // public static string mapFileName = "Maps/map3";

    // [Header("Tile Settings")]
    // public static float mapWorldWidth;
    // public static float mapWorldHeight;
    // private static char[,] mapGrid;

    // public static char GetTile(int x, int y)
    // {
    //     if (x < 0 || x >= mapWorldWidth || y < 0 || y >= mapWorldHeight)
    //     {
    //         return ' ';
    //     }

    //     return mapGrid[x, y];
    // }

    // void Start()
    // {
    //     GenerateMap();
    // }

    // static bool CheckNeighbor(string[] map, int x, int y, char tile)
    // {
    //     if (y < 0 || y >= map.Length)
    //     {
    //         return true;
    //     }
    //     if (x < 0 || x >= map[y].Length)
    //     {
    //         return true;
    //     }
    //     return map[y][x] != tile;
    // }

    // void SpawnOverlaySprite(Sprite sprite, string name, Vector3 position, float rotationZ, int sortingOrder)
    // {
    //     if (sprite == null) return;

    //     GameObject obj = new GameObject(name);
    //     obj.transform.SetParent(transform);
    //     obj.transform.position = position;
    //     obj.transform.rotation = Quaternion.Euler(0f, 0f, rotationZ);

    //     SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
    //     sr.sprite = sprite;
    //     sr.sortingOrder = sortingOrder;

    //     Vector2 size = sprite.bounds.size;
    //     obj.transform.localScale = new Vector3(ClientGameConstants.TILE_SIZE / size.x, ClientGameConstants.TILE_SIZE / size.y, 1f);
    // }

    // void SpawnEdgesAndCorners(
    //    char tileChar,
    //    int x,
    //    int y,
    //    string[] lines,
    //    Vector3 position,
    //    TileMapping mapping
    // )
    // {
    //     bool right = CheckNeighbor(lines, x + 1, y, tileChar);
    //     bool down = CheckNeighbor(lines, x, y + 1, tileChar);
    //     bool left = CheckNeighbor(lines, x - 1, y, tileChar);
    //     bool up = CheckNeighbor(lines, x, y - 1, tileChar);
    //     bool upRight = CheckNeighbor(lines, x + 1, y - 1, tileChar);
    //     bool downRight = CheckNeighbor(lines, x + 1, y + 1, tileChar);
    //     bool downLeft = CheckNeighbor(lines, x - 1, y + 1, tileChar);
    //     bool upLeft = CheckNeighbor(lines, x - 1, y - 1, tileChar);

    //     // Side edges
    //     Sprite edgeSprite = Resources.Load<Sprite>(mapping.edgeSprite);
    //     if (up) SpawnOverlaySprite(edgeSprite, $"Edge_Up_{x}_{y}", position, 0f, 1);
    //     if (right) SpawnOverlaySprite(edgeSprite, $"Edge_Right_{x}_{y}", position, -90f, 1);
    //     if (down) SpawnOverlaySprite(edgeSprite, $"Edge_Down_{x}_{y}", position, 180f, 1);
    //     if (left) SpawnOverlaySprite(edgeSprite, $"Edge_Left_{x}_{y}", position, 90f, 1);

    //     // Corners
    //     Sprite cornerSprite = Resources.Load<Sprite>(mapping.cornerSprite);
    //     if (up && right) SpawnOverlaySprite(cornerSprite, $"Corner_UpRight_{x}_{y}", position, -90f, 2);
    //     if (right && down) SpawnOverlaySprite(cornerSprite, $"Corner_RightDown_{x}_{y}", position, 180f, 2);
    //     if (down && left) SpawnOverlaySprite(cornerSprite, $"Corner_DownLeft_{x}_{y}", position, 90f, 2);
    //     if (left && up) SpawnOverlaySprite(cornerSprite, $"Corner_LeftUp_{x}_{y}", position, 0f, 2);

    //     // Inverted corners
    //     Sprite invertedCornerSprite = Resources.Load<Sprite>(mapping.invertedCornerSprite);
    //     if (!up && !right && upRight) SpawnOverlaySprite(invertedCornerSprite, $"InvertedCorner_UpRight_{x}_{y}", position, -90f, 3);
    //     if (!right && !down && downRight) SpawnOverlaySprite(invertedCornerSprite, $"InvertedCorner_RightDown_{x}_{y}", position, 180f, 3);
    //     if (!down && !left && downLeft) SpawnOverlaySprite(invertedCornerSprite, $"InvertedCorner_DownLeft_{x}_{y}", position, 90f, 3);
    //     if (!left && !up && upLeft) SpawnOverlaySprite(invertedCornerSprite, $"InvertedCorner_LeftUp_{x}_{y}", position, 0f, 3);
    // }

    // void GenerateMap()
    // {
    //     TextAsset mapData = Resources.Load<TextAsset>(mapFileName);

    //     if (mapData == null)
    //     {
    //         Debug.LogError($"Map file not found: Resources/{mapFileName}.txt");
    //         return;
    //     }

    //     string[] lines = mapData.text.Replace("\r", "").TrimEnd('\n').Split('\n');

    //     mapWorldHeight = lines.Length;

    //     for (int i = 0; i < lines.Length; i++)
    //     {
    //         if (lines[i].Length > mapWorldWidth)
    //         {
    //             mapWorldWidth = lines[i].Length;
    //         }
    //     }

    //     mapGrid = new char[(int)mapWorldWidth, (int)mapWorldHeight];

    //     for (int y = 0; y < lines.Length; y++)
    //     {
    //         string line = lines[y];

    //         for (int x = 0; x < line.Length; x++)
    //         {
    //             char tileChar = line[x];
    //             mapGrid[x, y] = tileChar;

    //             if (ClientGameConstants.TILE_MAPPING_MAP.TryGetValue(tileChar, out TileMapping mapping))
    //             {
    //                 Sprite sprite = Resources.Load<Sprite>(mapping.sprite);
    //                 Vector3 position = new Vector3(x * ClientGameConstants.TILE_SIZE, -y * ClientGameConstants.TILE_SIZE, 0);
    //                 GameObject tile = new GameObject($"Tile_{tileChar}_{x}_{y}");
    //                 tile.transform.SetParent(transform);
    //                 tile.transform.position = new Vector3(x * ClientGameConstants.TILE_SIZE, -y * ClientGameConstants.TILE_SIZE, 0f);

    //                 SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
    //                 sr.sprite = sprite;

    //                 Vector2 size = sr.sprite.bounds.size;
    //                 tile.transform.localScale = new Vector3(ClientGameConstants.TILE_SIZE / size.x, ClientGameConstants.TILE_SIZE / size.y, ClientGameConstants.TILE_SIZE);
    //                 SpawnEdgesAndCorners(tileChar, x, y, lines, position, mapping);
    //             }
    //             else
    //             {
    //                 Debug.LogWarning($"No prefab mapped for symbol '{tileChar}' at ({x}, {y})");
    //             }
    //         }
    //     }
    // }
}

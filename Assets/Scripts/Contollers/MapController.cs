using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using TheConquerors.Client.Game.Entity;
using TheConquerors.Client.Game.Enum;
using TheConquerors.Client.Data;

public class MapController : MonoBehaviour
{
    [Header("Map File")]
    public static string mapFileName;

    private static GameObject grid;
    private static Tilemap baseTilemap;

    private static Tilemap edgeUpTilemap;
    private static Tilemap edgeRightTilemap;
    private static Tilemap edgeDownTilemap;
    private static Tilemap edgeLeftTilemap;

    private static Tilemap cornerUpRightTilemap;
    private static Tilemap cornerRightDownTilemap;
    private static Tilemap cornerDownLeftTilemap;
    private static Tilemap cornerLeftUpTilemap;

    private static Tilemap invCornerUpRightTilemap;
    private static Tilemap invCornerRightDownTilemap;
    private static Tilemap invCornerDownLeftTilemap;
    private static Tilemap invCornerLeftUpTilemap;

    private static Tilemap resourceTilemap;

    [Header("Tile Settings")]
    public static int mapWorldWidth;
    public static int mapWorldHeight;
    public static TileData[,] mapGrid;

    public void Initialize(uint mapId)
    {
        mapFileName = GameData.mapDataMap[mapId].fileName;

        GameObject gridPrefab = Resources.Load<GameObject>("Prefabs/MapLoading/Grid");

        if (gridPrefab == null)
        {
            Debug.LogError("Could not load Grid prefab from Resources/Prefabs/MapLoading/Grid");
            return;
        }

        grid = Instantiate(gridPrefab, Vector3.zero, Quaternion.identity);
        grid.GetComponent<Grid>().cellSize = new Vector3(ClientGameConstants.TILE_SIZE, ClientGameConstants.TILE_SIZE, 1f);
        grid.transform.position = new Vector3(-0.5f * ClientGameConstants.TILE_SIZE, -0.5f * ClientGameConstants.TILE_SIZE, 0);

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

        resourceTilemap = grid.transform.Find("Tilemap_Resource")?.GetComponent<Tilemap>();

        ValidateTilemaps();
        GenerateMap();
        CreateMapBounds();
    }

    private void OnDestroy()
    {
        ResetState();
    }

    public static void ResetState()
    {
        mapFileName = null;
        mapWorldWidth = 0;
        mapWorldHeight = 0;
        mapGrid = null;

        grid = null;
        baseTilemap = null;

        edgeUpTilemap = null;
        edgeRightTilemap = null;
        edgeDownTilemap = null;
        edgeLeftTilemap = null;

        cornerUpRightTilemap = null;
        cornerRightDownTilemap = null;
        cornerDownLeftTilemap = null;
        cornerLeftUpTilemap = null;

        invCornerUpRightTilemap = null;
        invCornerRightDownTilemap = null;
        invCornerDownLeftTilemap = null;
        invCornerLeftUpTilemap = null;

        resourceTilemap = null;
    }

    public static TileData GetTileData(int x, int y)
    {
        if (x < 0 || x >= mapWorldWidth || y < 0 || y >= mapWorldHeight) return null;
        return mapGrid[x, y];
    }

    static void ValidateTilemaps()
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

        if (resourceTilemap == null) Debug.LogError("Tilemap_Resource not found");

    }

    static void ClearAllTilemaps()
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

        resourceTilemap?.ClearAllTiles();
    }


    static void GenerateMap()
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

        mapGrid = new TileData[mapWorldWidth, mapWorldHeight];

        ClearAllTilemaps();

        for (int y = 0; y < lines.Length; y++)
        {
            string line = lines[y];
            for (int x = 0; x < line.Length; x++)
            {
                char tileChar = line[x];
                mapGrid[x, y] = new TileData(tileChar);

                if (ClientGameConstants.TILE_MAPPING_MAP.TryGetValue(tileChar, out TileMapping mapping))
                {
                    Vector3Int cellPos = new Vector3Int(x, -y, 0);

                    if (mapping.baseTile != null) baseTilemap.SetTile(cellPos, mapping.baseTile);
                    if (!mapping.useResourceOverlay) SpawnEdgesAndCorners(tileChar, x, y, lines, cellPos, mapping);
                    if (mapping.useResourceOverlay && mapping.overlayTile != null) resourceTilemap.SetTile(cellPos, mapping.overlayTile);
                }
                else
                {
                    Debug.LogWarning($"No tile mapped for symbol '{tileChar}' at ({x}, {y})");
                }
            }
        }
    }

    static void SpawnEdgesAndCorners(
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

    static char GetEdgeComparisonTile(char tile)
    {
        switch (tile)
        {
            case 'C':
                return 'G'; // cave sits on grass
            default:
                return tile;
        }
    }

    static bool CheckNeighbor(string[] map, int x, int y, char tile)
    {
        if (DebugConstants.IS_SHOW_GRID) return true;

        if (y < 0 || y >= map.Length)
        {
            return true;
        }
        if (x < 0 || x >= map[y].Length)
        {
            return true;
        }

        char currentBase = GetEdgeComparisonTile(tile);
        char neighborBase = GetEdgeComparisonTile(map[y][x]);
        return neighborBase != currentBase;
    }

    static void PlaceRotatedTile(Tilemap tilemap, Vector3Int pos, TileBase tile, float rotationZ)
    {
        tilemap.SetTile(pos, tile);
        tilemap.SetTransformMatrix(pos, Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0, 0, rotationZ), Vector3.one));
    }

    static void CreateMapBounds()
    {
        float tileSize = ClientGameConstants.TILE_SIZE;
        float halfTile = tileSize * 0.5f;
        float thickness = tileSize;

        float leftEdge = -halfTile;
        float rightEdge = ((mapWorldWidth - 1) * tileSize) + halfTile;
        float topEdge = halfTile;
        float bottomEdge = -((mapWorldHeight - 1) * tileSize) - halfTile;

        GameObject boundsRoot = new GameObject("MapBounds");

        CreateBoundaryCollider(
            boundsRoot.transform,
            "TopBoundary",
            new Vector2((leftEdge + rightEdge) * 0.5f, topEdge + thickness * 0.5f),
            new Vector2((rightEdge - leftEdge) + thickness * 2f, thickness)
        );

        CreateBoundaryCollider(
            boundsRoot.transform,
            "BottomBoundary",
            new Vector2((leftEdge + rightEdge) * 0.5f, bottomEdge - thickness * 0.5f),
            new Vector2((rightEdge - leftEdge) + thickness * 2f, thickness)
        );

        CreateBoundaryCollider(
            boundsRoot.transform,
            "LeftBoundary",
            new Vector2(leftEdge - thickness * 0.5f, (topEdge + bottomEdge) * 0.5f),
            new Vector2(thickness, (topEdge - bottomEdge) + thickness * 2f)
        );

        CreateBoundaryCollider(
            boundsRoot.transform,
            "RightBoundary",
            new Vector2(rightEdge + thickness * 0.5f, (topEdge + bottomEdge) * 0.5f),
            new Vector2(thickness, (topEdge - bottomEdge) + thickness * 2f)
        );
    }

    static void CreateBoundaryCollider(Transform parent, string name, Vector2 position, Vector2 size)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent);
        obj.transform.position = position;

        BoxCollider2D box = obj.AddComponent<BoxCollider2D>();
        box.size = size;
    }

    public static void ClearBuildingOccupancy()
    {
        if (mapGrid == null)
            return;

        for (int x = 0; x < mapWorldWidth; x++)
        {
            for (int y = 0; y < mapWorldHeight; y++)
            {
                TileData tile = mapGrid[x, y];
                if (tile != null) tile.blockedByBuilding = false;
            }
        }
    }

    public static void SetTileBlack(int x, int y)
    {
        Vector3Int cellPos = new Vector3Int(x, -y, 0);
        if (ClientGameConstants.TILE_MAPPING_MAP.TryGetValue('.', out TileMapping mapping))
        {
            baseTilemap.SetTile(cellPos, mapping.baseTile);
        }
    }
}

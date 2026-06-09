using System.Collections.Generic;
using UnityEngine;

public class MapController : MonoBehaviour
{
    [Header("Map File")]
    public static string mapFileName = "Maps/map3";

    [Header("Tile Settings")]
    public static float MapWorldWidth;
    public static float MapWorldHeight;
    private static char[,] mapGrid;

    public static char GetTile(int x, int y)
    {
        if (x < 0 || x >= MapWorldWidth || y < 0 || y >= MapWorldHeight)
        {
            return ' ';
        }

        return mapGrid[x, y];
    }

    void Start()
    {
        GenerateMap();
    }

    static bool CheckNeighbor(string[] map, int x, int y, char tile)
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

    void SpawnOverlaySprite(Sprite sprite, string name, Vector3 position, float rotationZ, int sortingOrder)
    {
        if (sprite == null) return;

        GameObject obj = new GameObject(name);
        obj.transform.SetParent(transform);
        obj.transform.position = position;
        obj.transform.rotation = Quaternion.Euler(0f, 0f, rotationZ);

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = sortingOrder;

        Vector2 size = sprite.bounds.size;
        obj.transform.localScale = new Vector3(ClientGameConstants.TILE_SIZE / size.x, ClientGameConstants.TILE_SIZE / size.y, 1f);
    }

    void SpawnEdgesAndCorners(
       char tileChar,
       int x,
       int y,
       string[] lines,
       Vector3 position,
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

        // Side edges
        Sprite edgeSprite = Resources.Load<Sprite>(mapping.edgeSprite);
        if (up) SpawnOverlaySprite(edgeSprite, $"Edge_Up_{x}_{y}", position, 0f, 1);
        if (right) SpawnOverlaySprite(edgeSprite, $"Edge_Right_{x}_{y}", position, -90f, 1);
        if (down) SpawnOverlaySprite(edgeSprite, $"Edge_Down_{x}_{y}", position, 180f, 1);
        if (left) SpawnOverlaySprite(edgeSprite, $"Edge_Left_{x}_{y}", position, 90f, 1);

        // Corners
        Sprite cornerSprite = Resources.Load<Sprite>(mapping.cornerSprite);
        if (up && right) SpawnOverlaySprite(cornerSprite, $"Corner_UpRight_{x}_{y}", position, -90f, 2);
        if (right && down) SpawnOverlaySprite(cornerSprite, $"Corner_RightDown_{x}_{y}", position, 180f, 2);
        if (down && left) SpawnOverlaySprite(cornerSprite, $"Corner_DownLeft_{x}_{y}", position, 90f, 2);
        if (left && up) SpawnOverlaySprite(cornerSprite, $"Corner_LeftUp_{x}_{y}", position, 0f, 2);

        // Inverted corners
        Sprite invertedCornerSprite = Resources.Load<Sprite>(mapping.invertedCornerSprite);
        if (!up && !right && upRight) SpawnOverlaySprite(invertedCornerSprite, $"InvertedCorner_UpRight_{x}_{y}", position, -90f, 3);
        if (!right && !down && downRight) SpawnOverlaySprite(invertedCornerSprite, $"InvertedCorner_RightDown_{x}_{y}", position, 180f, 3);
        if (!down && !left && downLeft) SpawnOverlaySprite(invertedCornerSprite, $"InvertedCorner_DownLeft_{x}_{y}", position, 90f, 3);
        if (!left && !up && upLeft) SpawnOverlaySprite(invertedCornerSprite, $"InvertedCorner_LeftUp_{x}_{y}", position, 0f, 3);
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

        MapWorldHeight = lines.Length;

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Length > MapWorldWidth)
            {
                MapWorldWidth = lines[i].Length;
            }
        }

        mapGrid = new char[(int)MapWorldWidth, (int)MapWorldHeight];

        for (int y = 0; y < lines.Length; y++)
        {
            string line = lines[y];

            for (int x = 0; x < line.Length; x++)
            {
                char tileChar = line[x];
                mapGrid[x, y] = tileChar;

                if (ClientGameConstants.TILE_MAPPING_MAP.TryGetValue(tileChar, out TileMapping mapping))
                {
                    Sprite sprite = Resources.Load<Sprite>(mapping.sprite);
                    Vector3 position = new Vector3(x * ClientGameConstants.TILE_SIZE, -y * ClientGameConstants.TILE_SIZE, 0);
                    GameObject tile = new GameObject($"Tile_{tileChar}_{x}_{y}");
                    tile.transform.SetParent(transform);
                    tile.transform.position = new Vector3(x * ClientGameConstants.TILE_SIZE, -y * ClientGameConstants.TILE_SIZE, 0f);

                    SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
                    sr.sprite = sprite;

                    Vector2 size = sr.sprite.bounds.size;
                    tile.transform.localScale = new Vector3(ClientGameConstants.TILE_SIZE / size.x, ClientGameConstants.TILE_SIZE / size.y, ClientGameConstants.TILE_SIZE);
                    SpawnEdgesAndCorners(tileChar, x, y, lines, position, mapping);
                }
                else
                {
                    Debug.LogWarning($"No prefab mapped for symbol '{tileChar}' at ({x}, {y})");
                }
            }
        }
    }
}

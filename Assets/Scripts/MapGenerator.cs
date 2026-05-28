using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    [System.Serializable]
    public class TileMapping
    {
        public char symbol;
        public Sprite sprite;
        public Sprite edgeSprite;
        public Sprite cornerSprite;
        public Sprite invertedCornerSprite;
    }

    [Header("Map File")]
    public string mapFileName = "Maps/map1";

    [Header("Tile Settings")]
    public float tileSize = 1f;

    public List<TileMapping> tileMappings;
    private Dictionary<char, TileMapping> tileMappingDict;
    public float MapWorldWidth;
    public float MapWorldHeight;
    private char[,] mapGrid;

    public char GetTile(int x, int y)
    {
        if (x < 0 || x >= MapWorldWidth || y < 0 || y >= MapWorldHeight)
        {
            return ' ';
        }

        return mapGrid[x, y];
    }

    void Start()
    {
        BuildDictionary();
        GenerateMap();
    }

    void BuildDictionary()
    {
        tileMappingDict = new Dictionary<char, TileMapping>();

        foreach (var mapping in tileMappings)
        {
            if (!tileMappingDict.ContainsKey(mapping.symbol))
            {
                tileMappingDict.Add(mapping.symbol, mapping);
            }
            else
            {
                Debug.LogWarning($"Duplicate tile mapping for symbol: {mapping.symbol}");
            }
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
        obj.transform.localScale = new Vector3(tileSize / size.x, tileSize / size.y, 1f);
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
        if (up) SpawnOverlaySprite(mapping.edgeSprite, $"Edge_Up_{x}_{y}", position, 0f, 1);
        if (right) SpawnOverlaySprite(mapping.edgeSprite, $"Edge_Right_{x}_{y}", position, -90f, 1);
        if (down) SpawnOverlaySprite(mapping.edgeSprite, $"Edge_Down_{x}_{y}", position, 180f, 1);
        if (left) SpawnOverlaySprite(mapping.edgeSprite, $"Edge_Left_{x}_{y}", position, 90f, 1);

        // Corners
        if (up && right) SpawnOverlaySprite(mapping.cornerSprite, $"Corner_UpRight_{x}_{y}", position, -90f, 2);
        if (right && down) SpawnOverlaySprite(mapping.cornerSprite, $"Corner_RightDown_{x}_{y}", position, 180f, 2);
        if (down && left) SpawnOverlaySprite(mapping.cornerSprite, $"Corner_DownLeft_{x}_{y}", position, 90f, 2);
        if (left && up) SpawnOverlaySprite(mapping.cornerSprite, $"Corner_LeftUp_{x}_{y}", position, 0f, 2);

        // Inverted corners
        if (!up && !right && upRight) SpawnOverlaySprite(mapping.invertedCornerSprite, $"InvertedCorner_UpRight_{x}_{y}", position, -90f, 3);
        if (!right && !down && downRight) SpawnOverlaySprite(mapping.invertedCornerSprite, $"InvertedCorner_RightDown_{x}_{y}", position, 180f, 3);
        if (!down && !left && downLeft) SpawnOverlaySprite(mapping.invertedCornerSprite, $"InvertedCorner_DownLeft_{x}_{y}", position, 90f, 3);
        if (!left && !up && upLeft) SpawnOverlaySprite(mapping.invertedCornerSprite, $"InvertedCorner_LeftUp_{x}_{y}", position, 0f, 3);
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

                if (tileMappingDict.TryGetValue(tileChar, out TileMapping mapping))
                {
                    Sprite sprite = mapping.sprite;
                    Vector3 position = new Vector3(x * tileSize, -y * tileSize, 0);
                    GameObject tile = new GameObject($"Tile_{tileChar}_{x}_{y}");
                    tile.transform.SetParent(transform);
                    tile.transform.position = new Vector3(x * tileSize, -y * tileSize, 0f);

                    SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
                    sr.sprite = sprite;

                    Vector2 size = sr.sprite.bounds.size;
                    tile.transform.localScale = new Vector3(tileSize / size.x, tileSize / size.y, tileSize);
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

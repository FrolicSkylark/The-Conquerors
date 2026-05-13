using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour {
    [System.Serializable]
    public class TileMapping {
        public char symbol;
        public Sprite sprite;
    }

    [Header("Map File")]
    // Resources/Maps/map1.txt
    public string mapFileName = "Maps/map1"; 

    [Header("Tile Settings")]
    public float tileSize = 1f;
    public List<TileMapping> tileMappings;

    private Dictionary<char, Sprite> tilePrefabDict;

    void Start() {
        BuildDictionary();
        GenerateMap();
    }

    void BuildDictionary() {
        tilePrefabDict = new Dictionary<char, Sprite>();

        foreach (var mapping in tileMappings) {
            if (!tilePrefabDict.ContainsKey(mapping.symbol)) {
                tilePrefabDict.Add(mapping.symbol, mapping.sprite);
            } else {
                Debug.LogWarning($"Duplicate tile mapping for symbol: {mapping.symbol}");
            }
        }
    }

    void GenerateMap() {
        TextAsset mapData = Resources.Load<TextAsset>(mapFileName);

        if (mapData == null) {
            Debug.LogError($"Map file not found: Resources/{mapFileName}.txt");
            return;
        }

        string[] lines = mapData.text.Replace("\r", "").Split('\n');

        int height = lines.Length;
        int width = 0;

        foreach (string line in lines) {
            if (line.Length > width) {
                width = line.Length;
            }
        }

        Debug.Log($"Generating map: Width={width}, Height={height}");

        for (int y = 0; y < height; y++) {
            string line = lines[y];

            for (int x = 0; x < line.Length; x++) {
                char tileChar = line[x];

                if (tilePrefabDict.TryGetValue(tileChar, out Sprite sprite)) {
                    Vector3 position = new Vector3(x * tileSize, -y * tileSize, 0);
                    GameObject tile = new GameObject($"Tile_{tileChar}_{x}_{y}");
                    tile.transform.SetParent(transform);
                    tile.transform.position = new Vector3(x * tileSize, -y * tileSize, 0f);

                    SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
                    sr.sprite = sprite;
                    
                    Vector2 size = sr.sprite.bounds.size;
                    tile.transform.localScale = new Vector3(1f / size.x, 1f / size.y, 1f);
                } else {
                    Debug.LogWarning($"No prefab mapped for symbol '{tileChar}' at ({x}, {y})");
                }
            }
        }
    }
}

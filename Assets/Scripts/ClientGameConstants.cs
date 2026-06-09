using UnityEngine;
//using System.Collections;
using System.Collections.Generic;
using System;

public class ClientGameConstants
{
    public static readonly List<char> INVALID_TILES = new List<char> { '.', 'W' };
    public static readonly int TILE_SIZE = 2;

    public static readonly float SPAWN_RADIUS = TILE_SIZE * 0.5f;

    public static readonly Dictionary<char, TileMapping> TILE_MAPPING_MAP = new Dictionary<char, TileMapping>
    {
        { '.', new TileMapping()
            {
                symbol = '.',
                sprite = "Sprites/Tiles/BlackTile",
                edgeSprite = "Sprites/Tiles/BlackTile",
                cornerSprite = "Sprites/Tiles/BlackTile",
                invertedCornerSprite = "Sprites/Tiles/BlackTile"
            }
        },
        { 'G', new TileMapping()
            {
                symbol = 'G',
                sprite = "Sprites/Tiles/Grass/GrassTile",
                edgeSprite = "Sprites/Tiles/Grass/GrassSideTile",
                cornerSprite = "Sprites/Tiles/Grass/GrassCornerTile",
                invertedCornerSprite = "Sprites/Tiles/Grass/GrassInvertedCornerTile"
            }
        },
        { 'S', new TileMapping()
            {
                symbol = 'S',
                sprite = "Sprites/Tiles/Sand/SandTile",
                edgeSprite = "Sprites/Tiles/Sand/SandSideTile",
                cornerSprite = "Sprites/Tiles/Sand/SandCornerTile",
                invertedCornerSprite = "Sprites/Tiles/Sand/SandInvertedCornerTile"
            }
        },
        { 'W', new TileMapping()
            {
                symbol = 'W',
                sprite = "Sprites/Tiles/Sea/SeaTile",
                edgeSprite = "Sprites/Tiles/Sea/SeaSideTile",
                cornerSprite = "Sprites/Tiles/Sea/SeaCornerTile",
                invertedCornerSprite = "Sprites/Tiles/Sea/SeaInvertedCornerTile"
            }
        }
    };

}
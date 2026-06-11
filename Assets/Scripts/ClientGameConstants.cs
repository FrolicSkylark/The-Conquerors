using UnityEngine;
//using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.Tilemaps;


public class ClientGameConstants
{
    public static readonly int TILE_SIZE = 2;

    public static readonly float SPAWN_RADIUS = TILE_SIZE * 0.5f;

    public static readonly Dictionary<char, TileMapping> TILE_MAPPING_MAP = new()
    {
        { 'G', new TileMapping {
                baseTile = Resources.Load<TileBase>("Tiles/Grass/GrassTile"),
                edgeTile = Resources.Load<TileBase>("Tiles/Grass/GrassSideTile"),
                cornerTile = Resources.Load<TileBase>("Tiles/Grass/GrassCornerTile"),
                invertedCornerTile = Resources.Load<TileBase>("Tiles/Grass/GrassInvertedCornerTile")
            }
        },
        { 'S', new TileMapping {
                baseTile = Resources.Load<TileBase>("Tiles/Sand/SandTile"),
                edgeTile = Resources.Load<TileBase>("Tiles/Sand/SandSideTile"),
                cornerTile = Resources.Load<TileBase>("Tiles/Sand/SandCornerTile"),
                invertedCornerTile = Resources.Load<TileBase>("Tiles/Sand/SandInvertedCornerTile")
            }
        },
        { 'W', new TileMapping {
                baseTile = Resources.Load<TileBase>("Tiles/Sea/SeaTile"),
                edgeTile = Resources.Load<TileBase>("Tiles/Sea/SeaSideTile"),
                cornerTile = Resources.Load<TileBase>("Tiles/Sea/SeaCornerTile"),
                invertedCornerTile = Resources.Load<TileBase>("Tiles/Sea/SeaInvertedCornerTile")
            }
        },
        { '.', new TileMapping {
                baseTile = Resources.Load<TileBase>("Tiles/FullTransparentTile"),
                edgeTile = Resources.Load<TileBase>("Tiles/FullTransparentTile"),
                cornerTile = Resources.Load<TileBase>("Tiles/FullTransparentTile"),
                invertedCornerTile = Resources.Load<TileBase>("Tiles/FullTransparentTile")
            }
        },
    };


    // public static readonly Dictionary<char, TileMapping> TILE_MAPPING_MAP = new Dictionary<char, TileMapping>
    // {
    //     { '.', new TileMapping()
    //         {
    //             symbol = '.',
    //             sprite = "Sprites/Tiles/FullTransparentTile",
    //             edgeSprite = "Sprites/Tiles/FullTransparentTile",
    //             cornerSprite = "Sprites/Tiles/FullTransparentTile",
    //             invertedCornerSprite = "Sprites/Tiles/FullTransparentTile"
    //         }
    //     },
    //     { 'G', new TileMapping()
    //         {
    //             symbol = 'G',
    //             sprite = "Sprites/Tiles/Grass/GrassTile",
    //             edgeSprite = "Sprites/Tiles/Grass/GrassSideTile",
    //             cornerSprite = "Sprites/Tiles/Grass/GrassCornerTile",
    //             invertedCornerSprite = "Sprites/Tiles/Grass/GrassInvertedCornerTile"
    //         }
    //     },
    //     { 'S', new TileMapping()
    //         {
    //             symbol = 'S',
    //             sprite = "Sprites/Tiles/Sand/SandTile",
    //             edgeSprite = "Sprites/Tiles/Sand/SandSideTile",
    //             cornerSprite = "Sprites/Tiles/Sand/SandCornerTile",
    //             invertedCornerSprite = "Sprites/Tiles/Sand/SandInvertedCornerTile"
    //         }
    //     },
    //     { 'W', new TileMapping()
    //         {
    //             symbol = 'W',
    //             sprite = "Sprites/Tiles/Sea/SeaTile",
    //             edgeSprite = "Sprites/Tiles/Sea/SeaSideTile",
    //             cornerSprite = "Sprites/Tiles/Sea/SeaCornerTile",
    //             invertedCornerSprite = "Sprites/Tiles/Sea/SeaInvertedCornerTile"
    //         }
    //     }
    // };
}
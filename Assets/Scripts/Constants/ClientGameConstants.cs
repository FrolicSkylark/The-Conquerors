using UnityEngine;
using System.Collections.Generic;
using TheConquerors.Shared.Network;
using UnityEngine.Tilemaps;


public class ClientGameConstants
{
    public static readonly uint MAP_ID = 101;
    public static readonly uint AI_ID = 1;
    public static readonly GameModeType GAME_MODE_TYPE = GameModeType.OneVOne;

    public static readonly float PAN_SPEED = 15f;
    public static readonly float FAST_PAN = 30f;
    public static readonly float ZOOM_SPEED = 200f;
    public static readonly float MIN_ZOOM = 2f;
    public static readonly float MAX_ZOOM = 10f;

    public static readonly int TILE_SIZE = 1;

    public static readonly int ENTITY_BITWISE_SHIFT_CONSTANT = 21;

    public static readonly ulong PING_TIME_OUT_MS = 5000;

    public static readonly HashSet<PacketOpCodes> LOOP_PACKET_SET = new()
    {
        PacketOpCodes.PingReq,
        PacketOpCodes.PingRsp,
        PacketOpCodes.SceneEntityMoveNotify,
        PacketOpCodes.AIEntityStateReportNotify,
        PacketOpCodes.CombatInvocationNotify,
        PacketOpCodes.PlayerDataNotify,
        PacketOpCodes.FightPropUpdateNotify
    };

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
        { 'C', new TileMapping {
                baseTile = Resources.Load<TileBase>("Tiles/Grass/GrassTile"),
                edgeTile = Resources.Load<TileBase>("Tiles/Grass/GrassSideTile"),
                cornerTile = Resources.Load<TileBase>("Tiles/Grass/GrassCornerTile"),
                invertedCornerTile = Resources.Load<TileBase>("Tiles/Grass/GrassInvertedCornerTile"),
                overlayTile = Resources.Load<TileBase>("Tiles/Resource/ResourceCave"),
                useResourceOverlay = true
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
}
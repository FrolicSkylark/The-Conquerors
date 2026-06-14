using System.Collections.Generic;
using LiteNetLib;
using TheConquerors.Client.Game.Entity;
using TheConquerors.Client.Game.Enum;
using TheConquerors.Client.Game.Player;
using TheConquerors.Shared.Network;
using UnityEngine;

namespace TheConquerors.Client.Game.World
{
    public class GameWorld : MonoBehaviour
    {
        public static uint worldId;
        public static int nextEntityId = 0;
        public static Camera mainCamera;
        public static readonly Dictionary<uint, PlayerData> players = new();
        public static readonly Dictionary<int, BaseEntity> entities = new();

        private void Awake()
        {
            if (mainCamera == null) mainCamera = Camera.main;
        }

        public BaseEntity getEntityById(int id)
        {
            return entities.TryGetValue(id, out BaseEntity entity) ? entity : null;
        }

        public static int getNextEntityId(Enum.EntityType type)
        {
            return ((int)type << ClientGameConstants.ENTITY_BITWISE_SHIFT_CONSTANT) + ++nextEntityId;
        }

        public static void addEntity(BaseEntity entity)
        {
            // [S] Sync to other clients
            entities[entity.entityID] = entity;
        }

        // public RetCode placeBuilding(Position2D pos)
        // {
        //     // TODO: Implement placement snap and checking the terrain
        //     return RetCode.SUCCESS;
        // }

        public List<SceneEntityInfo> getInitialEntities()
        {
            return new();
            // var troop = new SceneEntityInfo {
            //     EntityId = 1,
            //     ControllerId = 0,
            //     TeamId = 1,
            //     EntityType = EntityType.Troop,
            //     Pos = new Vector2 { X = 2, Y = 2 },
            //     TerrainType = TerrainType.Land,
            //     Troop = new SceneTroopInfo {
            //         TroopId = 1001
            //     }
            // };

            // troop.FightPropMap.Add((int)FightPropType.MaxHp, 100);
            // troop.FightPropMap.Add((int)FightPropType.CurHp, 100);
            // troop.FightPropMap.Add((int)FightPropType.Attack, 10);

            // var building = new SceneEntityInfo
            // {
            //     EntityId = 2,
            //     ControllerId = 0,
            //     TeamId = 1,
            //     EntityType = EntityType.Building,
            //     Pos = new Vector2 { X = 5, Y = 3 },
            //     TerrainType = TerrainType.Land,
            //     Building = new SceneBuildingInfo
            //     {
            //         BuildingId = 2001
            //     }
            // };

            // building.FightPropMap.Add((int)FightPropType.MaxHp, 500);
            // building.FightPropMap.Add((int)FightPropType.CurHp, 500);

            //return new List<SceneEntityInfo> { troop, building };
        }
    }
}
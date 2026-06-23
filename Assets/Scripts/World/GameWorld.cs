using System.Collections.Generic;
using LiteNetLib;
using TheConquerors.Client.Game.Entity;
using TheConquerors.Client.Game.Enum;
using TheConquerors.Client.Network;
using TheConquerors.Shared.Network;
using UnityEngine;

namespace TheConquerors.Client.Game.World
{
    public class GameWorld : MonoBehaviour
    {
        public static uint worldId;
        public static uint mapId;
        public static Camera mainCamera;
        public static MapController mapController;
        public static readonly Dictionary<uint, WorldPlayer> players = new();
        public static readonly Dictionary<uint, BaseEntity> entities = new();

        private void Awake()
        {

            if (mainCamera == null)
                mainCamera = Camera.main;

            var session = GameClientManager.client.session;
            worldId = session.worldId;
            mapId = session.mapId;

            mapController = GetComponent<MapController>();
            mapController.Initialize(mapId);
        }

        private void OnDestroy()
        {
            worldId = 0;
            mainCamera = null;
            mapController = null;
            players.Clear();
            entities.Clear();
        }

        public static BaseEntity getEntityById(uint entityId)
        {
            return entities.TryGetValue(entityId, out BaseEntity entity) ? entity : null;
        }

        public static void addEntity(BaseEntity entity)
        {
            entities[entity.entityID] = entity;
        }

        public static void addPlayer(WorldPlayer player)
        {
            players[player.controllerId] = player;
        }

        public static void removePlayer(uint controllerId)
        {
            players.Remove(controllerId);
        }


        public static BaseEntity createEntity(SceneEntityInfo info)
        {
            // If entity already exists, destory the old one and create anew
            if (getEntityById(info.EntityId) != null)
            {
                BaseEntity oldEntity = getEntityById(info.EntityId);
                oldEntity.onDestroy();
            }

            // Create the new entity
            switch (info.EntityType)
            {
                case Shared.Network.EntityType.Building:
                    return Building.FromSceneEntityInfo(info);
                case Shared.Network.EntityType.Troop:
                    return Troop.FromSceneEntityInfo(info);
                case Shared.Network.EntityType.Area:
                    return Area.FromSceneEntityInfo(info);
                case Shared.Network.EntityType.Projectile:
                    return Projectile.FromSceneEntityInfo(info);
                default:
                    return null;
            }
        }
    }
}
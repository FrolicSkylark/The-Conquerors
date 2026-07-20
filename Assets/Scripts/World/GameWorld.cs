using System.Collections.Generic;
using System.Threading.Tasks;
using TheConquerors.Client.Game.Entity;
using TheConquerors.Shared.Network;
using UnityEngine;
using UnityEngine.SceneManagement;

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
        public static uint nextEntityId = 0;

        private void Awake()
        {
            if (mainCamera == null) mainCamera = Camera.main;

            var session = GameClientManager.client.session;
            worldId = session.worldId;
            mapId = session.mapId;

            mapController = GetComponent<MapController>();
            mapController.Initialize(mapId);
        }

        public static async Task<bool> LoadWorldSceneAsync()
        {
            AsyncOperation op = SceneManager.LoadSceneAsync("World");
            Task timeout = Task.Delay(5000);

            while (!op.isDone)
            {
                if (timeout.IsCompleted) return false;
                await Task.Yield();
            }
            return true;
        }

        private void OnDestroy()
        {
            worldId = 0;
            mainCamera = null;
            mapController = null;
            players.Clear();
            entities.Clear();
        }

        public static uint getNextEntityId(EntityType type)
        {
            return (uint)(((int)type << ClientGameConstants.ENTITY_BITWISE_SHIFT_CONSTANT) + ++nextEntityId);
        }

        public static BaseEntity getEntityById(uint entityId)
        {
            return entities.TryGetValue(entityId, out BaseEntity entity) ? entity : null;
        }

        public static void addEntity(BaseEntity entity)
        {
            entities[entity.entityID] = entity;
        }

        public static void removeEntity(uint entityId)
        {
            if (!entities.TryGetValue(entityId, out BaseEntity entity) || entity == null) return;

            entities.Remove(entityId);
            entity.onDestroy();
        }

        public static void addPlayer(WorldPlayer player)
        {
            players[player.controllerId] = player;
        }

        public static void removePlayer(uint controllerId)
        {
            players.Remove(controllerId);
        }

        public static void OnTick()
        {
            GameClientManager.client.SendPacket(new Shared.Network.PingReq());
            ReportHostedAIPositions();
        }

        public static void ReportHostedAIPositions()
        {
            var session = GameClientManager.client?.session;
            if (session?.player == null) return;

            uint aiControllerId = session.player.aiControllerId;
            if (aiControllerId == 0) return;

            AIEntityStateReportNotify notify = new AIEntityStateReportNotify
            {
                AiControllerId = aiControllerId
            };

            foreach (BaseEntity entity in entities.Values)
            {
                if (entity == null) continue;
                if (entity.controllerID != aiControllerId) continue;
                if (entity is not Troop) continue;

                notify.EntityPositionMap[entity.entityID] = Position2D.FromUnityVector(entity.transform.position).ToProtoVector();
            }

            if (notify.EntityPositionMap.Count > 0)
            {
                GameClientManager.client.SendPacket(notify);
            }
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
                case EntityType.Building:
                    return Building.FromSceneEntityInfo(info);
                case EntityType.Troop:
                    return Troop.FromSceneEntityInfo(info);
                case EntityType.Area:
                    return Area.FromSceneEntityInfo(info);
                case EntityType.Projectile:
                    return Projectile.FromSceneEntityInfo(info);
                default:
                    return null;
            }
        }
    }
}
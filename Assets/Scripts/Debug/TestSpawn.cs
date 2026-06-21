using UnityEngine;
using TheConquerors.Client.Game.Entity;
using TheConquerors.Shared.Network;
using TheConquerors.Client.Game.World;
using Google.Protobuf;
using TheConquerors.Client.Data;
using TheConquerors.Client.Data.Common;

public class TestSpawn : MonoBehaviour
{
    public bool toCall = false;

    private void Start()
    {
        Spawn(1);
        MoveCam(1);
    }

    // private void Update()
    // {
    //     if (!toCall) return;

    //     toCall = false;
    //     Spawn(1);
    // }

    public void Spawn(int controllerId)
    {
        SceneEntityAppearNotify proto = new SceneEntityAppearNotify();

        float camX = GameData.mapDataMap[ClientGameConstants.mapId].playerSpawns[controllerId - 1].camPosX;
        float camY = GameData.mapDataMap[ClientGameConstants.mapId].playerSpawns[controllerId - 1].camPosY;

        foreach (InitialSpawnData data in GameData.mapDataMap[ClientGameConstants.mapId].initialSpawns)
        {
            float posX = camX - data.offsetX;
            float posY = camY + data.offsetY;
            SceneEntityInfo entityInfo = new SceneEntityInfo
            {
                EntityId = GameWorld.getNextEntityId(data.entityType),
                ControllerId = 1,
                TeamId = 1,
                EntityType = (TheConquerors.Shared.Network.EntityType)data.entityType,
                Pos = new Position2D(posX, posY).ToProtoVector()
            };
            switch (data.entityType)
            {
                case TheConquerors.Client.Game.Enum.EntityType.AREA:
                    entityInfo.Area = new SceneAreaInfo { AreaId = data.resourceId };
                    break;
                case TheConquerors.Client.Game.Enum.EntityType.BUILDING:
                    entityInfo.Building = new SceneBuildingInfo { BuildingId = data.resourceId };
                    break;
                case TheConquerors.Client.Game.Enum.EntityType.PROJECTILE:
                    entityInfo.Projectile = new SceneProjectileInfo { ProjectileId = data.resourceId };
                    break;
                case TheConquerors.Client.Game.Enum.EntityType.TROOP:
                    entityInfo.Troop = new SceneTroopInfo { TroopId = data.resourceId };
                    break;
                default:
                    Debug.Log("[Test Spawn] Unknown entity type!");
                    continue;
            }
            proto.EntityList.Add(entityInfo);
        }

        BasePacket packet = new BasePacket(1, PacketOpCodes.SceneEntityAppearNotify, proto.ToByteArray());
        GameClientManager.client.packetRouter.HandlePacket(null, packet);

        toCall = false;
    }

    public void MoveCam(int controllerId)
    {
        CameraController.MoveCameraTo(
            new UnityEngine.Vector2(
                GameData.mapDataMap[ClientGameConstants.mapId].playerSpawns[controllerId - 1].camPosX,
                GameData.mapDataMap[ClientGameConstants.mapId].playerSpawns[controllerId - 1].camPosY
                )
            );
    }
}
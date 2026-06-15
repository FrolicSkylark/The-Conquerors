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
        Spawn();
        MoveCam();
    }

    private void Update()
    {
        if (!toCall) return;

        toCall = false;
        Spawn();
    }

    public void Spawn()
    {
        SceneEntityAppearNotify proto = new SceneEntityAppearNotify();

        foreach (InitialSpawnData data in GameData.mapDataMap[ClientGameConstants.mapId].initialSpawns)
        {
            Debug.Log($"Spawning: {data.entityType}");
            Debug.Log($"Spawning: {data.resourceId}");

            switch (data.entityType)
            {
                case TheConquerors.Client.Game.Enum.EntityType.AREA:
                    {
                        Area temp = new Area(1, 1, new Position2D(data.offsetX, data.offsetY), data.resourceId);
                        proto.EntityList.Add(temp.ToSceneEntityInfo());
                        temp.onDestory();
                        break;
                    }
                case TheConquerors.Client.Game.Enum.EntityType.BUILDING:
                    {
                        Building temp = new Building(1, 1, new Position2D(data.offsetX, data.offsetY), data.resourceId);
                        proto.EntityList.Add(temp.ToSceneEntityInfo());
                        temp.onDestory();
                        break;
                    }
                case TheConquerors.Client.Game.Enum.EntityType.PROJECTILE:
                    {
                        Projectile temp = new Projectile(1, 1, new Position2D(data.offsetX, data.offsetY), data.resourceId);
                        proto.EntityList.Add(temp.ToSceneEntityInfo());
                        temp.onDestory();
                        break;
                    }
                case TheConquerors.Client.Game.Enum.EntityType.TROOP:
                    {
                        Troop temp = new Troop(1, 1, new Position2D(data.offsetX, data.offsetY), data.resourceId);
                        proto.EntityList.Add(temp.ToSceneEntityInfo());
                        temp.onDestory();
                        break;
                    }
                default:
                    Debug.Log("[Test Spawn] Unknown entity type!");
                    break;
            }
        }
        BasePacket packet = new BasePacket(1, PacketOpCodes.SceneEntityAppearNotify, proto.ToByteArray());
        GameClientManager.client.packetRouter.HandlePacket(null, packet);
        toCall = false;
    }

    public void MoveCam()
    {
        CameraController.MoveCameraTo(
            new UnityEngine.Vector2(
                GameData.mapDataMap[ClientGameConstants.mapId].camPosX,
                GameData.mapDataMap[ClientGameConstants.mapId].camPosY
                )
            );
    }
}
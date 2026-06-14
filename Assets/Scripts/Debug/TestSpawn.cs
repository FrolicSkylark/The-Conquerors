using UnityEngine;
using TheConquerors.Client.Game.Entity;
using TheConquerors.Shared.Network;
using TheConquerors.Client.Game.World;
using Google.Protobuf;
using TheConquerors.Client.Network;

public class TestSpawn : MonoBehaviour
{
    public bool toCall = false;

    private void Update()
    {
        if (toCall) Test();
    }

    public void Test()
    {
        Building building1 = new Building(1, 1, new Position2D(2, 1), 1002);
        SceneEntityAppearNotify proto = new SceneEntityAppearNotify();
        proto.EntityList.Add(building1.ToSceneEntityInfo());
        BasePacket packet = new BasePacket(1, PacketOpCodes.SceneEntityAppearNotify, proto.ToByteArray());
        GameClientManager.client.packetRouter.HandlePacket(null, packet);
        toCall = false;
    }
}
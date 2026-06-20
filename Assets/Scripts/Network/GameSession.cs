using LiteNetLib;

namespace TheConquerors.Client.Network
{
    public class GameSession
    {
        public GameClient client;
        public NetPeer peer { get; }
        public uint playerId;
        public string playerName = "";
        public uint worldId;
        public uint mapId;
        public uint seqId = 0;
        public WorldPlayer player;

        public GameSession(GameClient client, NetPeer peer)
        {
            this.client = client;
            this.peer = peer;
        }
    }
}
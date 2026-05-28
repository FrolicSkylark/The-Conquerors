using LiteNetLib;

namespace TheConquerors.Client.Network
{
    public class GameSession
    {
        public NetPeer peer { get; }
        public uint playerId;
        public string playerName = "";
        public uint worldId;
        public bool isLoggedIn;
        public uint seqId = 0;

        public GameSession(NetPeer peer)
        {
            this.peer = peer;
        }
    }
}
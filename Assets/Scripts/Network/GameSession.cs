using LiteNetLib;
using System;
using TheConquerors.Client.Game.Entity;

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
        public bool isAIEnabled;
        public ulong lastPingMs = 0;

        public GameSession(GameClient client, NetPeer peer)
        {
            this.client = client;
            this.peer = peer;
            this.lastPingMs = (ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }

        public bool HasAuthorityForController(uint controllerId)
        {
            if (player == null) return false;

            return controllerId == player.controllerId ||
                   (player.aiControllerId != 0 && controllerId == player.aiControllerId);
        }

        public bool HasAuthorityForEntity(BaseEntity entity)
        {
            if (entity == null) return false;
            return HasAuthorityForController(entity.controllerID);
        }
    }
}
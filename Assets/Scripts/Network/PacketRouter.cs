using Google.Protobuf;
using LiteNetLib;
using System;
using TheConquerors.Client.Game;
using TheConquerors.Client.Game.World;
using TheConquerors.Shared.Network;
using UnityEngine;

namespace TheConquerors.Client.Network
{
    public class PacketRouter
    {
        public void HandlePacket(GameSession session, BasePacket packet)
        {
            switch (packet.opCode)
            {
                case PacketOpCodes.PlayerDataNotify: HandlePlayerDataNotify(session, packet); break;
                case PacketOpCodes.PlayerLoginRsp: HandlePlayerLoginRsp(session, packet); break;
                case PacketOpCodes.SceneEntityAppearNotify: HandleSceneEntityAppearNotify(packet); break;
                default:
                    Debug.Log($"Unhandled opcode: {packet.opCode}");
                    break;
            }
        }

        private void HandlePlayerDataNotify(GameSession session, BasePacket packet)
        {
            // TODO: Update when playerDataNotify is populated with actual data
            PlayerDataNotify notify = PlayerDataNotify.Parser.ParseFrom(packet.payload);
        }

        private void HandlePlayerLoginRsp(GameSession session, BasePacket packet)
        {
            PlayerLoginRsp rsp = PlayerLoginRsp.Parser.ParseFrom(packet.payload);

            if (rsp.Retcode != Retcode.Success) return;

            session.playerId = rsp.PlayerId;
            session.playerName = rsp.PlayerName;
            session.isLoggedIn = true;
        }

        private void HandleSceneEntityAppearNotify(BasePacket packet)
        {
            SceneEntityAppearNotify notify = SceneEntityAppearNotify.Parser.ParseFrom(packet.payload);
            foreach (SceneEntityInfo info in notify.EntityList)
            {
                GameWorld.addEntity(GameWorld.createEntity(info));
            }
        }

    }
}
using Google.Protobuf;
using LiteNetLib;
using System;
using TheConquerors.Client.Game;
using TheConquerors.Shared.Network;
using UnityEngine;

namespace TheConquerors.Client.Network
{
    public class PacketRouter
    {
        public void HandlePacket(GameSession session, BasePacket packet, Action<GameSession, IMessage> send)
        {
            switch (packet.opCode)
            {
                case PacketOpCodes.PlayerDataNotify: HandlePlayerDataNotify(session, packet, send); break;
                case PacketOpCodes.PlayerLoginRsp: HandlePlayerLoginRsp(session, packet, send); break;
                default:
                    Debug.Log($"Unhandled opcode: {packet.opCode}");
                    break;
            }
        }

        private void HandlePlayerDataNotify(GameSession session, BasePacket packet, Action<GameSession, IMessage> send)
        {
            // TODO: Update when playerDataNotify is populated with actual data
            PlayerDataNotify notify = PlayerDataNotify.Parser.ParseFrom(packet.payload);
        }

        private void HandlePlayerLoginRsp(GameSession session, BasePacket packet, Action<GameSession, IMessage> send)
        {
            PlayerLoginRsp rsp = PlayerLoginRsp.Parser.ParseFrom(packet.payload);

            if (rsp.Retcode != Retcode.Success) return;

            session.playerId = rsp.PlayerId;
            session.playerName = rsp.PlayerName;
            session.isLoggedIn = true;
        }
    }
}
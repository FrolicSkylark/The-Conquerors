using Google.Protobuf;
using LiteNetLib;
using LiteNetLib.Utils;
using System;
using System.Collections.Generic;
using TheConquerors.Client.Game.World;
using TheConquerors.Shared.Network;
using UnityEngine;

namespace TheConquerors.Client.Network
{
    public class GameClient
    {
        private readonly EventBasedNetListener listener;
        private readonly NetManager client;
        private readonly GameSession session;
        private readonly PacketRouter packetRouter = new();

        public GameClient(int port)
        {
            listener = new EventBasedNetListener();
            client = new NetManager(listener);
            client.Start();
            client.Connect("localhost", 9050, "TheConquerorsKey");

            listener.NetworkReceiveEvent += (peer, reader, channel, deliveryMethod) =>
            {
                try
                {
                    byte[] bytes = reader.GetRemainingBytes();
                    BasePacket packet = BasePacket.FromBytes(bytes);
                    if (session == null) return;
                    packetRouter.HandlePacket(session, packet, (s, msg) => SendPacket(s, msg));
                }
                catch (Exception ex)
                {
                    Debug.Log($"Receive error: {ex}");
                }
                finally
                {
                    reader.Recycle();
                }
            };
        }

        public void Poll()
        {
            client.PollEvents();
        }

        public void Stop()
        {
            client.Stop();
        }

        private void SendPacket<T>(GameSession session, T proto) where T : IMessage
        {
            if (session == null) return;
            NetDataWriter writer = new NetDataWriter();
            bool succ = Enum.TryParse(proto.GetType().Name, out PacketOpCodes opCode);
            if (!succ)
            {
                Debug.Log($"{proto.GetType().Name} is not found in PacketOpCode!");
                return;
            }

            BasePacket packet = new BasePacket(++session.seqId, opCode, proto.ToByteArray());
            writer.Put(packet.ToBytes());
            session.peer.Send(writer, DeliveryMethod.ReliableOrdered);
        }
    }
}
using Google.Protobuf;
using LiteNetLib;
using LiteNetLib.Utils;
using System;
using TheConquerors.Shared.Network;
using UnityEngine;

namespace TheConquerors.Client.Network
{
    public class GameClient
    {
        public readonly EventBasedNetListener listener;
        public readonly NetManager client;
        public GameSession session;
        public PacketRouter packetRouter = new();

        public GameClient(string ip, int port)
        {
            listener = new EventBasedNetListener();
            client = new NetManager(listener);
            client.Start();
            client.Connect(ip, port, "TheConquerorsKey");

            listener.PeerConnectedEvent += peer =>
            {
                session = new GameSession(this, peer);
                packetRouter.session = session;
                Debug.Log($"Connected to server: {peer.Address}");
            };

            listener.NetworkReceiveEvent += (peer, reader, channel, deliveryMethod) =>
            {
                try
                {
                    byte[] bytes = reader.GetRemainingBytes();
                    BasePacket packet = BasePacket.FromBytes(bytes);
                    if (session == null) return;
                    packetRouter.HandlePacket(packet);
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

        public void SendPacket<T>(T proto) where T : IMessage
        {
            if (session == null)
            {
                Debug.Log($"SendPacket blocked, session is null for {typeof(T).Name}");
                PopUpManager.Instance.ShowWarningString("Make sure you are connected to the server!");
                return;
            }

            NetDataWriter writer = new NetDataWriter();
            bool succ = Enum.TryParse(proto.GetType().Name, out PacketOpCodes opCode);
            if (!succ)
            {
                Debug.Log($"{proto.GetType().Name} is not found in PacketOpCode!");
                return;
            }

            BasePacket packet = new BasePacket(++session.seqId, opCode, proto.ToByteArray());
            writer.Put(packet.ToBytes());

            if (!ClientGameConstants.LOOP_PACKET_SET.Contains(packet.opCode))
            {
                Debug.Log($"Sending packet opcode={packet.opCode}, seq={packet.seqId}");
            }

            session.peer.Send(writer, DeliveryMethod.ReliableOrdered);
        }
    }
}
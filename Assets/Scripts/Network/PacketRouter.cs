using Google.Protobuf;
using LiteNetLib;
using System;
using TheConquerors.Client.Game;
using TheConquerors.Client.Game.World;
using TheConquerors.Shared.Network;
using UnityEngine;
using UnityEngine.SceneManagement;
using TheConquerors.Client.Game.Enum;
using UnityEngine.UIElements;

namespace TheConquerors.Client.Network
{
    public class PacketRouter
    {
        public GameSession session;

        public void HandlePacket(BasePacket packet)
        {
            switch (packet.opCode)
            {
                case PacketOpCodes.PlayerLoginRsp: HandlePlayerLoginRsp(packet); break;
                case PacketOpCodes.PlayerEnterSceneNotify: HandlePlayerEnterSceneNotify(packet); break;
                case PacketOpCodes.CreateSceneRsp: HandleCreateSceneRsp(packet); break;
                case PacketOpCodes.PlayerDataNotify: HandlePlayerDataNotify(packet); break;
                case PacketOpCodes.SceneDataNotify: HandleSceneDataNotify(packet); break;
                case PacketOpCodes.SceneEntityAppearNotify: HandleSceneEntityAppearNotify(packet); break;
                case PacketOpCodes.WorldPlayerNotify: HandleWorldPlayerNotify(packet); break;
                case PacketOpCodes.EnterSceneReadyRsp: HandleEnterSceneReadyRsp(packet); break;
                case PacketOpCodes.EnterScenePeerNotify: HandleEnterScenePeerNotify(packet); break;
                case PacketOpCodes.PlaceBuildingRsp: HandlePlaceBuildingRsp(packet); break;
                default:
                    Debug.Log($"Unhandled opcode: {packet.opCode}");
                    break;
            }
        }

        private void HandlePlayerLoginRsp(BasePacket packet)
        {
            PlayerLoginRsp rsp = PlayerLoginRsp.Parser.ParseFrom(packet.payload);

            if (rsp.Retcode != Retcode.Success)
            {
                Debug.Log($"[HandlePlayerLoginRsp] Retcode: {rsp.Retcode}");
                return;
            }

            session.playerId = rsp.PlayerId;
            session.playerName = rsp.PlayerName;
            Debug.Log($"[HandlePlayerLoginRsp] Successfully Login with PlayerId:{rsp.PlayerId} Name:{rsp.PlayerName}");
        }

        private void HandlePlayerEnterSceneNotify(BasePacket packet)
        {
            PlayerEnterSceneNotify notify = PlayerEnterSceneNotify.Parser.ParseFrom(packet.payload);
            session.worldId = notify.WorldId;
            session.mapId = notify.MapId;

            // TODO: Clear all map vars
            SceneManager.LoadScene("World");
            Debug.Log($"[HandlePlayerEnterSceneNotify] Assigned to WorldId:{notify.WorldId}");
        }

        private void HandleCreateSceneRsp(BasePacket packet)
        {
            CreateSceneRsp rsp = CreateSceneRsp.Parser.ParseFrom(packet.payload);

            if (rsp.Retcode != Retcode.Success)
            {
                Debug.Log($"[HandleCreateSceneRsp] Retcode: {rsp.Retcode}");
                return;
            }

            // Inform server the player to ready to enter the scene
            Debug.Log("[HandleCreateSceneRsp] World creation completed. Requesting to enter world...");
            session.client.SendPacket(new EnterSceneReadyReq { WorldId = session.worldId });
        }

        private void HandlePlayerDataNotify(BasePacket packet)
        {
            PlayerDataNotify notify = PlayerDataNotify.Parser.ParseFrom(packet.payload);
            uint controllerId = notify.ControllerId;

            // Check if current controllerId is set. If mine is 0
            GameWorld.players.TryGetValue(controllerId, out WorldPlayer player);

            // If session's world player isn't created, assign it to myself
            if (session.player == null)
            {
                session.player = player;

                // Move my initial spawn camera pos
                Debug.Log($"[HandleEnterScenePeerNotify] Moving my camera to start point");
                CameraController.MoveCameraTo(player.pos.ToUnityVector());
            }

            // Player already exists. Drop packet if the packet's controller id != session's controller id
            if (session.player.controllerId == player.controllerId)
            {
                // Update current player resources
                foreach (uint key in notify.PlayerPropMap.Keys)
                {
                    player.currentResources[(ResourceType)key] = notify.PlayerPropMap[key];
                }
            }

            ResourcesUI.UpdateGoldDisplay((int)player.currentResources[ResourceType.COIN]);

            Debug.Log($"[HandlePlayerDataNotify] ControllerId set to {notify.ControllerId}. Player resources updated!");
        }

        private void HandleSceneDataNotify(BasePacket packet)
        {
            SceneDataNotify notify = SceneDataNotify.Parser.ParseFrom(packet.payload);

            // Sanity checks
            if (GameWorld.mapId != notify.MapId) return;
            if (MapController.mapGrid == null) return;

            MapController.ClearBuildingOccupancy();

            // Update mapcontroller MapGrid to server's version
            foreach (var protoPos in notify.OccupiedTiles)
            {
                int x = Mathf.RoundToInt(protoPos.X);
                int y = Mathf.RoundToInt(protoPos.Y);

                TileData tile = MapController.GetTileData(x, y);
                if (tile == null) continue;
                tile.blockedByBuilding = true;
            }
            Debug.Log("[HandleSceneDataNotify] Map's occupied tiles updated!");
        }

        private void HandleSceneEntityAppearNotify(BasePacket packet)
        {
            SceneEntityAppearNotify notify = SceneEntityAppearNotify.Parser.ParseFrom(packet.payload);

            foreach (SceneEntityInfo info in notify.EntityList)
            {
                GameWorld.addEntity(GameWorld.createEntity(info));
            }
            Debug.Log("[HandleSceneEntityAppearNotify] SceneEntityAppearNotify completed!");
        }

        private void HandleWorldPlayerNotify(BasePacket packet)
        {
            WorldPlayerNotify notify = WorldPlayerNotify.Parser.ParseFrom(packet.payload);
            foreach (WorldPlayerInfo playerInfo in notify.PlayerList)
            {
                // If player does not exist, add the player to the world
                if (!GameWorld.players.TryGetValue(playerInfo.ControllerId, out WorldPlayer worldPlayer))
                {
                    worldPlayer = new WorldPlayer(playerInfo.ControllerId, playerInfo.Name);
                    GameWorld.addPlayer(worldPlayer);
                }

                // Update current player details
                worldPlayer.playerName = playerInfo.Name;
                worldPlayer.pos = Position2D.FromProtoVector(playerInfo.Pos);
            }
            Debug.Log("[HandleWorldPlayerNotify] Updated all players");
        }

        private void HandleEnterScenePeerNotify(BasePacket packet)
        {
            EnterScenePeerNotify notify = EnterScenePeerNotify.Parser.ParseFrom(packet.payload);
            WorldPlayerInfo playerInfo = notify.Player;

            // Ignore if player already exists
            if (GameWorld.players.ContainsKey(playerInfo.ControllerId))
            {
                Debug.Log($"[HandleEnterScenePeerNotify] Player already exists! ControllerId={playerInfo.ControllerId}");
                return;
            }

            // Initialise myself as a worldPlayer
            WorldPlayer worldPlayer = new WorldPlayer(playerInfo.ControllerId, playerInfo.Name);
            worldPlayer.playerName = playerInfo.Name;
            worldPlayer.pos = Position2D.FromProtoVector(playerInfo.Pos);
            GameWorld.addPlayer(worldPlayer);

            Debug.Log($"[HandleEnterScenePeerNotify] Player entered scene: controllerId={worldPlayer.controllerId}, name={worldPlayer.playerName}");
        }

        private void HandleEnterSceneReadyRsp(BasePacket packet)
        {
            EnterSceneReadyRsp notify = EnterSceneReadyRsp.Parser.ParseFrom(packet.payload);
            // Unload Loading Screen Splashscreen
            Debug.Log("[HandleEnterSceneReadyRsp] Game creation sequence fully completed!");
        }

        private void HandlePlaceBuildingRsp(BasePacket packet)
        {
            PlaceBuildingRsp notify = PlaceBuildingRsp.Parser.ParseFrom(packet.payload);
            if (notify.Retcode == Retcode.Success) Debug.Log("[HandlePlaceBuildingRsp] Building successfully placed");
            else Debug.Log($"[HandlePlaceBuildingRsp] Retcode: {notify.Retcode}");
        }
    }
}
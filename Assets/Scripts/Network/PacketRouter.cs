using System;
using TheConquerors.Client.Game.World;
using TheConquerors.Shared.Network;
using UnityEngine;
using UnityEngine.SceneManagement;
using TheConquerors.Client.Game.Entity;

namespace TheConquerors.Client.Network
{
    public class PacketRouter
    {
        public GameSession session;

        public void HandlePacket(BasePacket packet)
        {
            // TODO: Use reflections to get the correct proto parser and print the debug log using debuglogconstant
            if (!ClientGameConstants.LOOP_PACKET_SET.Contains(packet.opCode))
            {
                Debug.Log($"Received packet opcode={packet.opCode}, seq={packet.seqId}");
            }

            switch (packet.opCode)
            {
                case PacketOpCodes.PlayerLoginRsp: HandlePlayerLoginRsp(packet); break;
                case PacketOpCodes.PlayerEnterSceneNotify: HandlePlayerEnterSceneNotify(packet); break;
                case PacketOpCodes.CreateSceneRsp: HandleCreateSceneRsp(packet); break;
                case PacketOpCodes.JoinSceneRsp: HandleJoinSceneRsp(packet); break;
                case PacketOpCodes.PlayerDataNotify: HandlePlayerDataNotify(packet); break;
                case PacketOpCodes.SceneDataNotify: HandleSceneDataNotify(packet); break;
                case PacketOpCodes.SceneEntityAppearNotify: HandleSceneEntityAppearNotify(packet); break;
                case PacketOpCodes.SceneEntityDisappearNotify: HandleSceneEntityDisappearNotify(packet); break;
                case PacketOpCodes.WorldPlayerNotify: HandleWorldPlayerNotify(packet); break;
                case PacketOpCodes.EnterSceneReadyRsp: HandleEnterSceneReadyRsp(packet); break;
                case PacketOpCodes.EnterScenePeerNotify: HandleEnterScenePeerNotify(packet); break;
                case PacketOpCodes.AddAiRsp: HandleAddAiRsp(packet); break;
                case PacketOpCodes.PlaceBuildingRsp: HandlePlaceBuildingRsp(packet); break;
                case PacketOpCodes.TrainTroopRsp: HandleTrainTroopRsp(packet); break;
                case PacketOpCodes.SceneEntityMoveNotify: HandleSceneEntityMoveNotify(packet); break;
                case PacketOpCodes.AIClientStateNotify: HandleAIClientStateNotify(packet); break;
                case PacketOpCodes.FightPropUpdateNotify: HandleFightPropUpdateNotify(packet); break;
                case PacketOpCodes.PingRsp: HandlePingRsp(packet); break;
                case PacketOpCodes.ServerDisconnectClientNotify: HandleServerDisconnectClientNotify(packet); break;
                case PacketOpCodes.GameSettleNotify: HandleGameSettleNotify(packet); break;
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
                PopUpManager.Instance.ShowWarning(rsp.Retcode);
                return;
            }

            session.playerId = rsp.PlayerId;
            session.playerName = rsp.PlayerName;

            Debug.Log($"Successfully logged into server as {session.playerName}! Requesting Map Creation...");

            MainMenuUI.LoadWorldMenu();

            // session.client.SendPacket(new CreateSceneReq
            // {
            //     MapId = ClientGameConstants.MAP_ID,
            //     GameModeType = GameModeType.OneVOne
            // });
        }

        private async void HandlePlayerEnterSceneNotify(BasePacket packet)
        {
            PlayerEnterSceneNotify notify = PlayerEnterSceneNotify.Parser.ParseFrom(packet.payload);
            session.worldId = notify.WorldId;
            session.mapId = notify.MapId;

            if (await GameWorld.LoadWorldSceneAsync())
            {
                session.client.SendPacket(new EnterSceneReadyReq { WorldId = session.worldId, TeamId = 1 });
            }
        }

        private void HandleCreateSceneRsp(BasePacket packet)
        {
            CreateSceneRsp rsp = CreateSceneRsp.Parser.ParseFrom(packet.payload);

            if (rsp.Retcode != Retcode.Success)
            {
                PopUpManager.Instance.ShowWarning(rsp.Retcode);
                return;
            }
        }

        private void HandleJoinSceneRsp(BasePacket packet)
        {
            JoinSceneRsp rsp = JoinSceneRsp.Parser.ParseFrom(packet.payload);

            if (rsp.Retcode != Retcode.Success)
            {
                PopUpManager.Instance.ShowWarning(rsp.Retcode);
                return;
            }
        }

        private void HandlePlayerDataNotify(BasePacket packet)
        {
            PlayerDataNotify notify = PlayerDataNotify.Parser.ParseFrom(packet.payload);
            uint controllerId = notify.ControllerId;

            // Check if current controllerId is set. If mine is 0
            GameWorld.players.TryGetValue(controllerId, out WorldPlayer player);

            // If session's world player isn't created, create one and add to world
            if (session.player == null)
            {
                session.player = player;
                // Move my initial spawn camera pos
                CameraController.MoveCameraTo(player.pos.ToUnityVector());
            }

            // Player already exists. Drop packet if the packet's controller id != session's controller id
            if (session.player.controllerId == player.controllerId)
            {
                // Update current player resources
                foreach (uint key in notify.PlayerPropMap.Keys)
                {
                    player.currentResources[(PlayerPropType)key] = notify.PlayerPropMap[key];
                }
            }

            ResourcesUI.UpdateGoldDisplay((int)player.currentResources[PlayerPropType.Coin]);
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

                // Change the tile to be black
                if (DebugConstants.IS_SHOW_OCCUPIED_TILE_BLACK) MapController.SetTileBlack(x, y);

                tile.blockedByBuilding = true;
            }
        }

        private void HandleSceneEntityAppearNotify(BasePacket packet)
        {
            SceneEntityAppearNotify notify = SceneEntityAppearNotify.Parser.ParseFrom(packet.payload);

            foreach (SceneEntityInfo info in notify.EntityList)
            {
                GameWorld.addEntity(GameWorld.createEntity(info));
            }
        }


        private void HandleSceneEntityDisappearNotify(BasePacket packet)
        {
            SceneEntityDisappearNotify notify = SceneEntityDisappearNotify.Parser.ParseFrom(packet.payload);

            foreach (uint entityId in notify.EntityList)
            {
                GameWorld.removeEntity(entityId);
            }
        }

        private void HandleWorldPlayerNotify(BasePacket packet)
        {
            // Recieves a list of players to add to the world if it dosen't exist
            WorldPlayerNotify notify = WorldPlayerNotify.Parser.ParseFrom(packet.payload);
            foreach (WorldPlayerInfo playerInfo in notify.PlayerList)
            {
                // If player does not exist, add the player to the world
                if (!GameWorld.players.TryGetValue(playerInfo.ControllerId, out WorldPlayer worldPlayer))
                {
                    worldPlayer = new WorldPlayer(playerInfo.ControllerId, playerInfo.Name, playerInfo.TeamId);
                    GameWorld.addPlayer(worldPlayer);
                }

                // Update current player details
                worldPlayer.playerName = playerInfo.Name;
                worldPlayer.pos = Position2D.FromProtoVector(playerInfo.Pos);
            }
        }

        private void HandleEnterScenePeerNotify(BasePacket packet)
        {
            // Recieves a single player to add to the world if it dosen't exist
            EnterScenePeerNotify notify = EnterScenePeerNotify.Parser.ParseFrom(packet.payload);
            WorldPlayerInfo playerInfo = notify.Player;

            // If player does not exist, add the player to the world
            if (!GameWorld.players.TryGetValue(playerInfo.ControllerId, out WorldPlayer worldPlayer))
            {
                worldPlayer = new WorldPlayer(playerInfo.ControllerId, playerInfo.Name, playerInfo.TeamId);
                worldPlayer.playerName = playerInfo.Name;
                worldPlayer.pos = Position2D.FromProtoVector(playerInfo.Pos);
                GameWorld.addPlayer(worldPlayer);
            }
            else
            {
                return;
            }
        }

        private void HandleEnterSceneReadyRsp(BasePacket packet)
        {
            EnterSceneReadyRsp notify = EnterSceneReadyRsp.Parser.ParseFrom(packet.payload);
            if (notify.Retcode != Retcode.Success) Debug.Log($"[HandleEnterSceneReadyRsp] Retcode={notify.Retcode}");
            // Unload Loading Screen Splashscreen

            // TEMPORARY PLACEMENT
            session.client.SendPacket(new AddAiReq { AiId = 1 });
        }

        private void HandleAddAiRsp(BasePacket packet)
        {
            EnterSceneReadyRsp notify = EnterSceneReadyRsp.Parser.ParseFrom(packet.payload);
            if (notify.Retcode != Retcode.Success) Debug.Log($"[HandleAddAiRsp] Retcode={notify.Retcode}");
        }

        private void HandlePlaceBuildingRsp(BasePacket packet)
        {
            PlaceBuildingRsp notify = PlaceBuildingRsp.Parser.ParseFrom(packet.payload);
            if (notify.Retcode == Retcode.Success) return;
            else PopUpManager.Instance.ShowWarning(notify.Retcode);
        }

        private void HandleTrainTroopRsp(BasePacket packet)
        {
            PlaceBuildingRsp notify = PlaceBuildingRsp.Parser.ParseFrom(packet.payload);
            if (notify.Retcode == Retcode.Success) return;
            else PopUpManager.Instance.ShowWarning(notify.Retcode);
        }

        private void HandleSceneEntityMoveNotify(BasePacket packet)
        {
            SceneEntityMoveNotify notify = SceneEntityMoveNotify.Parser.ParseFrom(packet.payload);
            Vector3 anchorWorldPos = Position2D.FromProtoVector(notify.AnchorPos).ToUnityVector();

            foreach (uint entityId in notify.SelectedEntityList)
            {
                BaseEntity entity = GameWorld.getEntityById(entityId);
                if (entity == null) continue;
                if (entity is not Troop troop) continue;

                if (notify.EntityPositionMap.TryGetValue(entityId, out var protoStartPos))
                {
                    Position2D startPos = Position2D.FromProtoVector(protoStartPos);
                    troop.pos = startPos;
                    troop.transform.position = startPos.ToUnityVector();
                }

                TroopLogic logic = troop.GetComponent<TroopLogic>();
                if (logic != null)
                {
                    logic.MoveTo(anchorWorldPos);
                }
            }
        }

        private void HandleAIClientStateNotify(BasePacket packet)
        {
            AIClientStateNotify notify = AIClientStateNotify.Parser.ParseFrom(packet.payload);
            if (notify.HostControllerId != session.player.controllerId) session.player.aiControllerId = 0;
            else session.player.aiControllerId = notify.AiControllerId;
        }

        private void HandleFightPropUpdateNotify(BasePacket packet)
        {
            FightPropUpdateNotify notify = FightPropUpdateNotify.Parser.ParseFrom(packet.payload);
            BaseEntity entity = GameWorld.getEntityById(notify.EntityId);
            if (entity == null) return;

            foreach (var kv in notify.FightPropMap)
            {
                FightPropType type = (FightPropType)kv.Key;
                float value = kv.Value;

                entity.SetFightProp(type, value);
            }
        }

        private void HandlePingRsp(BasePacket packet)
        {
            if (session == null) return;
            session.lastPingMs = (ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }

        private void HandleServerDisconnectClientNotify(BasePacket packet)
        {
            GameClientManager.HandleDisconnected();
        }

        private void HandleGameSettleNotify(BasePacket packet)
        {
            GameSettleNotify notify = GameSettleNotify.Parser.ParseFrom(packet.payload);
            GameManager.OnBaseDestroyed?.Invoke(notify.WinnerTeamId);
        }
    }
}
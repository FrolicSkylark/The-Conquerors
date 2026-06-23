using UnityEngine;
using TheConquerors.Client.Data;
using TheConquerors.Client.Data.Excel;
using TheConquerors.Client.Game.Enum;
using TheConquerors.Client.Game.World;
using TheConquerors.Shared.Network;
using Unity.VectorGraphics;
using UnityEngine.Rendering;
using Unity.VisualScripting;

namespace TheConquerors.Client.Game.Entity
{
    public class Building : BaseEntity
    {
        public uint buildingID { get; private set; } = 0;
        public BuildingData buildingData;

        public void InitializeBuilding(uint controllerID, uint teamID, Position2D pos, uint buildingID)
        {
            base.InitializeEntity(controllerID, teamID, pos);

            this.entityType = Enum.EntityType.BUILDING;
            this.buildingID = buildingID;
            this.buildingData = GameData.buildingDataMap[buildingID];
            SetFightProp(Enum.FightPropType.MAX_HP, this.buildingData.hp);
            SetFightProp(Enum.FightPropType.CUR_HP, this.buildingData.hp);

            BuildingSpawn logic = this.gameObject.GetComponent<BuildingSpawn>();
            if (logic == null) logic = this.gameObject.AddComponent<BuildingSpawn>();

            BuildingView view = gameObject.AddComponent<BuildingView>();
            view.buildingEntityId = entityID;
            logic.Initialize(this);
            SpriteRenderer sr = this.gameObject.GetComponent<SpriteRenderer>();

            if (sr != null && sr.sprite != null)
            {
                UnityEngine.Vector2 spriteSize = sr.sprite.bounds.size;
                this.gameObject.transform.localScale = new Vector3(
                    buildingData.dimensions[0] / spriteSize.x,
                    buildingData.dimensions[1] / spriteSize.y,
                    1f
                );
            }

            onCreate();
        }

        public static Building FromSceneEntityInfo(SceneEntityInfo info)
        {
            uint buildingId = info.Building.BuildingId;
            BuildingData data = GameData.buildingDataMap[buildingId];
            GameObject spawnedBuilding = Instantiate(Resources.Load<GameObject>(data.prefabPath));
            spawnedBuilding.transform.position = Position2D.FromProtoVector(info.Pos).ToUnityVector();
            Building entity = spawnedBuilding.GetComponent<Building>() ?? spawnedBuilding.AddComponent<Building>();

            entity.InitializeBuilding(info.ControllerId, info.TeamId, Position2D.FromProtoVector(info.Pos), bId);

            foreach (var (k, v) in info.FightPropMap)
            {
                entity.SetFightProp((Enum.FightPropType)k, v);
            }

            return entity;
        }

        public override SceneEntityInfo ToSceneEntityInfo()
        {
            SceneEntityInfo proto = new SceneEntityInfo
            {
                EntityId = this.entityID,
                ControllerId = this.controllerID,
                TeamId = this.teamID,
                EntityType = (Shared.Network.EntityType)this.entityType,
                Pos = this.pos.ToProtoVector(),
                Building = new SceneBuildingInfo { BuildingId = this.buildingID }
            };

            foreach (var (k, v) in this.fightProps)
            {
                proto.FightPropMap[(uint)k] = v;
            }

            return proto;
        }

        public override void onCreate()
        {
            throw new System.NotImplementedException();
        }

        public override void onDestroy()
        {
            Destroy(this.gameObject);
        }
    }
}
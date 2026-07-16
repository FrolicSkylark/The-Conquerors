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

        public void InitializeEntity(uint entityId, uint controllerID, uint teamID, Position2D pos, uint buildingID)
        {
            base.InitializeBase(entityId, controllerID, teamID, pos);

            this.entityType = EntityType.Building;
            this.buildingID = buildingID;
            this.buildingData = GameData.buildingDataMap[buildingID];
            this.terrainType = buildingData.terrainType;
            this.targetGroupType = buildingData.targetGroupType;
            this.targetTypes.AddRange(buildingData.targetType);

            BuildingView view = gameObject.AddComponent<BuildingView>();
            view.buildingEntityId = entityID;
            SpriteRenderer sr = this.gameObject.GetComponent<SpriteRenderer>();

            if (sr != null && sr.sprite != null)
            {
                UnityEngine.Vector2 spriteSize = sr.sprite.bounds.size;
                this.gameObject.transform.localScale = new Vector3(buildingData.dimensions[0] / spriteSize.x, buildingData.dimensions[1] / spriteSize.y, 1f);
            }

            onCreate();
        }

        public override void onCreate()
        {
        }

        public override void onDestroy()
        {
            CleanupBeforeDestroy();
            Destroy(this.gameObject);
        }

        public static Building FromSceneEntityInfo(SceneEntityInfo info)
        {
            uint buildingId = info.Building.BuildingId;
            BuildingData data = GameData.buildingDataMap[buildingId];

            GameObject spawnedBuilding = Instantiate(Resources.Load<GameObject>(data.prefabPath));
            spawnedBuilding.transform.position = Position2D.FromProtoVector(info.Pos).ToUnityVector();
            Building entity = spawnedBuilding.GetComponent<Building>() ?? spawnedBuilding.AddComponent<Building>();

            entity.InitializeEntity(info.EntityId, info.ControllerId, info.TeamId, Position2D.FromProtoVector(info.Pos), buildingId);

            foreach (var (k, v) in info.FightPropMap)
            {
                entity.SetFightProp((FightPropType)k, v);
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
    }
}
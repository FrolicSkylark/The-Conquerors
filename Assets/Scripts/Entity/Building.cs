using UnityEngine;
using TheConquerors.Client.Data;
using TheConquerors.Client.Data.Excel;
using TheConquerors.Client.Game.Enum;
using TheConquerors.Client.Game.World;
using TheConquerors.Shared.Network;
using Unity.VectorGraphics;
using UnityEngine.Rendering;

namespace TheConquerors.Client.Game.Entity
{
    public class Building : BaseEntity
    {
        public uint buildingID { get; } = 0;
        public BuildingData buildingData;

        public Building(uint controllerID, uint teamID, Position2D pos, uint buildingID) : base(controllerID, teamID, pos)
        {
            this.entityType = Enum.EntityType.BUILDING;
            this.entityID = GameWorld.getNextEntityId(this.entityType);
            this.buildingID = buildingID;
            this.buildingData = GameData.buildingDataMap[buildingID];

            // Instantiate Game Object
            this.gameObject = Instantiate(Resources.Load<GameObject>(buildingData.prefabPath));
            gameObject.transform.position = pos.ToUnityVector();

            BuildingSpawn logic = gameObject.AddComponent<BuildingSpawn>();
            logic.Initialize(this);

            SpriteRenderer sr = gameObject.GetComponent<SpriteRenderer>();
            UnityEngine.Vector2 spriteSize = sr.sprite.bounds.size;
            gameObject.transform.localScale = new Vector3(
                buildingData.dimensions[0] / spriteSize.x,
                buildingData.dimensions[1] / spriteSize.y,
                1f
            );

            // Mark the tiles as occupied
            onCreate();
        }

        public static Building FromSceneEntityInfo(SceneEntityInfo info)
        {
            Building entity = new Building(info.ControllerId, info.TeamId, Position2D.FromProtoVector(info.Pos), info.Building.BuildingId);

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
            MapController.ModifyObstacleToMap(this, true);
        }

        public override void onDestory()
        {
            Destroy(this.gameObject);
            MapController.ModifyObstacleToMap(this, false);
        }
    }
}
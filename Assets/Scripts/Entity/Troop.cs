using UnityEngine;
using TheConquerors.Client.Data;
using TheConquerors.Client.Data.Excel;
using TheConquerors.Client.Game.Enum;
using TheConquerors.Client.Game.World;
using TheConquerors.Shared.Network;

namespace TheConquerors.Client.Game.Entity
{
    public class Troop : BaseEntity
    {
        public uint troopID { get; private set; } = 0;
        public TroopData troopData { get; private set; }

        public void InitializeEntity(uint entityId, uint controllerID, uint teamID, Position2D pos, uint troopID)
        {
            base.InitializeBase(entityId, controllerID, teamID, pos);
            this.entityType = EntityType.Troop;
            this.troopID = troopID;
            this.troopData = GameData.troopDataMap[troopID];
            this.terrainType = troopData.terrainType;
            this.targetGroupType = troopData.targetGroupType;
            this.targetTypes.AddRange(troopData.targetType);

            TroopLogic logic = this.gameObject.GetComponent<TroopLogic>() ?? this.gameObject.AddComponent<TroopLogic>();
            logic.Initialize(this, this.gameObject);

            Rigidbody2D rb = this.gameObject.GetComponent<Rigidbody2D>();
            if (rb != null) rb.mass = troopData.mass;

            this.gameObject.transform.localScale = new Vector3(troopData.dimensions[0], troopData.dimensions[1], 1f);
            onCreate();
        }

        public override void onCreate()
        {
            //throw new System.NotImplementedException();
        }

        public override void onDestroy()
        {
            CleanupBeforeDestroy();
            Destroy(this.gameObject);
        }

        public static Troop FromSceneEntityInfo(SceneEntityInfo info)
        {
            uint tId = info.Troop.TroopId;
            TroopData data = GameData.troopDataMap[tId];

            GameObject spawnedTroop = Instantiate(Resources.Load<GameObject>(data.prefabPath));
            spawnedTroop.transform.position = Position2D.FromProtoVector(info.Pos).ToUnityVector();
            Troop entity = spawnedTroop.GetComponent<Troop>() ?? spawnedTroop.AddComponent<Troop>();

            entity.InitializeEntity(info.EntityId, info.ControllerId, info.TeamId, Position2D.FromProtoVector(info.Pos), tId);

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
                Troop = new SceneTroopInfo { TroopId = this.troopID }
            };

            foreach (var (k, v) in this.fightProps)
            {
                proto.FightPropMap[(uint)k] = v;
            }

            return proto;
        }
    }
}
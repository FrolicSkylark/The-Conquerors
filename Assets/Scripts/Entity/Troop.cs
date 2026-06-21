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

        public void InitializeTroop(uint controllerID, uint teamID, Position2D pos, uint troopID)
        {
            base.InitializeEntity(controllerID, teamID, pos);
            this.entityType = Enum.EntityType.TROOP;
            this.entityID = GameWorld.getNextEntityId(this.entityType);
            this.troopID = troopID;
            this.troopData = GameData.troopDataMap[troopID];
            SetFightProp(Enum.FightPropType.MAX_HP, this.troopData.hp);
            SetFightProp(Enum.FightPropType.CUR_HP, this.troopData.hp);

            TroopLogic logic = this.gameObject.GetComponent<TroopLogic>();
            if (logic == null) logic = this.gameObject.AddComponent<TroopLogic>();
            logic.Initialize(this, this.gameObject);
            Rigidbody2D rb = this.gameObject.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.mass = troopData.mass;
            }

            this.gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
            onCreate();
        }

        public static Troop FromSceneEntityInfo(SceneEntityInfo info)
        {
            uint tId = info.Troop.TroopId;
            TroopData data = GameData.troopDataMap[tId];
            GameObject spawnedTroop = Instantiate(Resources.Load<GameObject>(data.prefabPath));
            spawnedTroop.transform.position = Position2D.FromProtoVector(info.Pos).ToUnityVector();
            Troop entity = spawnedTroop.GetComponent<Troop>();
            if (entity == null) entity = spawnedTroop.AddComponent<Troop>();
            entity.InitializeTroop(info.ControllerId, info.TeamId, Position2D.FromProtoVector(info.Pos), tId);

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
                Troop = new SceneTroopInfo { TroopId = this.troopID }
            };

            foreach (var (k, v) in this.fightProps)
            {
                proto.FightPropMap[(uint)k] = v;
            }

            return proto;
        }

        public override void onCreate()
        {
            //throw new System.NotImplementedException();
        }

        public override void onDestroy()
        {
            Destroy(this.gameObject);
        }
    }
}
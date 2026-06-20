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
        public uint troopID { get; } = 0;
        public TroopData troopData { get; }

        public Troop(uint entityId, uint controllerID, uint teamID, Position2D pos, uint troopID) : base(entityId, controllerID, teamID, pos)
        {
            this.entityType = Enum.EntityType.TROOP;
            this.troopID = troopID;
            this.troopData = GameData.troopDataMap[troopID];

            this.gameObject = Instantiate(Resources.Load<GameObject>(troopData.prefabPath));
            TroopLogic logic = gameObject.AddComponent<TroopLogic>();
            logic.Initialize(this, gameObject);

            gameObject.transform.position = pos.ToUnityVector();

            Rigidbody2D rb = gameObject.GetComponent<Rigidbody2D>();
            rb.mass = troopData.mass;

            SpriteRenderer sr = gameObject.GetComponent<SpriteRenderer>();
            gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
        }

        public static Troop FromSceneEntityInfo(SceneEntityInfo info)
        {
            Troop entity = new Troop(
                info.EntityId,
                info.ControllerId,
                info.TeamId,
                Position2D.FromProtoVector(info.Pos),
                info.Troop.TroopId
            );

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
            throw new System.NotImplementedException();
        }

        public override void onDestroy()
        {
            Destroy(this.gameObject);
        }
    }
}
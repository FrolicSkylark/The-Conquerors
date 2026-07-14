using TheConquerors.Client.Data;
using TheConquerors.Client.Data.Excel;
using TheConquerors.Client.Game.Enum;
using TheConquerors.Shared.Network;
using TheConquerors.Client.Game.World;

namespace TheConquerors.Client.Game.Entity
{
    public class Area : BaseEntity
    {
        public uint areaID { get; } = 0;
        public AreaData areaData { get; }

        public Area(uint entityId, uint controllerID, uint teamID, Position2D pos, uint areaID)
        {
            base.InitializeBase(entityId, controllerID, teamID, pos);
            this.entityType = EntityType.Area;
            this.areaID = areaID;
            this.areaData = GameData.areaDataMap[areaID];
            this.terrainType = areaData.terrainType;
        }

        public bool IsInRegion(Position2D pos)
        {
            // TODO: Switch case for each area type
            return true;
        }

        public override void onCreate()
        {
            throw new System.NotImplementedException();
        }

        public override void onDestroy()
        {
            CleanupBeforeDestroy();
            Destroy(this.gameObject);
        }

        public static Area FromSceneEntityInfo(SceneEntityInfo info)
        {
            Area entity = new Area(
                info.EntityId,
                info.ControllerId,
                info.TeamId,
                Position2D.FromProtoVector(info.Pos),
                info.Area.AreaId
            );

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
                Area = new SceneAreaInfo { AreaId = this.areaID }
            };

            foreach (var (k, v) in this.fightProps)
            {
                proto.FightPropMap[(uint)k] = v;
            }

            return proto;
        }
    }
}
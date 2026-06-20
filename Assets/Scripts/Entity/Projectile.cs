using TheConquerors.Client.Data;
using TheConquerors.Client.Data.Excel;
using TheConquerors.Client.Game.Enum;
using TheConquerors.Client.Game.World;
using TheConquerors.Shared.Network;

namespace TheConquerors.Client.Game.Entity
{
    public class Projectile : BaseEntity
    {
        public uint projectileID { get; } = 0;
        public ProjectileData projectileData { get; }

        public Projectile(uint entityId, uint controllerID, uint teamID, Position2D pos, uint buildingID) : base(entityId, controllerID, teamID, pos)
        {
            this.entityType = Enum.EntityType.PROJECTILE;
            this.projectileID = projectileID;
            this.projectileData = GameData.projectileDataMap[projectileID];
        }

        public static Projectile FromSceneEntityInfo(SceneEntityInfo info)
        {
            Projectile entity = new Projectile(
                info.EntityId,
                info.ControllerId,
                info.TeamId,
                Position2D.FromProtoVector(info.Pos),
                info.Projectile.ProjectileId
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
                Projectile = new SceneProjectileInfo { ProjectileId = this.projectileID }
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
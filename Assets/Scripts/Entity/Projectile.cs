using TheConquerors.Client.Data;
using TheConquerors.Client.Data.Excel;
using TheConquerors.Client.Game.Enum;
using TheConquerors.Client.Game.World;

namespace TheConquerors.Client.Game.Entity
{
    public class Projectile : BaseEntity
    {
        public int projectileID { get; } = 0;
        public ProjectileData projectileData { get; }

        public Projectile(int controllerID, int teamID, Position2D pos, int projectileID) : base(controllerID, teamID, pos)
        {
            this.entityType = EntityType.PROJECTILE;
            this.entityID = GameWorld.getNextEntityId(this.entityType);
            this.projectileID = projectileID;
            this.projectileData = GameData.projectileDataMap[projectileID];
        }
    }
}
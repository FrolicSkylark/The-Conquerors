using TheConquerors.Client.Data;
using TheConquerors.Client.Data.Excel;
using TheConquerors.Client.Game.Enum;
using TheConquerors.Client.Game.World;

namespace TheConquerors.Client.Game.Entity
{
    public class Area : BaseEntity
    {
        public int areaID { get; } = 0;
        public AreaData areaData { get; }

        public Area(int controllerID, int teamID, Position2D pos, int areaID) : base(controllerID, teamID, pos)
        {
            this.entityType = EntityType.AREA;
            this.entityID = GameWorld.getNextEntityId(this.entityType);
            this.areaID = areaID;
            this.areaData = GameData.areaDataMap[areaID];
        }

        public bool IsInRegion(Position2D pos)
        {
            // TODO: Switch case for each area type

            return true;
        }
    }
}
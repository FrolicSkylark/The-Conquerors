using TheConquerors.Client.Data;
using TheConquerors.Client.Data.Excel;
using TheConquerors.Client.Game.Enum;
using TheConquerors.Client.Game.World;

namespace TheConquerors.Client.Game.Entity
{
    public class Troop : BaseEntity
    {
        public int troopID { get; } = 0;
        public TroopData troopData { get; }

        public Troop(int controllerID, int teamID, Position2D pos, int troopID) : base(controllerID, teamID, pos)
        {
            this.entityType = EntityType.TROOP;
            this.entityID = GameWorld.getNextEntityId(this.entityType);
            this.troopID = troopID;
            this.troopData = GameData.troopDataMap[troopID];
        }
    }
}
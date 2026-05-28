using TheConquerors.Client.Data;
using TheConquerors.Client.Data.Excel;
using TheConquerors.Client.Game.Enum;

namespace TheConquerors.Client.Game.Entity
{
    public class Troop : BaseEntity
    {
        public int troopID { get; } = 0;
        public TroopData troopData { get; }

        public Troop(int controllerID, int teamID, int troopID) : base(controllerID, teamID)
        {
            this.entityType = EntityType.TROOP;
            this.troopID = troopID;
            this.troopData = GameData.troopDataMap[troopID];
        }
    }
}
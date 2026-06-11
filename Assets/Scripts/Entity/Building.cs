using TheConquerors.Client.Data;
using TheConquerors.Client.Data.Excel;
using TheConquerors.Client.Game.Enum;

namespace TheConquerors.Client.Game.Entity
{
    public class Building : BaseEntity
    {
        private int buildingID { get; } = 0;
        private BuildingData buildingData;

        public Building(int controllerID, int teamID, int buildingID) : base(controllerID, teamID)
        {
            this.entityType = EntityType.BUILDING;
            this.buildingID = buildingID;
            this.buildingData = GameData.buildingDataMap[buildingID];
            // TODO: Instantiate GO here to keep ref to it
        }
    }
}
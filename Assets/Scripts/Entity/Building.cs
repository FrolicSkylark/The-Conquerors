using UnityEngine;
using TheConquerors.Client.Data;
using TheConquerors.Client.Data.Excel;
using TheConquerors.Client.Game.Enum;
using TheConquerors.Client.Game.World;

namespace TheConquerors.Client.Game.Entity
{
    public class Building : BaseEntity
    {
        public int buildingID { get; } = 0;
        public BuildingData buildingData;

        public Building(int controllerID, int teamID, Position2D pos, int buildingID) : base(controllerID, teamID, pos)
        {
            this.entityType = EntityType.BUILDING;
            this.entityID = GameWorld.getNextEntityId(this.entityType);
            this.buildingID = buildingID;
            this.buildingData = GameData.buildingDataMap[buildingID];
            // TODO: Instantiate GO here to keep ref to it
            this.gameObject = Instantiate(Resources.Load<GameObject>(buildingData.prefabPath));
            gameObject.transform.position = pos.ToUnityVector();

            SpriteRenderer sr = gameObject.GetComponent<SpriteRenderer>();
            Vector2 spriteSize = sr.sprite.bounds.size;
            gameObject.transform.localScale = new Vector3(
                buildingData.dimensions[0] / spriteSize.x,
                buildingData.dimensions[1] / spriteSize.y,
                1f
            );
        }
    }
}
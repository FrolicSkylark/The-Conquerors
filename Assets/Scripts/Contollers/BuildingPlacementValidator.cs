using UnityEngine;
using TheConquerors.Client.Data.Excel;
using TheConquerors.Client.Data.Common;
using TheConquerors.Client.Game.World;
using TheConquerors.Client.Game.Entity;
using TheConquerors.Client.Game.Enum;
using TheConquerors.Shared.Network;

public static class BuildingPlacementValidator
{
    public static bool IsValidPlacement(BuildingData buildingData, Vector3 position, out Retcode failReason)
    {
        failReason = Retcode.Success;

        if (buildingData == null)
        {
            failReason = Retcode.InternalServerError;
            return false;
        }

        if (buildingData.isPlayerCannotBuild)
        {
            failReason = Retcode.InvalidPlacementTerrain;
            return false;
        }

        if (!ValidateFootprint(buildingData, position, out failReason, out bool hasResourceTile))
            return false;

        if (buildingData.buildingType == BuildingType.RESOURCE && !hasResourceTile)
        {
            failReason = Retcode.InvalidPlacementTerrain;
            return false;
        }

        if (!MeetsPlacementRequirements(buildingData, position))
        {
            failReason = Retcode.InvalidPlacementRadius;
            return false;
        }

        return true;
    }

    private static bool ValidateFootprint(BuildingData buildingData, Vector3 position, out Retcode failReason, out bool hasResourceTile)
    {
        failReason = Retcode.Success;
        hasResourceTile = false;

        int width = buildingData.dimensions[0];
        int height = buildingData.dimensions[1];

        int anchorX = Mathf.RoundToInt(position.x / ClientGameConstants.TILE_SIZE);
        int anchorY = Mathf.RoundToInt(Mathf.Abs(position.y) / ClientGameConstants.TILE_SIZE);

        BuildingFootprintUtils.GetFootprintBounds(
            anchorX,
            anchorY,
            width,
            height,
            out int minX,
            out int maxX,
            out int minY,
            out int maxY
        );

        if (minX < 0 || minY < 0 || maxX >= MapController.mapWorldWidth || maxY >= MapController.mapWorldHeight)
        {
            failReason = Retcode.InvalidPlacementBounds;
            return false;
        }

        for (int x = minX; x <= maxX; x++)
        {
            for (int y = minY; y <= maxY; y++)
            {
                TileData tileData = MapController.GetTileData(x, y);

                if (tileData == null)
                {
                    failReason = Retcode.InvalidPlacementBounds;
                    return false;
                }

                if (tileData.blockedByBuilding)
                {
                    failReason = Retcode.InvalidPlacementOverlap;
                    return false;
                }

                if (!buildingData.terrainType.isValidPosition(tileData))
                {
                    failReason = Retcode.InvalidPlacementTerrain;
                    return false;
                }

                if (tileData.symbol == 'C')
                {
                    hasResourceTile = true;
                }
            }
        }

        return true;
    }

    private static bool MeetsPlacementRequirements(BuildingData buildingData, Vector3 position)
    {
        PlacementRequirementsData req = buildingData.placementRequirements;

        if (req == null)
            return true;

        if (req.radius <= 0 || req.types == null || req.types.Count == 0)
            return true;

        if (GameClientManager.client?.session?.player == null)
            return false;

        uint myControllerId = GameClientManager.client.session.player.controllerId;
        uint myTeamId = GameClientManager.client.session.player.teamId;

        foreach (BaseEntity entity in GameWorld.entities.Values)
        {
            if (entity == null)
                continue;

            if (!IsValidNearbyEntity(entity, req, myControllerId, myTeamId))
                continue;

            float distance = UnityEngine.Vector2.Distance(position, entity.transform.position);
            if (distance <= req.radius)
                return true;
        }

        return false;
    }

    private static bool IsValidNearbyEntity(
        BaseEntity entity,
        PlacementRequirementsData req,
        uint myControllerId,
        uint myTeamId)
    {
        if (!req.types.Contains((TheConquerors.Shared.Network.EntityType)entity.entityType))
            return false;

        if (!MatchesTargetGroup(entity, req.targetGroupType, myControllerId, myTeamId))
            return false;

        return true;
    }

    private static bool MatchesTargetGroup(
        BaseEntity entity,
        TargetGroupType targetGroupType,
        uint myControllerId,
        uint myTeamId)
    {
        switch (targetGroupType)
        {
            case TargetGroupType.Self:
                return entity.controllerID == myControllerId;

            case TargetGroupType.Team:
                return entity.teamID == myTeamId;

            case TargetGroupType.Enemy:
                return entity.teamID != myTeamId;

            default:
                return false;
        }
    }

    public static class BuildingFootprintUtils
    {
        public static void GetFootprintBounds(
            int anchorX,
            int anchorY,
            int width,
            int height,
            out int minX,
            out int maxX,
            out int minY,
            out int maxY)
        {
            int minOffsetX = -((width - 1) / 2);
            int maxOffsetX = width / 2;

            int minOffsetY = -((height - 1) / 2);
            int maxOffsetY = height / 2;

            minX = anchorX + minOffsetX;
            maxX = anchorX + maxOffsetX;
            minY = anchorY + minOffsetY;
            maxY = anchorY + maxOffsetY;
        }
    }

}

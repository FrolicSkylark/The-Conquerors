using UnityEngine;
using TheConquerors.Client.Game.Entity;
using TheConquerors.Shared.Network;
using System.Collections.Generic;

public class Utils
{
    public static bool validateTarget(
        BaseEntity myself,
        BaseEntity target,
        TargetGroupType targetGroupType,
        List<TheConquerors.Client.Game.Enum.TerrainType> mytargetType)
    {
        if (myself == null || target == null ||
            targetGroupType == TargetGroupType.TargetTypeInvalid ||
            mytargetType == null)
        {
            return false;
        }

        // Cannot target projectiles or area entities
        if (target.entityType == EntityType.Area || target.entityType == EntityType.Projectile) return false;

        // Check if the target terrain type is allowed
        if (!mytargetType.Contains(target.terrainType)) return false;

        switch (targetGroupType)
        {
            case TargetGroupType.Self:
                return myself.entityID == target.entityID;

            case TargetGroupType.Team:
                return myself.teamID == target.teamID;

            case TargetGroupType.Enemy:
                return myself.teamID != target.teamID;

            default:
                return false;
        }
    }

    public static bool MatchesTargetGroup(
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
}
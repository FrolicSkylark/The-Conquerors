using System.Collections.Generic;
using TheConquerors.Client.Game.Enum;
using TheConquerors.Shared.Network;

namespace TheConquerors.Client.Game.Skill
{
    public class Ability
    {
        private int abilityID { get; } = 0;
        private AbilityType type { get; } = AbilityType.Invalid;
        private float cost { get; } = 0f;
        private float cooldown { get; set; } = 0f;
        private AbilityLimitType limitType { get; } = AbilityLimitType.Invalid;
        private List<Enum.TerrainType> targetRequirement = new();

        void startTimer()
        {

        }

        void doEffect()
        {
            // TODO: Read from resource list
        }
    }
}
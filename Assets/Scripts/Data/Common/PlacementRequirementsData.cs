using System.Collections.Generic;
using TheConquerors.Shared.Network;

namespace TheConquerors.Client.Data.Common
{
    public record PlacementRequirementsData
    {
        public List<EntityType> types { get; set; } = new();
        public TargetGroupType targetGroupType { get; set; } = default;
        public uint radius { get; set; } = 0;
    }
}
using System.Collections.Generic;
using TheConquerors.Client.Game.Enum;

namespace TheConquerors.Client.Data.Excel
{
    public record AreaData
    {
        public int id { get; } = 0;
        public string name { get; } = "";
        public AreaType areaType { get; } = default;
        public float speed { get; } = 0f;
        public float damage { get; } = 0f;
        public TerrainType terrainType { get; } = default;
        public List<TerrainType> targetType { get; } = new();
        public TargetGroupType targetGroupType { get; } = default;
    }
}
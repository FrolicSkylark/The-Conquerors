using System.Collections.Generic;
using TheConquerors.Client.Game.Enum;

namespace TheConquerors.Client.Data.Excel
{
    public record TroopData
    {
        public int id { get; }
        public string name { get; } = "";
        public float hp { get; }
        public float cost { get; }
        public float speed { get; }
        public float damage { get; }
        public TerrainType terrainType { get; }
        public List<TerrainType> targetType { get; } = new();
        public TargetGroupType targetGroupType { get; }
    }
}
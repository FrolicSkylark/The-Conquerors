using System.Collections.Generic;
using TheConquerors.Client.Data.Common;
using TheConquerors.Client.Game.Enum;

namespace TheConquerors.Client.Data.Excel
{
    public record BuildingData
    {
        public int id { get; } = 0;
        public string name { get; } = "";
        public BuildingType buildingType { get; } = default;
        public float hp { get; } = 0f;
        public float cost { get; } = 0f;
        public TerrainType terrainType { get; } = default;
        public int damagePerLevel { get; } = 0;
        public List<int> spawnables { get; } = new();
        public List<ResourceData> resources { get; } = new();
        public int healPerLevel { get; } = 0;
        public List<TerrainType> targetType { get; } = new();
        public TargetGroupType targetGroupType { get; } = default;
        public TroopType troopType { get; } = default;
        public int maxCapIncreasePerLevel { get; } = 0;
    }
}
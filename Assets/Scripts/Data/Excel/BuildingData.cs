using System.Collections.Generic;
using TheConquerors.Client.Data.Common;
using TheConquerors.Client.Game.Enum;

namespace TheConquerors.Client.Data.Excel
{
    public record BuildingData : BaseExcel
    {
        public string name { get; set; } = "";
        public BuildingType buildingType { get; set; } = default;
        public float hp { get; set; } = 0f;
        public float cost { get; set; } = 0f;
        public TerrainType terrainType { get; set; } = default;
        public int damagePerLevel { get; set; } = 0;
        public List<int> spawnables { get; set; } = new();
        public List<ResourceData> resources { get; set; } = new();
        public int healPerLevel { get; set; } = 0;
        public List<TerrainType> targetType { get; set; } = new();
        public TargetGroupType targetGroupType { get; set; } = default;
        public TroopType troopType { get; set; } = default;
        public List<char> invalidTile { get; set; } = new();
        public int maxCapIncreasePerLevel { get; set; } = 0;
        public string prefabPath { get; set; } = "Prefabs/Default";
    }
}
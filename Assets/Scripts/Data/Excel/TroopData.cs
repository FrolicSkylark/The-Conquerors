using System.Collections.Generic;
using TheConquerors.Client.Game.Enum;

namespace TheConquerors.Client.Data.Excel
{
    public record TroopData : BaseExcel
    {
        public string name { get; set; } = "";
        public float hp { get; set; }
        public float cost { get; set; }
        public float speed { get; set; }
        public float steeringSpeed { get; set; }
        public float damage { get; set; }
        public float range { get; set; }
        public float trainingTime { get; set; }
        public TerrainType terrainType { get; set; }
        public List<TerrainType> targetType { get; set; } = new();
        public TargetGroupType targetGroupType { get; set; }
        public List<char> invalidTile { get; set; } = new();
        public string prefabPath { get; set; } = "";
    }
}
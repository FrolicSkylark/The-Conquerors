using System.Collections.Generic;
using TheConquerors.Client.Data.Common;
using TheConquerors.Client.Game.Enum;

namespace TheConquerors.Client.Data.Excel
{
    public record MapData : BaseExcel
    {
        public string name { get; set; } = "";
        public string fileName { get; set; } = "";
        public float camPosX { get; set; } = 0;
        public float camPosY { get; set; } = 0;
        public List<InitialSpawnData> initialSpawns { get; set; } = new();
    }
}
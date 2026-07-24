using System.Collections.Generic;
using TheConquerors.Client.Data.Common;
using TheConquerors.Client.Game.Enum;

namespace TheConquerors.Client.Data.Excel
{
    public record MapData : BaseExcel
    {
        public string name { get; set; } = "";
        public string fileName { get; set; } = "";
        public List<PlayerSpawnData> playerSpawns { get; set; } = new();
        public List<InitialSpawnData> initialSpawns { get; set; } = new();
        public string spritePath { get; set; } = "";
    }
}
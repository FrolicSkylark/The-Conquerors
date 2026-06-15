using TheConquerors.Client.Game.Enum;

namespace TheConquerors.Client.Data.Common
{
    public record InitialSpawnData
    {
        public uint resourceId { get; set; }
        public EntityType entityType { get; set; } = default;
        public int offsetX { get; set; }
        public int offsetY { get; set; }
    }
}
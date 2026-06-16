using TheConquerors.Client.Game.Enum;

namespace TheConquerors.Client.Data.Common
{
    public record ResourceData
    {
        public ResourceType resourceType { get; set; } = default;
        public int amountPerLevel { get; set; } = 0;
    }
}
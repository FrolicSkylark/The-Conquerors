using TheConquerors.Client.Game.Enum;

namespace TheConquerors.Client.Data.Common
{
    public record ResourceData
    {
        public ResourceType resourceType { get; } = default;
        public int amountPerLevel { get; } = 0;
    }
}
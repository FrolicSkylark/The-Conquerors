using TheConquerors.Shared.Network;

namespace TheConquerors.Client.Data.Common
{
    public record ResourceData
    {
        public PlayerPropType resourceType { get; set; } = default;
        public int amountPerLevel { get; set; } = 0;
    }
}
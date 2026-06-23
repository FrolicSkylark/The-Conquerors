using TheConquerors.Client.Network;
using TheConquerors.Client.Game.World;
using System.Collections.Generic;
using TheConquerors.Client.Game.Enum;

public class WorldPlayer
{
    public uint controllerId;
    public string playerName = "";
    public GameSession session; // Only set for local player
    public Position2D pos = Position2D.ZERO;
    public Dictionary<ResourceType, uint> currentResources = new();
    public bool IsLocalPlayer => session != null;

    public WorldPlayer(uint controllerId, string playerName)
    {
        this.controllerId = controllerId;
        this.playerName = playerName;
    }

    public uint GetPlayerId()
    {
        return session != null ? session.playerId : 0;
    }

    public void UpdateResource(Dictionary<uint, uint> propMap)
    {
        foreach (uint key in propMap.Keys)
        {
            currentResources[(ResourceType)key] = propMap[key];
        }
    }

    public bool IsCanAfford(ResourceType type, uint amount)
    {
        if (currentResources[type] >= amount) return true;
        else return false;
    }

}
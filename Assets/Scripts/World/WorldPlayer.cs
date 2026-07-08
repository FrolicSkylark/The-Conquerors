using TheConquerors.Client.Network;
using TheConquerors.Client.Game.World;
using System.Collections.Generic;
using TheConquerors.Shared.Network;

public class WorldPlayer
{
    public uint controllerId;
    public string playerName = "";
    public uint teamId;
    public GameSession session; // Only set for local player
    public Position2D pos = Position2D.ZERO;
    public Dictionary<PlayerPropType, uint> currentResources = new();
    public bool IsLocalPlayer => session != null;
    public uint aiControllerId = 0; // 0 is default, means no need calculate for server AI

    public WorldPlayer(uint controllerId, string playerName, uint teamId)
    {
        this.controllerId = controllerId;
        this.playerName = playerName;
        this.teamId = teamId;
    }

    public uint GetPlayerId()
    {
        return session != null ? session.playerId : 0;
    }

    public void UpdateResource(Dictionary<uint, uint> propMap)
    {
        foreach (uint key in propMap.Keys)
        {
            currentResources[(PlayerPropType)key] = propMap[key];
        }
    }

    public bool IsCanAfford(PlayerPropType type, uint amount)
    {
        if (currentResources[type] >= amount) return true;
        else return false;
    }

}
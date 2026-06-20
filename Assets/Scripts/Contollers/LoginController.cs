using TheConquerors.Client.Network;
using TheConquerors.Shared.Network;
using UnityEditor.PackageManager;
using UnityEngine;

public class LobbyController : MonoBehaviour
{
    public bool login = false;
    public bool start = false;

    public void Login()
    {
        GameClient client = GameClientManager.client;
        if (client == null)
        {
            Debug.Log("[LobbyController] Game client isn't initialised!");
            return;
        }

        client.SendPacket(new PlayerLoginReq { PlayerName = "Pot" });
        Debug.Log("[LobbyController] Sent a player login request!");
    }

    public void Update()
    {
        if (login)
        {
            login = false;
            Login();
        }

        if (start)
        {
            start = false; // Prevent it from running again
            GameClientManager.client.SendPacket(new CreateSceneReq { MapId = ClientGameConstants.MAP_ID });
            Debug.Log("[LobbyController] Sent a create scene request!");
        }
    }
}
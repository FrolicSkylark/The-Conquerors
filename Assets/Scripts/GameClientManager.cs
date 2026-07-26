using System;
using UnityEngine;
using TheConquerors.Client.Network;
using TheConquerors.Shared.Network;
using TheConquerors.Client.Game.World;
using UnityEngine.SceneManagement;
using TheConquerors.Client.Data.Excel;

public class GameClientManager : MonoBehaviour
{
    private static GameClientManager instance;
    public static GameClient client;

    private readonly TimeSpan worldTickInterval = TimeSpan.FromMilliseconds(100);
    private DateTime nextWorldTick;

    private static bool isDisconnecting = false;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        ServerConfig config = ServerConfigLoader.Load();

        client = new GameClient(
            config.serverIp,
            config.serverPort
        );

        nextWorldTick = DateTime.UtcNow + worldTickInterval;

        Debug.Log("Persistent client manager created.");
    }

    private void Update()
    {
        if (client == null) return;

        client.Poll();

        if (DateTime.UtcNow >= nextWorldTick)
        {
            client.SendPacket(new PingReq());

            if (client?.session != null && client.session.worldId != 0)
            {
                GameWorld.OnTick();
            }

            nextWorldTick += worldTickInterval;
        }

        if (DebugConstants.IS_CHECK_TIMEOUT) CheckTimeout();
    }

    private void CheckTimeout()
    {
        if (isDisconnecting) return;
        if (client?.session == null) return;

        ulong nowMs = (ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        ulong elapsedMs = nowMs - client.session.lastPingMs;

        if (elapsedMs > ClientGameConstants.PING_TIME_OUT_MS)
        {
            Debug.LogError($"Ping timeout detected. Last PingRsp was {elapsedMs}ms ago.");
            HandleDisconnected();
        }
    }

    public static void HandleDisconnected()
    {
        if (isDisconnecting) return;
        isDisconnecting = true;

        Debug.LogError("Disconnected from server. Restarting game.");

        client?.Stop();
        client = null;

        if (PopUpManager.Instance != null)
        {
            PopUpManager.Instance.ShowWarningString("You have been disconnected from server. Please restart game!");
        }

        SceneManager.LoadScene("Lobby");
    }

    private void OnApplicationQuit()
    {
        client?.Stop();
    }
}
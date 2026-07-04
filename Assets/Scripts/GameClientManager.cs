using System;
using UnityEngine;
using TheConquerors.Client.Network;
using TheConquerors.Client.Game.World;

public class GameClientManager : MonoBehaviour
{
    private static GameClientManager instance;
    public static GameClient client;

    private readonly TimeSpan worldTickInterval = TimeSpan.FromMilliseconds(100);
    private DateTime nextWorldTick;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        client = new GameClient(9050);
        Debug.Log("Persistent client manager created.");
    }


    private void Update()
    {
        client?.Poll();

        if (DateTime.UtcNow >= nextWorldTick)
        {
            if (client.session.worldId != 0) GameWorld.OnTick();
            nextWorldTick += worldTickInterval;
        }
    }

    private void OnApplicationQuit()
    {
        client?.Stop();
    }
}

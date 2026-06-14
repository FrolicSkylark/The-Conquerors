using TheConquerors.Client.Network;
using UnityEngine;

public class GameClientManager : MonoBehaviour
{
    private static GameClientManager instance;
    public static GameClient client;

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
    }

    private void OnApplicationQuit()
    {
        client?.Stop();
    }
}

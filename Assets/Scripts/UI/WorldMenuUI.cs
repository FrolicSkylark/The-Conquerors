using UnityEngine;
using UnityEngine.UIElements;
using TheConquerors.Shared.Network;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(UIDocument))]
public class WorldMenuUI : MonoBehaviour
{
    private UIDocument uiDocument;
    private Button CreateWorldButton;
    private Button JoinWorldButton;
    private Button SinglePlayerButton;

    private void OnEnable()
    {
        uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;
        CreateWorldButton = root.Q<Button>("CreateWorldButton");
        JoinWorldButton = root.Q<Button>("JoinWorldButton");
        SinglePlayerButton = root.Q<Button>("SinglePlayerButton");

        if (CreateWorldButton != null)
        {
            CreateWorldButton.clicked += OnCreateWorldButtonClicked;
        }

        if (JoinWorldButton != null)
        {
            JoinWorldButton.clicked += () => SceneManager.LoadScene("JoinWorld");
        }

        if (SinglePlayerButton != null)
        {
            SinglePlayerButton.clicked += OnSinglePlayerButtonClicked;
        }
    }

    private void OnDisable()
    {
        if (CreateWorldButton != null)
        {
            CreateWorldButton.clicked -= OnCreateWorldButtonClicked;
        }

        if (JoinWorldButton != null)
        {
            JoinWorldButton.clicked -= () => SceneManager.LoadScene("JoinWorld");
        }

        if (SinglePlayerButton != null)
        {
            SinglePlayerButton.clicked -= OnSinglePlayerButtonClicked;
        }
    }

    private void OnSinglePlayerButtonClicked()
    {
        // Send the packet to PacketRouter
        GameClientManager.client.SendPacket(new CreateSceneReq
        {
            MapId = ClientGameConstants.MAP_ID,
            GameModeType = GameModeType.OneVOne
        });
    }

    // TODO : ADD CREATE MULTIPLAYER WORLD BUTTON FUNCTIONALITY
    private void OnCreateWorldButtonClicked()
    {
        GameClientManager.client.SendPacket(new CreateSceneReq
        {
            MapId = ClientGameConstants.MAP_ID,
            GameModeType = GameModeType.OneVOne
        });
    }

    public static void OnJoinWorldButtonClicked()
    {
        SceneManager.LoadScene("JoinWorld");
    }
}
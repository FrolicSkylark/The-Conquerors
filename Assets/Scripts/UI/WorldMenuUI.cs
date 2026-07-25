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
        // {
        //     ClientGameConstants.IS_AI_MODE = true;
        //     GameClientManager.client.SendPacket(new CreateSceneReq
        //     {
        //         MapId = ClientGameConstants.MAP_ID,
        //         GameModeType = GameModeType.OneVOne,
        //         AiId = ClientGameConstants.AI_ID
        //     });
    }

    private void OnCreateWorldButtonClicked()
    {
        GameClientManager.client.SendPacket(new CreateSceneReq
        {
            MapId = ClientGameConstants.MAP_ID,
            GameModeType = GameModeType.OneVOne,
            AiId = 0
        });
    }

    public static void OnJoinWorldButtonClicked()
    {
        SceneManager.LoadScene("JoinWorld");
    }
}
using UnityEngine;
using UnityEngine.UIElements;
using TheConquerors.Shared.Network;

[RequireComponent(typeof(UIDocument))]
public class MainMenuUI : MonoBehaviour
{
    private UIDocument uiDocument;
    private TextField nameInputField;
    private TextField worldIdInputField;
    private Button CreateWorldButton;
    private Button JoinWorldButton;
    private Button SinglePlayerButton;

    private void OnEnable()
    {
        uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;
        nameInputField = root.Q<TextField>("Username");
        worldIdInputField = root.Q<TextField>("WorldId");
        CreateWorldButton = root.Q<Button>("CreateWorldButton");
        JoinWorldButton = root.Q<Button>("JoinWorldButton");
        SinglePlayerButton = root.Q<Button>("SinglePlayerButton");

        if (CreateWorldButton != null)
        {
            CreateWorldButton.clicked += OnCreateWorldButtonClicked;
        }

        if (SinglePlayerButton != null)
        {
            SinglePlayerButton.clicked += OnSinglePlayerButtonClicked;
        }

        if (JoinWorldButton != null)
        {
            JoinWorldButton.clicked += OnJoinWorldButtonClicked;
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
            JoinWorldButton.clicked -= OnJoinWorldButtonClicked;
        }

        if (SinglePlayerButton != null)
        {
            SinglePlayerButton.clicked -= OnSinglePlayerButtonClicked;
        }
    }

    private void OnSinglePlayerButtonClicked()
    {
        string typedName = nameInputField.value;
        string typedWorldId = worldIdInputField.value;

        IsNameValid(typedName);
        IsWorldIdValid(typedWorldId);

        // Send the packet to PacketRouter
        GameClientManager.client.SendPacket(new PlayerLoginReq
        {
            // TODO : Add WorldId to the PlayerLoginReq message
            PlayerName = typedName,
            //WorldId = typedWorldId
        });
    }

    // TODO : ADD CREATE MULTIPLAYER WORLD BUTTON FUNCTIONALITY
    private void OnCreateWorldButtonClicked()
    {
        string typedName = nameInputField.value;
        string typedWorldId = worldIdInputField.value;

        IsNameValid(typedName);
        IsWorldIdValid(typedWorldId);

        // // Send the packet to PacketRouter
        // GameClientManager.client.SendPacket(new PlayerLoginReq
        // {
        //     PlayerName = typedName
        // });
    }

    //TODO : ADD JOIN MULTIPLAYER WORLD BUTTON FUNCTIONALITY
    private void OnJoinWorldButtonClicked()
    {
        string typedName = nameInputField.value;
        string typedWorldId = worldIdInputField.value;

        IsNameValid(typedName);
        IsWorldIdValid(typedWorldId);

        // // Send the packet to PacketRouter
        // GameClientManager.client.SendPacket(new PlayerLoginReq
        // {
        //     PlayerName = typedName,
        //     WorldId = typedWorldId
        // });
    }


    private bool IsNameValid(string typedName)
    {
        if (string.IsNullOrWhiteSpace(typedName) || typedName.Length > 10)
        {
            PopUpManager.Instance.ShowWarning(Retcode.InvalidUsername);
            return false;
        }
        return true;
    }

    private bool IsWorldIdValid(string typedWorldId)
    {
        if (!int.TryParse(typedWorldId, out int worldId) || worldId <= 0 || worldId >= 1000)
        {
            PopUpManager.Instance.ShowWarning(Retcode.InvalidWorldId);
            return false;
        }
        return true;
    }
}
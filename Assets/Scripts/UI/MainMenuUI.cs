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
        // Read the text from the box
        string typedName = nameInputField.value;
        string typedWorldId = worldIdInputField.value;

        // Don't start with a blank name
        if (string.IsNullOrWhiteSpace(typedName) || typedName.Length > 10)
        {
            Debug.LogWarning("Player tried to create a world without a name or with a name that is too long!");
            PopUpManager.Instance.ShowWarning(Retcode.NoUsername);
            return;
        }

        // Don't start with a blank world ID or negative world ID or non-integer world ID
        if (!int.TryParse(worldIdInputField.value, out int worldId) || worldId <= 0 || worldId >= 1000)
        {
            Debug.LogWarning("Player tried to create a world with an invalid world ID!");
            PopUpManager.Instance.ShowWarning(Retcode.NoWorldId);
            return;
        }

        Debug.Log($"Creating world as: {typedName}");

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
        // // Read the text from the box
        // string typedName = nameInputField.value;
        // string typedWorldId = worldIdInputField.value;

        // // Don't start with a blank name
        // if (string.IsNullOrWhiteSpace(typedName))
        // {
        //     Debug.LogWarning("Player tried to create a world without a name!");
        //     PopUpManager.Instance.ShowWarning(Retcode.NoUsername);
        //     return;
        // }

        // // Don't start with a blank world ID
        // if (string.IsNullOrWhiteSpace(typedWorldId))
        // {
        //     Debug.LogWarning("Player tried to create a world without a world ID!");
        //     PopUpManager.Instance.ShowWarning(Retcode.NoWorldId);
        //     return;
        // }

        // Debug.Log($"Creating world as: {typedName}");

        // // Send the packet to PacketRouter
        // GameClientManager.client.SendPacket(new PlayerLoginReq
        // {
        //     PlayerName = typedName
        // });
    }

    //TODO : ADD JOIN MULTIPLAYER WORLD BUTTON FUNCTIONALITY
    private void OnJoinWorldButtonClicked()
    {
        // string typedName = nameInputField.value;
        // string typedWorldId = worldIdInputField.value;

        // // Don't start with a blank name
        // if (string.IsNullOrWhiteSpace(typedName))
        // {
        //     Debug.LogWarning("Player tried to join a world without a name!");
        //     PopUpManager.Instance.ShowWarning(Retcode.NoUsername);
        //     return;
        // }

        // // Don't start with a blank world ID
        // if (string.IsNullOrWhiteSpace(typedWorldId))
        // {
        //     Debug.LogWarning("Player tried to join a world without a world ID!");
        //     PopUpManager.Instance.ShowWarning(Retcode.NoWorldId);
        //     return;
        // }

        // // Send the packet to PacketRouter
        // GameClientManager.client.SendPacket(new PlayerLoginReq
        // {
        //     PlayerName = typedName,
        //     WorldId = typedWorldId
        // });
    }
}
using UnityEngine;
using UnityEngine.UIElements;
using TheConquerors.Shared.Network;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(UIDocument))]
public class JoinWorldUI : MonoBehaviour
{
    private UIDocument uiDocument;
    private TextField nameInputField;
    private TextField worldIdInputField;
    private Button JoinButton;

    private void OnEnable()
    {
        uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;
        worldIdInputField = root.Q<TextField>("WorldId");
        JoinButton = root.Q<Button>("JoinButton");

        if (JoinButton != null)
        {
            JoinButton.clicked += OnJoinButtonClicked;
        }
    }

    private void OnDisable()
    {
        if (JoinButton != null)
        {
            JoinButton.clicked -= OnJoinButtonClicked;
        }
    }

    private void OnJoinButtonClicked()
    {
        // Read the text from the box
        string typedWorldId = worldIdInputField.value;

        // Don't start with a blank world ID or negative world ID or non-integer world ID
        if (!int.TryParse(worldIdInputField.value, out int worldId) || worldId <= 0 || worldId >= 1000)
        {
            Debug.LogWarning("Player tried to create a world with an invalid world ID!");
            PopUpManager.Instance.ShowWarning(Retcode.NoWorldId);
            return;
        }

        Debug.Log($"Joining world: {worldId}");

        // Send the packet to PacketRouter
        GameClientManager.client.SendPacket(new PlayerLoginReq
        {
            // TODO : Add WorldId to the PlayerLoginReq message
        });

        // TODO : Add functionality to join a world with the given world ID
    }
}
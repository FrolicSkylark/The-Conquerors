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
        if (!uint.TryParse(worldIdInputField.value, out uint worldId) || worldId <= 0 || worldId >= 1000)
        {
            PopUpManager.Instance.ShowWarning(Retcode.InvalidWorldId);
            return;
        }

        // Send the packet to PacketRouter
        GameClientManager.client.SendPacket(new JoinSceneReq
        {
            WorldId = worldId
        });
    }
}
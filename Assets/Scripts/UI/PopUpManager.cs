using UnityEngine;
using UnityEngine.UIElements;
using TheConquerors.Shared.Network;
using System.Collections;

[RequireComponent(typeof(UIDocument))]
public class PopUpManager : MonoBehaviour
{
    public static PopUpManager Instance { get; private set; }

    private UIDocument uiDocument;
    private VisualElement PopUpPanel;
    private Label WarningText;
    private Coroutine activeTimer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;
        PopUpPanel = root.Q<VisualElement>("PopupContainer");
        WarningText = root.Q<Label>("WarningLabel");
        HideWarning();
    }

    private IEnumerator AutoCloseTimer()
    {
        yield return new WaitForSeconds(1f);
        HideWarning();
    }

    public void ShowWarning(Retcode serverCode)
    {
        if (PopUpPanel == null || WarningText == null) return;

        string message = TranslateRetCode(serverCode);
        WarningText.text = message;
        PopUpPanel.style.display = DisplayStyle.Flex;

        if (activeTimer != null)
        {
            StopCoroutine(activeTimer);
        }

        activeTimer = StartCoroutine(AutoCloseTimer());
    }

    public void ShowWarningString(string message)
    {
        if (PopUpPanel == null || WarningText == null) return;

        WarningText.text = message;
        PopUpPanel.style.display = DisplayStyle.Flex;

        if (activeTimer != null)
        {
            StopCoroutine(activeTimer);
        }

        activeTimer = StartCoroutine(AutoCloseTimer());
    }

    public void HideWarning()
    {
        PopUpPanel.style.display = DisplayStyle.None;

        if (activeTimer != null)
        {
            StopCoroutine(activeTimer);
            activeTimer = null;
        }
    }

    private string TranslateRetCode(Retcode code)
    {
        switch (code)
        {
            case Retcode.InternalServerError:
                return "Internal Server Error!";

            case Retcode.InvalidUsername:
                return "Please enter username with 10 or less characters!";

            case Retcode.InvalidWorldId:
                return "Please enter a positive integer world ID lower than 1000!";

            case Retcode.WorldNotExist:
                return "WorldID cannot be found in the server!";

            case Retcode.WorldFull:
                return "The world you are trying to join is full!";

            case Retcode.AiIdNotFound:
                return "The AI you tried to play against cannot be found!";

            case Retcode.MapIdNotFound:
                return "The map you tried to play cannot be found!";

            case Retcode.InvalidGameModeType:
                return "The game mode you tried to play cannot be found!";

            case Retcode.InsufficientResource:
                return "Insufficient Resources!";

            case Retcode.InvalidPlacementOverlap:
                return "Cannot occupy another building's tile!";

            case Retcode.InvalidPlacementBounds:
                return "This is out of bounds!";

            case Retcode.InvalidPlacementTerrain:
                return "This building can not be placed there!";

            case Retcode.InvalidPlacementRadius:
                return "Building is too far from a valid entity!";

            case Retcode.TroopNotFound:
                return "Server can't find the troop you tried to train!";

            default:
                return $"Unknown Error: {code}";
        }
    }
}
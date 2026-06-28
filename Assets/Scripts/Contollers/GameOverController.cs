using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using TheConquerors.Shared.Network;

public class GameOverController : MonoBehaviour
{
    private UIDocument uiDocument;
    private VisualElement Background;
    private Label GameOverText;
    private Button MainMenu;
    private bool isVictory = false;

    public void SetResult(bool wonGame)
    {
        this.isVictory = wonGame;
    }

    private void OnEnable()
    {
        uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;
        Background = root.Q<VisualElement>("Background");
        GameOverText = root.Q<Label>("GameOverLabel");
        MainMenu = root.Q<Button>("MainMenuButton");

        if (MainMenu != null)
        {
            MainMenu.clicked += OnMainMenuClicked;
        }

        if (GameOverText != null)
        {
            if (isVictory)
            {
                GameOverText.text = "VICTORY";
                GameOverText.style.color = new StyleColor(Color.green);
            }
            else
            {
                GameOverText.text = "DEFEAT";
                GameOverText.style.color = new StyleColor(Color.red);
            }
        }
    }

    private void OnDisable()
    {
        if (MainMenu != null)
        {
            MainMenu.clicked -= OnMainMenuClicked;
        }
    }

    private void OnMainMenuClicked()
    {
        Debug.Log("Cleaning up network and loading Main Menu...");

        // THE MULTIPLAYER CLEANUP:
        // Clear your local session data
        if (GameClientManager.client != null)
        {
            GameClientManager.client.session.player = null;
        }

        SceneManager.LoadScene("Lobby");
    }
}
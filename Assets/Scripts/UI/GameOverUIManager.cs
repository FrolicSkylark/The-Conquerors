using UnityEngine;
using TheConquerors.Shared.Network;

public class GameOverUI : MonoBehaviour
{
    public GameObject gameOverScreen;
    public bool WinGame;


    private void OnEnable()
    {
        GameManager.OnBaseDestroyed += HandleGameOver;
    }

    private void OnDisable()
    {
        GameManager.OnBaseDestroyed -= HandleGameOver;
    }

    private void HandleGameOver(uint winnerTeamId)
    {
        uint myLocalTeamId = GameClientManager.client.session.player.teamId;
        bool didIWin = (winnerTeamId == myLocalTeamId);

        GameOverController controller = gameOverScreen.GetComponent<GameOverController>();
        if (controller != null) controller.SetResult(didIWin);
        gameOverScreen.SetActive(true);
    }
}
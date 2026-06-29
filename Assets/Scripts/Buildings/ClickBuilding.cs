using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TheConquerors.Client.Game.Entity;
using TheConquerors.Client.Game.World;

public class ClickBuilding : MonoBehaviour
{
    private Camera mainCamera;

    private void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;
    }

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            Vector2 mousePosition = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);
            GameObject ui = GameObject.Find("TroopsMenu");
            TroopsMenuUI menu = ui.GetComponent<TroopsMenuUI>();

            if (hit.collider != null)
            {
                BuildingView clickedBuilding = hit.collider.gameObject.GetComponent<BuildingView>();
                uint myLocalTeamId = GameClientManager.client.session.player.teamId;
                BaseEntity clickedEntity = hit.collider.gameObject.GetComponent<BaseEntity>();

                if (clickedBuilding.buildingEntityId != 0 && clickedEntity.teamID == myLocalTeamId)
                {
                    menu.ShowBuildingMenu(clickedBuilding.buildingEntityId);
                    return;
                }
            }

            menu.HideBuildingMenu();
        }
    }
}

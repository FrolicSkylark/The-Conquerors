using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TheConquerors.Client.Game.Entity;
using TheConquerors.Client.Game.World;
using TheConquerors.Shared.Network;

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
            Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector3.zero);
            GameObject ui = GameObject.Find("TroopsMenu");
            TroopsMenuUI menu = ui.GetComponent<TroopsMenuUI>();

            if (hit.collider != null)
            {
                BuildingView clickedBuilding = hit.collider.gameObject.GetComponent<BuildingView>();
                uint myLocalTeamId = GameClientManager.client.session.player.teamId;
                BaseEntity clickedEntity = hit.collider.gameObject.GetComponent<BaseEntity>();

                // Check if the clicked building belongs to the player's team and if it is a building
                if (clickedEntity.teamID == myLocalTeamId && clickedEntity.entityType == EntityType.Building && clickedBuilding.buildingEntityId != 0)
                {
                    menu.ShowBuildingMenu(clickedBuilding.buildingEntityId);
                    return;
                }
                else
                {
                    return;
                }
            }

            menu.HideBuildingMenu();
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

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
            if (hit.collider != null)
            {
                BuildingsLogic clickedBuilding = hit.collider.GetComponent<BuildingsLogic>();

                if (clickedBuilding != null)
                {
                    clickedBuilding.SelectBuilding();
                    return;
                }
            }

            BuildingsLogic.DeselectBuilding();
        }
    }
}

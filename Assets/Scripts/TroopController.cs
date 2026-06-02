using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class TroopController : MonoBehaviour
{
    [Header("UI References")]
    public RectTransform selectionBoxUI; // Transparent box

    private Vector2 startMousePosition;
    private List<TroopMovement> selectedTroops = new List<TroopMovement>();

    [Header("BuildingsUI Script")]
    public BuildingsUI buildingsUI; // Reference to the BuildingsUI script to check if we're placing a building

    private void Update()
    {
        if (Mouse.current == null) return;

        if (buildingsUI.isDraggingBuilding == true)
        {
            return;
        }

        HandleSelection();
        HandleMovementCommand();
    }

    private void HandleSelection()
    {
        // 1. LEFT CLICK DOWN: Start drawing the box
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            startMousePosition = Mouse.current.position.ReadValue();
            selectionBoxUI.gameObject.SetActive(true);

            // Clear previous selection
            foreach (TroopMovement troop in selectedTroops)
            {
                if (troop != null) troop.SetSelected(false);
            }
            selectedTroops.Clear();
        }

        // 2. LEFT CLICK HOLD: Stretch the box
        if (Mouse.current.leftButton.isPressed)
        {
            Vector2 currentMousePosition = Mouse.current.position.ReadValue();

            float width = currentMousePosition.x - startMousePosition.x;
            float height = currentMousePosition.y - startMousePosition.y;

            selectionBoxUI.sizeDelta = new Vector2(Mathf.Abs(width), Mathf.Abs(height));
            selectionBoxUI.position = startMousePosition + new Vector2(width / 2, height / 2);
        }

        // 3. LEFT CLICK UP: Finish drawing and grab the troops
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            selectionBoxUI.gameObject.SetActive(false);
            CalculateSelectedTroops();
        }
    }

    private void CalculateSelectedTroops()
    {
        Vector2 endMousePosition = Mouse.current.position.ReadValue();
        Vector2 min = new Vector2(Mathf.Min(startMousePosition.x, endMousePosition.x), Mathf.Min(startMousePosition.y, endMousePosition.y));
        Vector2 max = new Vector2(Mathf.Max(startMousePosition.x, endMousePosition.x), Mathf.Max(startMousePosition.y, endMousePosition.y));
        Rect selectionRect = new Rect(min.x, min.y, max.x - min.x, max.y - min.y);

        TroopMovement[] allTroops = FindObjectsByType<TroopMovement>(FindObjectsSortMode.None);

        foreach (TroopMovement troop in allTroops)
        {
            Vector3 screenPos = Camera.main.WorldToScreenPoint(troop.transform.position);

            // Single click selection
            if (selectionRect.width < 10 && selectionRect.height < 10)
            {
                if (Vector2.Distance(startMousePosition, new Vector2(screenPos.x, screenPos.y)) < 30f)
                {
                    SelectTroop(troop);
                    break;
                }
            }
            // Box selection
            else
            {
                if (selectionRect.Contains(screenPos, true))
                {
                    SelectTroop(troop);
                }
            }
        }
    }

    private void SelectTroop(TroopMovement troop)
    {
        troop.SetSelected(true);
        selectedTroops.Add(troop);
    }

    private void HandleMovementCommand()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame && selectedTroops.Count > 0)
        {
            Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
            float cameraDistance = Mathf.Abs(Camera.main.transform.position.z);

            Vector3 targetWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, cameraDistance));
            targetWorldPos.z = 0;

            foreach (TroopMovement troop in selectedTroops)
            {
                if (troop != null) troop.MoveTo(targetWorldPos);
            }
        }
    }
}

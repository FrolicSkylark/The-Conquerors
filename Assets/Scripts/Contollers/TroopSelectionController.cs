using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System;
using TheConquerors.Shared.Network;
using TheConquerors.Client.Game.World;

public class TroopSelectionController : MonoBehaviour
{
    [Header("UI References")]
    public RectTransform selectionBoxUI; // Transparent box

    private UnityEngine.Vector2 startMousePosition;
    private List<TroopLogic> selectedTroops = new List<TroopLogic>();

    private void Update()
    {
        if (Mouse.current == null) return;
        if (BuildingController.isDraggingBuilding == true) return;

        HandleSelection();
        HandleMovementCommand();
    }

    private void HandleSelection()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            startMousePosition = Mouse.current.position.ReadValue();
            selectionBoxUI.gameObject.SetActive(true);

            // Clear previous selection
            foreach (TroopLogic troop in selectedTroops)
            {
                if (troop != null) troop.SetSelected(false);
            }
            selectedTroops.Clear();
        }

        if (Mouse.current.leftButton.isPressed)
        {
            UnityEngine.Vector2 currentMousePosition = Mouse.current.position.ReadValue();

            float width = currentMousePosition.x - startMousePosition.x;
            float height = currentMousePosition.y - startMousePosition.y;

            selectionBoxUI.sizeDelta = new UnityEngine.Vector2(Mathf.Abs(width), Mathf.Abs(height));
            selectionBoxUI.position = startMousePosition + new UnityEngine.Vector2(width / 2, height / 2);
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            selectionBoxUI.gameObject.SetActive(false);
            CalculateSelectedTroops();
        }
    }

    private void CalculateSelectedTroops()
    {
        UnityEngine.Vector2 endMousePosition = Mouse.current.position.ReadValue();
        UnityEngine.Vector2 min = new UnityEngine.Vector2(Mathf.Min(startMousePosition.x, endMousePosition.x), Mathf.Min(startMousePosition.y, endMousePosition.y));
        UnityEngine.Vector2 max = new UnityEngine.Vector2(Mathf.Max(startMousePosition.x, endMousePosition.x), Mathf.Max(startMousePosition.y, endMousePosition.y));
        Rect selectionRect = new Rect(min.x, min.y, max.x - min.x, max.y - min.y);

        TroopLogic[] allTroops = FindObjectsByType<TroopLogic>(FindObjectsSortMode.None);

        foreach (TroopLogic troop in allTroops)
        {
            Vector3 screenPos = Camera.main.WorldToScreenPoint(troop.transform.position);

            // Single click selection
            if (selectionRect.width < 10 && selectionRect.height < 10)
            {
                if (UnityEngine.Vector2.Distance(startMousePosition, new UnityEngine.Vector2(screenPos.x, screenPos.y)) < 30f)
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

    private void SelectTroop(TroopLogic troop)
    {
        if (troop.troop.teamID != GameClientManager.client.session.player.teamId) return;
        troop.SetSelected(true);
        selectedTroops.Add(troop);
    }

    private void HandleMovementCommand()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame && selectedTroops.Count > 0)
        {
            if (GameClientManager.client?.session == null) return;

            UnityEngine.Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
            float cameraDistance = Mathf.Abs(Camera.main.transform.position.z);

            Vector3 targetWorldPos = Camera.main.ScreenToWorldPoint(
                new Vector3(mouseScreenPos.x, mouseScreenPos.y, cameraDistance)
            );
            targetWorldPos.z = 0;

            // Build move notify packet
            SceneEntityMoveNotify notify = new SceneEntityMoveNotify
            {
                LastMoveTime = (ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                AnchorPos = Position2D.FromUnityVector(targetWorldPos).ToProtoVector()
            };

            // Only operate on troops that the player has authority for
            foreach (TroopLogic troopLogic in selectedTroops)
            {
                if (troopLogic == null || troopLogic.troop == null) continue;

                if (!GameClientManager.client.session.HasAuthorityForEntity(troopLogic.troop)) continue;

                uint entityId = troopLogic.troop.entityID;
                notify.SelectedEntityList.Add(entityId);

                // Start/current client position
                notify.EntityPositionMap[entityId] = Position2D.FromUnityVector(troopLogic.transform.position).ToProtoVector();
            }

            if (notify.SelectedEntityList.Count == 0) return;

            GameClientManager.client.SendPacket(notify);

            // // Simulate immediately for local responsiveness
            // foreach (TroopLogic troopLogic in selectedTroops)
            // {
            //     if (troopLogic == null || troopLogic.troop == null) continue;
            //     if (!GameClientManager.client.session.HasAuthorityForEntity(troopLogic.troop)) continue;

            //     troopLogic.MoveTo(targetWorldPos);
            // }
        }
    }
}
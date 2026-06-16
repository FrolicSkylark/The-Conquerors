using UnityEngine;
using System.Collections.Generic;
using TheConquerors.Client.Data;
using TheConquerors.Client.Game.Entity;
using System;

public class TroopLogic : MonoBehaviour
{
    [Header("Troop Details")]
    public Troop troop;
    public uint troopId;

    [Header("Other sprites")]
    public GameObject selectionRing;

    private Pathfinder pathfinder;
    private bool isSelected = false;
    private bool isMoving = false;
    private List<Vector3> currentPath;
    private int pathIndex = 0;

    public void Initialize(Troop troop, GameObject gameObject)
    {
        this.troop = troop;
        troopId = troop.troopID;
        selectionRing = gameObject.transform.Find("SelectionRing").gameObject;
    }

    private void Start()
    {
        SetSelected(false);
        pathfinder = UnityEngine.Object.FindFirstObjectByType<Pathfinder>();
    }

    private void Update()
    {
        if (isMoving && currentPath != null)
        {
            try
            {
                Vector3 currentWaypoint = currentPath[pathIndex];
                RotateTowards(currentWaypoint);
                transform.position = Vector3.MoveTowards(transform.position, currentWaypoint, GameData.troopDataMap[troopId].speed * Time.deltaTime);

                if (Vector3.Distance(transform.position, currentWaypoint) < 0.1f)
                {
                    pathIndex++;

                    if (pathIndex >= currentPath.Count)
                    {
                        isMoving = false;
                        currentPath = null;
                    }
                }
            }
            catch (Exception ignored) { }
        }
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;
        if (selectionRing != null) selectionRing.SetActive(isSelected);
    }

    public void MoveTo(Vector3 target)
    {
        if (pathfinder == null) return;

        currentPath = pathfinder.FindPath(transform.position, target, GameData.troopDataMap[troopId].terrainType);

        if (currentPath != null && currentPath.Count > 0)
        {
            Vector3 randomOffset = new Vector3(UnityEngine.Random.Range(-0.5f, 0.5f), UnityEngine.Random.Range(-0.5f, 0.5f), 0);
            for (int i = 0; i < currentPath.Count; i++)
            {
                currentPath[i] += randomOffset;
            }
            pathIndex = 0;
            isMoving = true;
        }
    }

    private void RotateTowards(Vector3 nextWaypoint)
    {
        Vector3 direction = nextWaypoint - transform.position;
        if (direction.sqrMagnitude < 0.001f) return;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * GameData.troopDataMap[troopId].steeringSpeed);
    }
}

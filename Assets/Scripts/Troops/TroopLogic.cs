using UnityEngine;
using System.Collections.Generic;
using TheConquerors.Client.Data;

public class TroopLogic : MonoBehaviour
{
    [Header("Troop ID")]
    [SerializeField] public int id = 100001;

    [Header("Other sprites")]
    public GameObject selectionRing;

    private Pathfinder pathfinder;
    private bool isSelected = false;
    private bool isMoving = false;
    private List<Vector3> currentPath;
    private int pathIndex = 0;

    private void Start()
    {
        SetSelected(false);
        pathfinder = Object.FindFirstObjectByType<Pathfinder>();
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;
        if (selectionRing != null) selectionRing.SetActive(isSelected);
    }

    public void MoveTo(Vector3 target)
    {
        if (pathfinder == null) return;

        currentPath = pathfinder.FindPath(transform.position, target, GameData.troopDataMap[id].terrainType);

        if (currentPath != null && currentPath.Count > 0)
        {
            Vector3 randomOffset = new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f), 0);
            for (int i = 0; i < currentPath.Count; i++)
            {
                currentPath[i] += randomOffset;
            }
            pathIndex = 0;
            isMoving = true;
        }
    }

    private void Update()
    {
        if (isMoving && currentPath != null)
        {
            Vector3 currentWaypoint = currentPath[pathIndex];
            RotateTowards(currentWaypoint);
            transform.position = Vector3.MoveTowards(transform.position, currentWaypoint, GameData.troopDataMap[id].speed * Time.deltaTime);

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
    }

    private void RotateTowards(Vector3 nextWaypoint)
    {
        Vector3 direction = nextWaypoint - transform.position;
        if (direction.sqrMagnitude < 0.001f) return;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * GameData.troopDataMap[id].steeringSpeed);
    }
}

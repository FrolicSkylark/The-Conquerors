using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class TroopMovement : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 5f;
    public GameObject selectionRing;

    private Pathfinder pathfinder;
    public List<char> invalidTiles = new List<char> { ' ', 'W' };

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

        currentPath = pathfinder.FindPath(transform.position, target, invalidTiles);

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
            transform.position = Vector3.MoveTowards(transform.position, currentWaypoint, moveSpeed * Time.deltaTime);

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
}

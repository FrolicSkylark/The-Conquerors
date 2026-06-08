using UnityEngine;
using System.Collections.Generic;

public class TroopLogic : MonoBehaviour
{
    [Header("Stats")]
    public float moveSpeed = 5f;
    public int cost = 50;
    public float health = 100f;
    public float attackDamage = 10f;

    [Header("Other sprites")]
    public GameObject selectionRing;

    [Header("training time")]
    public float timeToSpawn = 3f;

    private Pathfinder pathfinder;
    public List<char> invalidTiles = new List<char> { ' ', 'W' };
    private bool isSelected = false;
    private bool isMoving = false;
    public float SteeringSpeed = 8f;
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
            RotateTowards(currentWaypoint);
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

    private void RotateTowards(Vector3 nextWaypoint)
    {
        Vector3 direction = nextWaypoint - transform.position;
        if (direction.sqrMagnitude < 0.001f) return;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * SteeringSpeed);
    }
}

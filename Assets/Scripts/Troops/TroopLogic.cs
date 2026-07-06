using UnityEngine;
using System.Collections.Generic;
using TheConquerors.Client.Data;
using TheConquerors.Client.Game.Entity;
using TheConquerors.Client.Data.Excel;
using TheConquerors.Client.Game.World;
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

    private float attackRadius;
    public float scanInterval = 0.5f;
    private float scanTimer = 0f;
    public BaseEntity currentTarget;
    private float attackCooldownTimer = 0f;

    public void Initialize(Troop troop, GameObject gameObject)
    {
        this.troop = troop;
        troopId = troop.troopID;
        selectionRing = gameObject.transform.Find("SelectionRing").gameObject;
        attackRadius = troop.troopData.range;

        Rigidbody2D rb = this.gameObject.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        Collider2D[] colliders = this.gameObject.GetComponentsInChildren<Collider2D>(true);
        foreach (Collider2D col in colliders)
        {
            col.enabled = true;
        }
    }

    private void Start()
    {
        SetSelected(false);
        pathfinder = UnityEngine.Object.FindFirstObjectByType<Pathfinder>();
    }

    private void Update()
    {
        if (attackCooldownTimer > 0)
            attackCooldownTimer -= Time.deltaTime;

        // Always scan periodically whether moving or not
        scanTimer += Time.deltaTime;
        if (scanTimer >= scanInterval)
        {
            scanTimer = 0f;
            ScanForClosestEnemy();
        }

        // Movement
        if (isMoving && currentPath != null)
        {
            try
            {
                if (pathIndex < currentPath.Count)
                {
                    Vector3 currentWaypoint = currentPath[pathIndex];

                    // If target is in range, face target while moving
                    if (HasTargetInRange())
                        RotateTowardsTarget(currentTarget.transform.position);
                    else
                        RotateTowards(currentWaypoint);

                    transform.position = Vector3.MoveTowards(
                        transform.position,
                        currentWaypoint,
                        troop.troopData.speed * Time.deltaTime
                    );

                    troop.pos = Position2D.FromUnityVector(transform.position);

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
            catch (Exception ex)
            {
                Debug.LogError($"[TroopLogic] Movement error: {ex}");
                isMoving = false;
                currentPath = null;
            }
        }

        // Attack even while moving
        if (currentTarget != null)
        {
            Attack();
        }
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;
        if (selectionRing != null)
            selectionRing.SetActive(isSelected);
    }

    public void MoveTo(Vector3 target)
    {
        if (pathfinder == null) return;

        currentPath = pathfinder.FindPath(
            transform.position,
            target,
            troop.troopData.terrainType
        );

        if (currentPath != null && currentPath.Count > 0)
        {
            Vector3 randomOffset = new Vector3(
                UnityEngine.Random.Range(-0.5f, 0.5f),
                UnityEngine.Random.Range(-0.5f, 0.5f),
                0f
            );

            for (int i = 0; i < currentPath.Count; i++)
            {
                currentPath[i] += randomOffset;
            }

            pathIndex = 0;
            isMoving = true;
        }
    }

    private bool HasTargetInRange()
    {
        if (currentTarget == null || currentTarget.gameObject == null)
            return false;

        float distance = Vector2.Distance(transform.position, currentTarget.transform.position);
        return distance <= attackRadius;
    }

    private void RotateTowards(Vector3 nextWaypoint)
    {
        Vector3 direction = nextWaypoint - transform.position;
        if (direction.sqrMagnitude < 0.001f) return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * troop.troopData.steeringSpeed
        );
    }

    private void RotateTowardsTarget(Vector3 targetPos)
    {
        Vector3 direction = targetPos - transform.position;
        if (direction.sqrMagnitude < 0.001f) return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * troop.troopData.steeringSpeed
        );
    }

    private void ScanForClosestEnemy()
    {
        Collider2D[] collidersInVision = Physics2D.OverlapCircleAll(transform.position, attackRadius);
        float closestDistance = Mathf.Infinity;
        BaseEntity bestTarget = null;

        foreach (Collider2D col in collidersInVision)
        {
            BaseEntity potentialTarget = col.GetComponent<BaseEntity>();

            if (!Utils.validateTarget(
                    troop,
                    potentialTarget,
                    troop.troopData.targetGroupType,
                    troop.troopData.targetType))
                continue;

            float distanceToTarget = Vector2.Distance(
                transform.position,
                potentialTarget.transform.position
            );

            if (distanceToTarget < closestDistance)
            {
                closestDistance = distanceToTarget;
                bestTarget = potentialTarget;
            }
        }

        if (bestTarget != null)
            currentTarget = bestTarget;
        else if (currentTarget != null && !HasTargetInRange())
            currentTarget = null;
    }

    private void Attack()
    {
        if (currentTarget == null || currentTarget.gameObject == null)
        {
            currentTarget = null;
            return;
        }

        float distance = Vector2.Distance(transform.position, currentTarget.transform.position);

        if (distance <= attackRadius)
        {
            RotateTowardsTarget(currentTarget.transform.position);

            if (attackCooldownTimer <= 0)
            {
                ShootProjectile();
                attackCooldownTimer = 1f / troop.troopData.attackSpeed;
            }
        }
        else
        {
            currentTarget = null;
        }
    }

    private void ShootProjectile()
    {
        uint projectileId = troop.troopData.projectileId;
        ProjectileData projectileData = GameData.projectileDataMap[projectileId];

        GameObject bulletPrefab = Resources.Load<GameObject>(projectileData.prefabPath);
        GameObject spawnedBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        Projectile projectileEntity = spawnedBullet.GetComponent<Projectile>() ?? spawnedBullet.AddComponent<Projectile>();

        projectileEntity.InitializeEntity(
            GameWorld.getNextEntityId(TheConquerors.Shared.Network.EntityType.Projectile),
            troop.controllerID,
            troop.teamID,
            Position2D.FromUnityVector(transform.position),
            projectileId
        );

        projectileEntity.SetSourceEntity(troop);
        projectileEntity.FireAtTarget(currentTarget);
    }
}

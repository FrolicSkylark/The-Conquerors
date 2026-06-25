using UnityEngine;
using TheConquerors.Client.Data;
using TheConquerors.Client.Game.Entity;
using TheConquerors.Client.Data.Excel;
using TheConquerors.Client.Game.World;
using TheConquerors.Shared.Network;

public class TroopLogic : MonoBehaviour
{
    [Header("Troop Details")]
    public Troop troop;
    public uint troopId;

    [Header("Other sprites")]
    public GameObject selectionRing;

    private bool isSelected = false;
    private float attackRadius;
    public float scanInterval = 0.5f;
    private float scanTimer = 0f;
    public BaseEntity currentTarget;
    private float attackSpeed;
    private float attackCooldownTimer = 0f;

    private Vector3 lastFramePosition;

    public void Initialize(Troop troop, GameObject gameObject)
    {
        this.troop = troop;
        troopId = troop.troopID;
        selectionRing = gameObject.transform.Find("SelectionRing").gameObject;
        this.attackRadius = GameData.troopDataMap[troopId].range;
        this.attackSpeed = GameData.troopDataMap[troopId].attackSpeed;

        Rigidbody2D rb = this.gameObject.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = UnityEngine.Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    private void Start()
    {
        SetSelected(false);
        lastFramePosition = transform.position;
    }

    private void Update()
    {
        RotateTowardsMovement();

        if (attackCooldownTimer > 0)
            attackCooldownTimer -= Time.deltaTime;

        if (currentTarget == null)
        {
            scanTimer += Time.deltaTime;
            if (scanTimer >= scanInterval)
            {
                scanTimer = 0f;
                ScanForClosestEnemy();
            }
        }
        else
        {
            Attack();
        }

        lastFramePosition = transform.position;
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;
        if (selectionRing != null)
            selectionRing.SetActive(isSelected);
    }

    private void RotateTowardsMovement()
    {
        Vector3 movement = transform.position - lastFramePosition;

        if (movement.sqrMagnitude < 0.00001f)
            return;

        float angle = Mathf.Atan2(movement.y, movement.x) * Mathf.Rad2Deg - 90f;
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
            if (potentialTarget == null || potentialTarget == this.troop) continue;
            if (potentialTarget.teamID == this.troop.teamID) continue;
            if (potentialTarget.entityType == EntityType.Projectile) continue;
            if (potentialTarget.entityType == EntityType.Area) continue;

            float distanceToTarget = UnityEngine.Vector2.Distance(this.transform.position, potentialTarget.transform.position);

            if (distanceToTarget < closestDistance)
            {
                closestDistance = distanceToTarget;
                bestTarget = potentialTarget;
            }
        }

        if (bestTarget != null)
            currentTarget = bestTarget;
    }

    private void Attack()
    {
        if (currentTarget == null || currentTarget.gameObject == null)
        {
            currentTarget = null;
            return;
        }

        float distance = UnityEngine.Vector2.Distance(transform.position, currentTarget.transform.position);

        if (distance <= attackRadius)
        {
            RotateTowardsTarget(currentTarget.transform.position);

            if (attackCooldownTimer <= 0)
            {
                ShootProjectile();
                attackCooldownTimer = 1 / attackSpeed;
            }
        }
        else
        {
            currentTarget = null;
        }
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

    private void ShootProjectile()
    {
        uint projectileId = GameData.troopDataMap[troopId].projectileId;
        ProjectileData projectileData = GameData.projectileDataMap[projectileId];

        GameObject bulletPrefab = Resources.Load<GameObject>(projectileData.prefabPath);
        GameObject spawnedBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        Projectile projectileEntity = spawnedBullet.GetComponent<Projectile>() ?? spawnedBullet.AddComponent<Projectile>();
        projectileEntity.InitializeEntity(1, troop.controllerID, troop.teamID, Position2D.FromUnityVector(transform.position), projectileId);

        float damage = GameData.troopDataMap[troopId].damage;
        projectileEntity.FireAtTarget(currentTarget, damage, this.attackRadius);
    }
}


// using UnityEngine;
// using System.Collections.Generic;
// using TheConquerors.Client.Data;
// using TheConquerors.Client.Game.Entity;
// using TheConquerors.Client.Game.World;
// using TheConquerors.Client.Data.Excel;
// using System;

// public class TroopLogic : MonoBehaviour
// {
//     [Header("Troop Details")]
//     public Troop troop;
//     public uint troopId;

//     [Header("Other sprites")]
//     public GameObject selectionRing;

//     private Pathfinder pathfinder;
//     private bool isSelected = false;
//     private bool isMoving = false;
//     private List<Vector3> currentPath;
//     private int pathIndex = 0;
//     private float attackRadius;
//     public float scanInterval = 0.5f;
//     private float scanTimer = 0f;
//     public BaseEntity currentTarget;
//     private float attackSpeed;
//     private float attackCooldownTimer = 0f;

//     public void Initialize(Troop troop, GameObject gameObject)
//     {
//         this.troop = troop;
//         troopId = troop.troopID;
//         selectionRing = gameObject.transform.Find("SelectionRing").gameObject;
//         this.attackRadius = GameData.troopDataMap[troopId].range;
//         this.attackSpeed = GameData.troopDataMap[troopId].attackSpeed;

//         Rigidbody2D rb = this.gameObject.GetComponent<Rigidbody2D>();
//         if (rb != null)
//         {
//             rb.linearVelocity = Vector2.zero;
//             rb.simulated = false; // disable Unity physics movement for server-authoritative troop
//         }
//     }

//     private void Start()
//     {
//         SetSelected(false);
//         pathfinder = UnityEngine.Object.FindFirstObjectByType<Pathfinder>();
//     }

//     private void Update()
//     {
//         if (attackCooldownTimer > 0) attackCooldownTimer -= Time.deltaTime;

//         if (isMoving && currentPath != null)
//         {
//             try
//             {
//                 Vector3 currentWaypoint = currentPath[pathIndex];
//                 RotateTowards(currentWaypoint);
//                 transform.position = Vector3.MoveTowards(transform.position, currentWaypoint, GameData.troopDataMap[troopId].speed * Time.deltaTime);

//                 if (Vector3.Distance(transform.position, currentWaypoint) < 0.1f)
//                 {
//                     pathIndex++;

//                     if (pathIndex >= currentPath.Count)
//                     {
//                         isMoving = false;
//                         currentPath = null;
//                     }
//                 }
//             }
//             catch (Exception ignored) { }
//         }

//         if (currentTarget == null || isMoving)
//         {
//             scanTimer += Time.deltaTime;
//             if (scanTimer >= scanInterval)
//             {
//                 scanTimer = 0f;
//                 ScanForClosestEnemy();
//             }
//         }
//         else
//         {
//             Attack();
//         }
//     }

//     // Movement
//     public void SetSelected(bool selected)
//     {
//         isSelected = selected;
//         if (selectionRing != null) selectionRing.SetActive(isSelected);
//     }

//     public void MoveTo(Vector3 target)
//     {
//         if (pathfinder == null) return;

//         currentPath = pathfinder.FindPath(transform.position, target, GameData.troopDataMap[troopId].terrainType);

//         if (currentPath != null && currentPath.Count > 0)
//         {
//             Vector3 randomOffset = new Vector3(UnityEngine.Random.Range(-0.5f, 0.5f), UnityEngine.Random.Range(-0.5f, 0.5f), 0);
//             for (int i = 0; i < currentPath.Count; i++) currentPath[i] += randomOffset;
//             pathIndex = 0;
//             isMoving = true;
//         }
//     }

//     private void RotateTowards(Vector3 nextWaypoint)
//     {
//         Vector3 direction = nextWaypoint - transform.position;
//         if (direction.sqrMagnitude < 0.001f) return;
//         float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
//         Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);
//         transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * troop.troopData.steeringSpeed);
//     }

//     // Attacking
//     private void ScanForClosestEnemy()
//     {
//         Collider2D[] collidersInVision = Physics2D.OverlapCircleAll(transform.position, attackRadius);
//         float closestDistance = Mathf.Infinity;
//         BaseEntity bestTarget = null;

//         foreach (Collider2D col in collidersInVision)
//         {
//             BaseEntity potentialTarget = col.GetComponent<BaseEntity>();
//             if (potentialTarget == null || potentialTarget == this.troop) continue;
//             if (potentialTarget.teamID == this.troop.teamID) continue;

//             float distanceToTarget = Vector2.Distance(this.transform.position, potentialTarget.transform.position);

//             if (distanceToTarget < closestDistance)
//             {
//                 closestDistance = distanceToTarget;
//                 bestTarget = potentialTarget;
//             }
//         }
//         if (bestTarget != null) currentTarget = bestTarget;
//     }

//     private void Attack()
//     {
//         if (currentTarget == null || currentTarget.gameObject == null)
//         {
//             currentTarget = null;
//             return;
//         }

//         float distance = Vector2.Distance(transform.position, currentTarget.transform.position);

//         if (distance <= attackRadius)
//         {
//             RotateTowards(currentTarget.transform.position);
//             if (attackCooldownTimer <= 0)
//             {
//                 ShootProjectile();
//                 attackCooldownTimer = 1 / attackSpeed;
//             }
//         }
//     }

//     private void ShootProjectile()
//     {
//         uint projectileId = GameData.troopDataMap[troopId].projectileId;
//         ProjectileData projectileData = GameData.projectileDataMap[projectileId];

//         GameObject bulletPrefab = Resources.Load<GameObject>(projectileData.prefabPath);
//         GameObject spawnedBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
//         Projectile projectileEntity = spawnedBullet.GetComponent<Projectile>() ?? spawnedBullet.AddComponent<Projectile>();
//         projectileEntity.InitializeEntity(1, troop.controllerID, troop.teamID, Position2D.FromUnityVector(transform.position), projectileId);

//         float damage = GameData.troopDataMap[troopId].damage;
//         projectileEntity.FireAtTarget(currentTarget, damage, this.attackRadius);
//     }
// }


// using UnityEngine;
// using System.Collections.Generic;
// using TheConquerors.Client.Data;
// using TheConquerors.Client.Game.Entity;
// using TheConquerors.Client.Game.World;
// using TheConquerors.Client.Data.Excel;
// using System;

// public class TroopLogic : MonoBehaviour
// {
//     [Header("Troop Details")]
//     public Troop troop;
//     public uint troopId;

//     [Header("Other sprites")]
//     public GameObject selectionRing;

//     private Pathfinder pathfinder;
//     private bool isSelected = false;
//     private bool isMoving = false;
//     private List<Vector3> currentPath;
//     private int pathIndex = 0;
//     private float attackRadius;
//     public float scanInterval = 0.5f;
//     private float scanTimer = 0f;
//     public BaseEntity currentTarget;
//     private float attackSpeed;
//     private float attackCooldownTimer = 0f;

//     public void Initialize(Troop troop, GameObject gameObject)
//     {
//         this.troop = troop;
//         troopId = troop.troopID;
//         selectionRing = gameObject.transform.Find("SelectionRing").gameObject;
//         this.attackRadius = GameData.troopDataMap[troopId].range;
//         this.attackSpeed = GameData.troopDataMap[troopId].attackSpeed;
//     }

//     private void Start()
//     {
//         SetSelected(false);
//         pathfinder = UnityEngine.Object.FindFirstObjectByType<Pathfinder>();
//     }

//     private void Update()
//     {
//         if (attackCooldownTimer > 0) attackCooldownTimer -= Time.deltaTime;

//         if (isMoving && currentPath != null)
//         {
//             try
//             {
//                 Vector3 currentWaypoint = currentPath[pathIndex];
//                 RotateTowards(currentWaypoint);
//                 transform.position = Vector3.MoveTowards(transform.position, currentWaypoint, GameData.troopDataMap[troopId].speed * Time.deltaTime);

//                 if (Vector3.Distance(transform.position, currentWaypoint) < 0.1f)
//                 {
//                     pathIndex++;

//                     if (pathIndex >= currentPath.Count)
//                     {
//                         isMoving = false;
//                         currentPath = null;
//                     }
//                 }
//             }
//             catch (Exception ignored) { }
//         }

//         if (currentTarget == null || isMoving)
//         {
//             scanTimer += Time.deltaTime;
//             if (scanTimer >= scanInterval)
//             {
//                 scanTimer = 0f;
//                 ScanForClosestEnemy();
//             }
//         }
//         else
//         {
//             Attack();
//         }
//     }

//     // Movement
//     public void SetSelected(bool selected)
//     {
//         isSelected = selected;
//         if (selectionRing != null) selectionRing.SetActive(isSelected);
//     }

//     public void MoveTo(Vector3 target)
//     {
//         if (pathfinder == null) return;

//         currentPath = pathfinder.FindPath(transform.position, target, GameData.troopDataMap[troopId].terrainType);

//         if (currentPath != null && currentPath.Count > 0)
//         {
//             Vector3 randomOffset = new Vector3(UnityEngine.Random.Range(-0.5f, 0.5f), UnityEngine.Random.Range(-0.5f, 0.5f), 0);
//             for (int i = 0; i < currentPath.Count; i++) currentPath[i] += randomOffset;
//             pathIndex = 0;
//             isMoving = true;
//         }
//     }

//     private void RotateTowards(Vector3 nextWaypoint)
//     {
//         Vector3 direction = nextWaypoint - transform.position;
//         if (direction.sqrMagnitude < 0.001f) return;
//         float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
//         Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);
//         transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * troop.troopData.steeringSpeed);
//     }

//     // Attacking
//     private void ScanForClosestEnemy()
//     {
//         Collider2D[] collidersInVision = Physics2D.OverlapCircleAll(transform.position, attackRadius);
//         float closestDistance = Mathf.Infinity;
//         BaseEntity bestTarget = null;

//         foreach (Collider2D col in collidersInVision)
//         {
//             BaseEntity potentialTarget = col.GetComponent<BaseEntity>();
//             if (potentialTarget == null || potentialTarget == this.troop) continue;
//             if (potentialTarget.teamID == this.troop.teamID) continue;

//             float distanceToTarget = Vector2.Distance(this.transform.position, potentialTarget.transform.position);

//             if (distanceToTarget < closestDistance)
//             {
//                 closestDistance = distanceToTarget;
//                 bestTarget = potentialTarget;
//             }
//         }
//         if (bestTarget != null) currentTarget = bestTarget;
//     }

//     private void Attack()
//     {
//         if (currentTarget == null || currentTarget.gameObject == null)
//         {
//             currentTarget = null;
//             return;
//         }

//         float distance = Vector2.Distance(transform.position, currentTarget.transform.position);

//         if (distance <= attackRadius)
//         {
//             RotateTowards(currentTarget.transform.position);
//             if (attackCooldownTimer <= 0)
//             {
//                 ShootProjectile();
//                 attackCooldownTimer = 1 / attackSpeed;
//             }
//         }
//     }

//     private void ShootProjectile()
//     {
//         uint projectileId = GameData.troopDataMap[troopId].projectileId;
//         ProjectileData projectileData = GameData.projectileDataMap[projectileId];

//         GameObject bulletPrefab = Resources.Load<GameObject>(projectileData.prefabPath);
//         GameObject spawnedBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
//         Projectile projectileEntity = spawnedBullet.GetComponent<Projectile>() ?? spawnedBullet.AddComponent<Projectile>();
//         projectileEntity.InitializeEntity(1, troop.controllerID, troop.teamID, Position2D.FromUnityVector(transform.position), projectileId);

//         float damage = GameData.troopDataMap[troopId].damage;
//         projectileEntity.FireAtTarget(currentTarget, damage, this.attackRadius);
//     }
// }

using TheConquerors.Client.Data;
using TheConquerors.Client.Data.Excel;
using TheConquerors.Client.Game.Enum;
using TheConquerors.Client.Game.World;
using TheConquerors.Shared.Network;
using UnityEngine;

namespace TheConquerors.Client.Game.Entity
{
    public class Projectile : BaseEntity
    {
        public uint projectileID { get; private set; } = 0;
        public ProjectileData projectileData { get; private set; }
        private Vector3 startPos;
        private Vector3 flyDirection;
        private float maxRange;
        private float damageToDeal;
        private bool isFired = false;
        private Rigidbody2D rb;

        protected override void Start() { }

        public void FireAtTarget(BaseEntity enemyTarget, float damage, float range)
        {
            this.damageToDeal = damage;
            this.maxRange = range;
            this.startPos = this.transform.position;
            this.rb = GetComponent<Rigidbody2D>();

            if (enemyTarget != null)
            {
                this.flyDirection = (enemyTarget.transform.position - transform.position).normalized;
                float angle = Mathf.Atan2(flyDirection.y, flyDirection.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

                if (this.rb != null)
                {
                    this.rb.linearVelocity = this.flyDirection * projectileData.speed;
                }
            }

            this.isFired = true;
        }

        private void Update()
        {
            if (!isFired) return;

            if (Vector3.Distance(startPos, transform.position) >= maxRange)
            {
                Destroy(gameObject);
            }
        }

        public void InitializeProjectile(uint controllerID, uint teamID, Position2D pos, uint projectileID)
        {
            base.InitializeEntity(controllerID, teamID, pos);

            this.entityType = Enum.EntityType.PROJECTILE;
            this.entityID = GameWorld.getNextEntityId(this.entityType);
            this.projectileID = projectileID;
            this.projectileData = GameData.projectileDataMap[projectileID];

            onCreate();
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!isFired) return;
            BaseEntity hitEntity = collision.GetComponentInParent<BaseEntity>();
            if (hitEntity == null) return;
            if (hitEntity.teamID != this.teamID)
            {
                hitEntity.Damage(this.damageToDeal);
                Destroy(gameObject);
            }
        }

        public static Projectile FromSceneEntityInfo(SceneEntityInfo info)
        {
            uint pId = info.Projectile.ProjectileId;
            ProjectileData data = GameData.projectileDataMap[pId];
            GameObject spawnedProjectile = Instantiate(Resources.Load<GameObject>(data.prefabPath));
            spawnedProjectile.transform.position = Position2D.FromProtoVector(info.Pos).ToUnityVector();
            Projectile entity = spawnedProjectile.GetComponent<Projectile>();
            if (entity == null) entity = spawnedProjectile.AddComponent<Projectile>();
            entity.InitializeProjectile(info.ControllerId, info.TeamId, Position2D.FromProtoVector(info.Pos), pId);
            foreach (var (k, v) in info.FightPropMap)
            {
                entity.SetFightProp((Enum.FightPropType)k, v);
            }

            return entity;
        }

        public override SceneEntityInfo ToSceneEntityInfo()
        {
            SceneEntityInfo proto = new SceneEntityInfo
            {
                EntityId = this.entityID,
                ControllerId = this.controllerID,
                TeamId = this.teamID,
                EntityType = (Shared.Network.EntityType)this.entityType,
                Pos = this.pos.ToProtoVector(),
                Projectile = new SceneProjectileInfo { ProjectileId = this.projectileID }
            };

            foreach (var (k, v) in this.fightProps)
            {
                proto.FightPropMap[(uint)k] = v;
            }

            return proto;
        }

        public override void onCreate()
        {
            //throw new System.NotImplementedException();
        }

        public override void onDestroy()
        {
            Destroy(this.gameObject);
        }
    }
}
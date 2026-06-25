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
        private Rigidbody2D rb;

        public void InitializeEntity(uint entityId, uint controllerID, uint teamID, Position2D pos, uint projectileID)
        {
            base.InitializeBase(entityId, controllerID, teamID, pos);

            this.entityType = EntityType.Projectile;
            this.projectileID = projectileID;
            this.projectileData = GameData.projectileDataMap[projectileID];
            this.rb = GetComponent<Rigidbody2D>();

            onCreate();
        }

        public static Projectile FromSceneEntityInfo(SceneEntityInfo info)
        {
            uint pId = info.Projectile.ProjectileId;
            ProjectileData data = GameData.projectileDataMap[pId];

            GameObject spawnedProjectile = Instantiate(Resources.Load<GameObject>(data.prefabPath));
            spawnedProjectile.transform.position = Position2D.FromProtoVector(info.Pos).ToUnityVector();
            Projectile entity = spawnedProjectile.GetComponent<Projectile>() ?? spawnedProjectile.AddComponent<Projectile>();

            entity.InitializeEntity(info.ControllerId, info.ControllerId, info.TeamId, Position2D.FromProtoVector(info.Pos), pId);

            foreach (var (k, v) in info.FightPropMap)
            {
                entity.SetFightProp((FightPropType)k, v);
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

        protected override void Start() { }

        private void Update()
        {
            if (Vector3.Distance(startPos, transform.position) >= maxRange) Destroy(gameObject);
        }

        public void FireAtTarget(BaseEntity enemyTarget, float damage, float range)
        {
            this.damageToDeal = damage;
            this.maxRange = range;
            this.startPos = this.transform.position;

            if (enemyTarget != null)
            {
                this.flyDirection = (enemyTarget.transform.position - transform.position).normalized;
                float angle = Mathf.Atan2(flyDirection.y, flyDirection.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

                if (this.rb != null) this.rb.linearVelocity = this.flyDirection * projectileData.speed;
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            BaseEntity hitEntity = collision.GetComponentInParent<BaseEntity>();
            if (hitEntity == null) return;
            if (hitEntity.entityType == EntityType.Projectile) return;
            if (hitEntity.entityType == EntityType.Area) return;
            if (hitEntity.teamID != this.teamID)
            {
                hitEntity.Damage(this.damageToDeal);
                Destroy(gameObject);
            }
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
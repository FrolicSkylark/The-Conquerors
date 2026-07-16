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
        private Rigidbody2D rb;

        public void InitializeEntity(uint entityId, uint controllerID, uint teamID, Position2D pos, uint projectileID)
        {
            base.InitializeBase(entityId, controllerID, teamID, pos);

            this.entityType = EntityType.Projectile;
            this.projectileID = projectileID;
            this.projectileData = GameData.projectileDataMap[projectileID];
            this.terrainType = projectileData.terrainType;
            this.rb = GetComponent<Rigidbody2D>();

            onCreate();
        }

        protected override void Start() { }

        private new void Update()
        {
            if (Vector3.Distance(startPos, transform.position) >= projectileData.range) Destroy(gameObject);
        }

        public void FireAtTarget(BaseEntity target)
        {
            this.startPos = this.transform.position;

            if (target != null)
            {
                this.flyDirection = (target.transform.position - transform.position).normalized;
                float angle = Mathf.Atan2(flyDirection.y, flyDirection.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

                if (this.rb != null) this.rb.linearVelocity = this.flyDirection * projectileData.speed;
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            BaseEntity hitEntity = collision.GetComponentInParent<BaseEntity>();
            if (!Utils.validateTarget(this, hitEntity, this.sourceEntity.targetGroupType, this.sourceEntity.targetTypes)) return;

            hitEntity.Damage(this.sourceEntity.entityID, projectileData.damage);
            Destroy(gameObject);
        }

        public override void onCreate()
        {
        }

        public override void onDestroy()
        {
            CleanupBeforeDestroy();
            Destroy(this.gameObject);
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
    }
}
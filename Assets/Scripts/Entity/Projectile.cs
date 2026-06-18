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

        public void InitializeProjectile(uint controllerID, uint teamID, Position2D pos, uint projectileID)
        {
            base.InitializeEntity(controllerID, teamID, pos);

            this.entityType = Enum.EntityType.PROJECTILE;
            this.entityID = GameWorld.getNextEntityId(this.entityType);
            this.projectileID = projectileID;
            this.projectileData = GameData.projectileDataMap[projectileID];

            onCreate();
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
using UnityEngine;
using System.Collections.Generic;
using TheConquerors.Client.Game.Enum;
using TheConquerors.Client.Game.Skill;
using TheConquerors.Client.Game.World;
using TheConquerors.Shared.Network;

namespace TheConquerors.Client.Game.Entity
{
    public abstract class BaseEntity : MonoBehaviour
    {
        public uint entityID = 0;
        public uint controllerID = 0;
        public uint teamID = 0;
        public BaseEntity sourceEntity { get; private set; } = null;
        public EntityType entityType = EntityType.Invalid;
        public Position2D pos = Position2D.ZERO;

        public Enum.TerrainType terrainType = Enum.TerrainType.INVALID;
        public TargetGroupType targetGroupType = TargetGroupType.TargetTypeInvalid;
        public List<Enum.TerrainType> targetTypes = new();
        public Dictionary<FightPropType, float> fightProps = new Dictionary<FightPropType, float>();
        public List<Skill.Ability> abilities = new List<Skill.Ability>();

        private HealthBar unitHealthBar;

        public void InitializeBase(uint entityId, uint controllerID, uint teamID, Position2D pos)
        {
            this.entityID = entityId;
            this.controllerID = controllerID;
            this.teamID = teamID;
            this.pos = pos;

            transform.position = pos.ToUnityVector();

            RefreshHealthBarColor();
        }

        public void SetSourceEntity(BaseEntity entity)
        {
            this.sourceEntity = entity;
            this.targetGroupType = entity.targetGroupType;
            this.targetTypes.AddRange(entity.targetTypes);
        }

        protected virtual void Start()
        {
            SpawnHealthBar();
        }

        public EntityType getEntityTypeById(uint entityId)
        {
            return (EntityType)(entityId >> ClientGameConstants.ENTITY_BITWISE_SHIFT_CONSTANT);
        }

        public float GetFightProp(FightPropType type)
        {
            return fightProps.TryGetValue(type, out float value) ? value : 0f;
        }

        public void SetFightProp(FightPropType type, float value)
        {
            fightProps[type] = value;

            switch (type)
            {
                case FightPropType.CurHp:
                case FightPropType.MaxHp:
                    OnHpChanged();
                    break;
            }
        }

        private void SpawnHealthBar()
        {
            GameObject healthBarPrefab = Resources.Load<GameObject>("Prefabs/Resources/HealthBar");
            if (healthBarPrefab == null)
            {
                Debug.LogError("[BaseEntity] Could not load HealthBar prefab.");
                return;
            }

            GameObject spawnedBar = Instantiate(healthBarPrefab);
            spawnedBar.name = $"HealthBar_{entityID}";

            unitHealthBar = spawnedBar.GetComponent<HealthBar>();
            if (unitHealthBar == null)
            {
                Debug.LogError("[BaseEntity] HealthBar component missing on prefab.");
                return;
            }

            unitHealthBar.SetupTarget(this);
            RefreshHealthBarColor();

            bool hasCurHp = fightProps.TryGetValue(FightPropType.CurHp, out float curHp);
            bool hasMaxHp = fightProps.TryGetValue(FightPropType.MaxHp, out float maxHp);
            if (hasCurHp && hasMaxHp)
            {
                unitHealthBar.UpdateHealthBar(curHp, maxHp);
            }
        }

        private void RefreshHealthBarColor()
        {
            try
            {
                if (unitHealthBar == null) return;
                if (GameClientManager.client?.session?.player == null) return;

                uint myLocalTeamId = GameClientManager.client.session.player.teamId;
                unitHealthBar.Initialize(this.teamID, myLocalTeamId);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[BaseEntity] HealthBar Color crash avoided! Error: {e.Message}");
            }
        }

        private void OnHpChanged()
        {
            bool hasCurHp = fightProps.TryGetValue(FightPropType.CurHp, out float curHp);
            bool hasMaxHp = fightProps.TryGetValue(FightPropType.MaxHp, out float maxHp);

            if (!hasCurHp || !hasMaxHp) return;
            if (unitHealthBar != null) unitHealthBar.UpdateHealthBar(curHp, maxHp);
        }

        public void Move(Position2D pos)
        {
            this.pos = pos;
            transform.position = pos.ToUnityVector();
        }

        public void Damage(uint attackerId, float damage)
        {
            BaseEntity attacker = GameWorld.getEntityById(attackerId);
            if (attacker == null) return;

            if (GameClientManager.client?.session == null) return;
            if (!GameClientManager.client.session.HasAuthorityForEntity(attacker)) return;

            CombatInvocationNotify proto = new CombatInvocationNotify();
            proto.CombatList.Add(new CombatInvokeEntry
            {
                AttackerId = attackerId,
                TargetId = this.entityID,
                Damage = damage
            });

            GameClientManager.client.SendPacket(proto);
        }

        public void Heal(int heal)
        {
        }

        public void CastAbility(int abiliyID)
        {
        }

        protected void CleanupBeforeDestroy()
        {
            if (unitHealthBar != null) Destroy(unitHealthBar.gameObject);

            if (this is Building building && building.buildingID == 1001)
            {
                GameManager.OnBaseDestroyed?.Invoke(this.teamID);
            }
        }

        public abstract SceneEntityInfo ToSceneEntityInfo();
        public abstract void onCreate();
        public abstract void onDestroy();
    }
}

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
        public Enum.EntityType entityType = Enum.EntityType.INVALID; // Assigned in the subclass
        public Position2D pos = Position2D.ZERO; // Position assigned in the World.cs

        public Enum.TerrainType terrainType = Enum.TerrainType.INVALID; // Load from resources, done in subclasses
        public Dictionary<Enum.FightPropType, float> fightProps = new Dictionary<Enum.FightPropType, float>(); // Fill in World.cs
        public List<Skill.Ability> abilities = new List<Skill.Ability>(); // Fill in World.cs
        private HealthBar unitHealthBar;
        public float HPOffsetY = 0.5f;
        public float HPOffsetX = -0.2f;
        public void InitializeEntity(uint controllerID, uint teamID, Position2D pos)
        {
            // entityID = World.getNextEntityId();
            this.controllerID = controllerID;
            this.teamID = teamID;
            this.pos = pos;
        }

        protected virtual void Start()
        {
            SpawnHealthBar();
        }

        public Enum.EntityType getEntityTypeById(uint entityId)
        {
            return (Enum.EntityType)(entityId >> ClientGameConstants.ENTITY_BITWISE_SHIFT_CONSTANT);
        }

        private void SpawnHealthBar()
        {
            GameObject healthBarPrefab = Resources.Load<GameObject>("Prefabs/Resources/HealthBar");

            GameObject spawnedBar = Instantiate(healthBarPrefab);
            spawnedBar.transform.localPosition = new Vector3();
            unitHealthBar = spawnedBar.GetComponent<HealthBar>();
            unitHealthBar.SetupTarget(this.transform, HPOffsetX, HPOffsetY);
        }

        public float GetFightProp(Enum.FightPropType type)
        {
            return fightProps.TryGetValue(type, out float value) ? value : 0f;
        }

        public void SetFightProp(Enum.FightPropType type, float value)
        {
            fightProps[type] = value;
        }

        public void Move(Position2D pos)
        {
            // TODO: Checks bounds and move the unit there
        }

        public void Damage(float damage)
        {
            // [S]
            float curHealthPoints = GetFightProp(Enum.FightPropType.CUR_HP);
            float maxHealthPoints = GetFightProp(Enum.FightPropType.MAX_HP);
            curHealthPoints = Mathf.Max(curHealthPoints - damage, 0);
            SetFightProp(Enum.FightPropType.CUR_HP, curHealthPoints);
            Debug.Log($"HP Update: {curHealthPoints} / {maxHealthPoints}");

            if (unitHealthBar != null)
            {
                unitHealthBar.UpdateHealthBar(curHealthPoints, maxHealthPoints);
            }

            if (curHealthPoints <= 0)
            {
                Die();
            }
            // TODO: [C] Fire deal damage event
        }

        private void Die()
        {
            if (unitHealthBar != null)
            {
                Destroy(unitHealthBar.gameObject);
            }

            onDestroy();
        }

        public void Heal(int heal)
        {
            // [S]
            float curHealthPoints = GetFightProp(Enum.FightPropType.CUR_HP);
            curHealthPoints = Mathf.Min(curHealthPoints + heal, GetFightProp(Enum.FightPropType.MAX_HP));
            SetFightProp(Enum.FightPropType.CUR_HP, curHealthPoints);
            // TODO: [C] Fire heal event
        }

        RetCode CastAbility(int abiliyID)
        {
            // [S]
            // TODO: Implement resource checking if ability cost is 0
            // TODO: Start ability timer
            return RetCode.SUCCESS;
        }

        public abstract SceneEntityInfo ToSceneEntityInfo();

        public abstract void onCreate();

        public abstract void onDestroy();
    }
}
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
        public EntityType entityType = EntityType.Invalid; // Assigned in the subclass
        public Position2D pos = Position2D.ZERO; // Position assigned in the World.cs

        public Enum.TerrainType terrainType = Enum.TerrainType.INVALID; // Load from resources, done in subclasses
        public Dictionary<FightPropType, float> fightProps = new Dictionary<FightPropType, float>(); // Fill in World.cs
        public List<Skill.Ability> abilities = new List<Skill.Ability>(); // Fill in World.cs

        private HealthBar unitHealthBar;
        public float HPOffsetY = 0.5f; // Hardcoded??? Just derived the position dyanmically!
        public float HPOffsetX = -0.2f;

        private readonly List<PositionSnapshot> positionSnapshots = new();
        private const double InterpolationBackTime = 0.10; // 100ms behind

        public void InitializeBase(uint entityId, uint controllerID, uint teamID, Position2D pos)
        {
            this.entityID = entityId;
            this.controllerID = controllerID;
            this.teamID = teamID;
            this.pos = pos;

            transform.position = pos.ToUnityVector();

            double now = Time.timeAsDouble;
            positionSnapshots.Clear();
            positionSnapshots.Add(new PositionSnapshot(pos, now));

            RefreshHealthBarColor();
        }

        protected virtual void Start()
        {
            SpawnHealthBar();
        }

        private void SpawnHealthBar()
        {
            GameObject healthBarPrefab = Resources.Load<GameObject>("Prefabs/Resources/HealthBar");

            GameObject spawnedBar = Instantiate(healthBarPrefab);
            spawnedBar.transform.localPosition = new Vector3();
            unitHealthBar = spawnedBar.GetComponent<HealthBar>();
            unitHealthBar.SetupTarget(this.transform, HPOffsetX, HPOffsetY);

            RefreshHealthBarColor();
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

        protected virtual void Update()
        {
            UpdateInterpolatedPosition();
        }

        public void SetServerPosition(Position2D newServerPos)
        {
            pos = new Position2D(newServerPos.x, newServerPos.y);

            double now = Time.timeAsDouble;
            positionSnapshots.Add(new PositionSnapshot(newServerPos, now));

            if (positionSnapshots.Count > 20)
            {
                positionSnapshots.RemoveAt(0);
            }
        }
        protected virtual void UpdateInterpolatedPosition()
        {
            if (positionSnapshots.Count == 0) return;

            if (positionSnapshots.Count == 1)
            {
                transform.position = positionSnapshots[0].Position.ToUnityVector();
                return;
            }

            double renderTime = Time.timeAsDouble - InterpolationBackTime;

            while (positionSnapshots.Count >= 2 && positionSnapshots[1].Time <= renderTime)
            {
                positionSnapshots.RemoveAt(0);
            }

            if (positionSnapshots.Count >= 2)
            {
                PositionSnapshot from = positionSnapshots[0];
                PositionSnapshot to = positionSnapshots[1];

                double length = to.Time - from.Time;
                float t = 0f;

                if (length > 0.0001)
                {
                    t = (float)((renderTime - from.Time) / length);
                    t = Mathf.Clamp01(t);
                }

                float x = Mathf.Lerp(from.Position.x, to.Position.x, t);
                float y = Mathf.Lerp(from.Position.y, to.Position.y, t);

                transform.position = new Vector3(x, y, 0f);
            }
            else
            {
                transform.position = positionSnapshots[0].Position.ToUnityVector();
            }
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
        }

        public void Move(Position2D pos)
        {
            // TODO: Checks bounds and move the unit there
        }

        public void Damage(float damage)
        {
            // [S]
            float maxHealthPoints = GetFightProp(FightPropType.MaxHp);
            float curHealthPoints = GetFightProp(FightPropType.CurHp);
            curHealthPoints = Mathf.Max(curHealthPoints - damage, 0);
            SetFightProp(FightPropType.CurHp, curHealthPoints);
            if (unitHealthBar != null) unitHealthBar.UpdateHealthBar(curHealthPoints, maxHealthPoints);
            if (curHealthPoints <= 0) Die();
            // TODO: [C] Fire deal damage event
        }

        public void Heal(int heal)
        {
            // [S]
            float curHealthPoints = GetFightProp(FightPropType.CurHp);
            curHealthPoints = Mathf.Min(curHealthPoints + heal, GetFightProp(FightPropType.MaxHp));
            SetFightProp(FightPropType.CurHp, curHealthPoints);
            // TODO: [C] Fire heal event
        }

        Retcode CastAbility(int abiliyID)
        {
            // [S]
            // TODO: Implement resource checking if ability cost is 0
            // TODO: Start ability timer
            return Retcode.Success;
        }

        private void Die()
        {
            if (unitHealthBar != null) Destroy(unitHealthBar.gameObject);

            if (this is Building building && building.buildingID == 1001)
            {
                GameManager.OnBaseDestroyed?.Invoke(this.teamID);
            }

            onDestroy();
        }

        public abstract SceneEntityInfo ToSceneEntityInfo();
        public abstract void onCreate();
        public abstract void onDestroy();

        public struct PositionSnapshot
        {
            public Position2D Position;
            public double Time;

            public PositionSnapshot(Position2D position, double time)
            {
                Position = position;
                Time = time;
            }
        }
    }
}

// using UnityEngine;
// using System.Collections.Generic;
// using TheConquerors.Client.Game.Enum;
// using TheConquerors.Client.Game.Skill;
// using TheConquerors.Client.Game.World;
// using TheConquerors.Shared.Network;

// namespace TheConquerors.Client.Game.Entity
// {
//     public abstract class BaseEntity : MonoBehaviour
//     {
//         public uint entityID = 0;
//         public uint controllerID = 0;
//         public uint teamID = 0;
//         public Enum.EntityType entityType = Enum.EntityType.INVALID; // Assigned in the subclass
//         public Position2D pos = Position2D.ZERO; // Position assigned in the World.cs

//         public Enum.TerrainType terrainType = Enum.TerrainType.INVALID; // Load from resources, done in subclasses
//         public Dictionary<Enum.FightPropType, float> fightProps = new Dictionary<Enum.FightPropType, float>(); // Fill in World.cs
//         public List<Skill.Ability> abilities = new List<Skill.Ability>(); // Fill in World.cs

//         private readonly List<PositionSnapshot> positionSnapshots = new();
//         private const double InterpolationBackTime = 0.10; // 100ms behind

//         public GameObject gameObject;

//         public BaseEntity(uint entityId, uint controllerID, uint teamID, Position2D pos)
//         {
//             this.entityID = entityId;
//             this.controllerID = controllerID;
//             this.teamID = teamID;
//             this.pos = pos;

//             transform.position = pos.ToUnityVector();

//             double now = Time.timeAsDouble;
//             positionSnapshots.Clear();
//             positionSnapshots.Add(new PositionSnapshot(pos, now));
//         }

//         protected virtual void Start()
//         {
//             SpawnHealthBar();
//         }

//         protected virtual void Update()
//         {
//             UpdateInterpolatedPosition();
//         }

//         public void SetServerPosition(Position2D newServerPos)
//         {
//             pos = new Position2D(newServerPos.x, newServerPos.y);

//             double now = Time.timeAsDouble;
//             positionSnapshots.Add(new PositionSnapshot(newServerPos, now));

//             if (positionSnapshots.Count > 20)
//             {
//                 positionSnapshots.RemoveAt(0);
//             }
//         }
//         protected virtual void UpdateInterpolatedPosition()
//         {
//             if (positionSnapshots.Count == 0) return;

//             if (positionSnapshots.Count == 1)
//             {
//                 transform.position = positionSnapshots[0].Position.ToUnityVector();
//                 return;
//             }

//             double renderTime = Time.timeAsDouble - InterpolationBackTime;

//             while (positionSnapshots.Count >= 2 && positionSnapshots[1].Time <= renderTime)
//             {
//                 positionSnapshots.RemoveAt(0);
//             }

//             if (positionSnapshots.Count >= 2)
//             {
//                 PositionSnapshot from = positionSnapshots[0];
//                 PositionSnapshot to = positionSnapshots[1];

//                 double length = to.Time - from.Time;
//                 float t = 0f;

//                 if (length > 0.0001)
//                 {
//                     t = (float)((renderTime - from.Time) / length);
//                     t = Mathf.Clamp01(t);
//                 }

//                 float x = Mathf.Lerp(from.Position.x, to.Position.x, t);
//                 float y = Mathf.Lerp(from.Position.y, to.Position.y, t);

//                 transform.position = new Vector3(x, y, 0f);
//             }
//             else
//             {
//                 transform.position = positionSnapshots[0].Position.ToUnityVector();
//             }
//         }

//         public EntityType getEntityTypeById(uint entityId)
//         {
//             return (Enum.EntityType)(entityId >> ClientGameConstants.ENTITY_BITWISE_SHIFT_CONSTANT);
//         }

//         public float GetFightProp(Enum.FightPropType type)
//         {
//             return fightProps.TryGetValue(type, out float value) ? value : 0f;
//         }

//         public void SetFightProp(Enum.FightPropType type, float value)
//         {
//             fightProps[type] = value;
//         }

//         public void Move(Position2D pos)
//         {
//             // TODO: Checks bounds and move the unit there
//         }

//         public void Damage(int damage)
//         {
//             // [S]
//             float curHealthPoints = GetFightProp(Enum.FightPropType.CUR_HP);
//             curHealthPoints = Mathf.Max(curHealthPoints - damage, 0);
//             SetFightProp(FightPropType.CurHp, curHealthPoints);
//             if (unitHealthBar != null) unitHealthBar.UpdateHealthBar(curHealthPoints, maxHealthPoints);
//             if (curHealthPoints <= 0) Die();
//             // TODO: [C] Fire deal damage event
//         }

//         public void Heal(int heal)
//         {
//             // [S]
//             float curHealthPoints = GetFightProp(Enum.FightPropType.CUR_HP);
//             curHealthPoints = Mathf.Min(curHealthPoints + heal, GetFightProp(Enum.FightPropType.MAX_HP));
//             SetFightProp(Enum.FightPropType.CUR_HP, curHealthPoints);
//             // TODO: [C] Fire heal event
//         }

//         RetCode CastAbility(int abiliyID)
//         {
//             // [S]
//             // TODO: Implement resource checking if ability cost is 0
//             // TODO: Start ability timer
//             return RetCode.SUCCESS;
//         }

//         public abstract SceneEntityInfo ToSceneEntityInfo();
//         public abstract void onCreate();
//         public abstract void onDestroy();

//         public struct PositionSnapshot
//         {
//             public Position2D Position;
//             public double Time;

//             public PositionSnapshot(Position2D position, double time)
//             {
//                 Position = position;
//                 Time = time;
//             }
//         }
//     }
// }
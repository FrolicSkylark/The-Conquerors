using UnityEngine;
using System.Collections.Generic;

public abstract class BaseEntity : MonoBehaviour {
    public int entityID = 0;
    public int controllerID = 0;
    public int teamID = 0;
    private EntityType entityType = EntityType.INVALID;
    private Position2D pos = Position2D.ZERO;

    private TerrainType terrainType = TerrainType.INVALID;
    private Dictionary<FightPropType, float> fightProps = new Dictionary<FightPropType, float>();
    private List<Ability> abilities = new List<Ability>();

    public float GetFightProp(FightPropType type) {
        return fightProps.TryGetValue(type, out float value) ? value : 0f;
    }

    public void SetFightProp(FightPropType type, float value) {
        fightProps[type] = value;
    }

    void Awake() {
        // TODO: Load from resources
    }

    void Start() {
    }

    void Update() {
    }

    void Move(Position2D pos) {
        // TODO: Checks bounds and move the unit there
    }

    void Damage(int damage) {
        // [S]
        float curHealthPoints = GetFightProp(FightPropType.CUR_HP);
        curHealthPoints = Mathf.Max(curHealthPoints - damage, 0);
        SetFightProp(FightPropType.CUR_HP, curHealthPoints);

        if (curHealthPoints <= 0) {
            //TODO: Destroy itself
        }
        // TODO: [C] Fire deal damage event
    }

    void Heal(int heal) {
        // [S]
        float curHealthPoints = GetFightProp(FightPropType.CUR_HP);
        curHealthPoints = Mathf.Min(curHealthPoints + heal, GetFightProp(FightPropType.MAX_HP));
        SetFightProp(FightPropType.CUR_HP, curHealthPoints);
        // TODO: [C] Fire heal event
    }

    RetCode castAbility(int abiliyID) {
        // [S]
        // TODO: Implement resource checking if ability cost is 0
        // TODO: Start ability timer
        return RetCode.SUCCESS;
    }
}

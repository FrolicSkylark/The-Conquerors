using UnityEngine;

public class Area : BaseEntity {
    private int areaID { get; } = 0;
    private AreaType areaType { get; } = AreaType.INVALID;
    private TargetType target = TargetType.INVALID;
    
    void Start() {
        
    }

    void Update() {
        
    }

    bool isInRegion(Position2D pos) {
        // TODO: Switch case for each area type

        return true;
    }
}

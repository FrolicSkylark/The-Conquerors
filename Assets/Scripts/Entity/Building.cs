using UnityEngine;

public class Building : BaseEntity {
    private int buildingID { get; } = 0;

    void Start() {
        
    }

    void Update() {
        
    }

    RetCode place(Position2D pos) {
        // TODO: Implement placement snap and checking the terrain
        return RetCode.SUCCESS;
    }

    
}

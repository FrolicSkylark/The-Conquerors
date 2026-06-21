using UnityEngine;
using System.Collections.Generic;
using System;
using TheConquerors.Client.Data;
using TheConquerors.Client.Game.Entity;
using TheConquerors.Client.Game.World;
using TheConquerors.Client.Data.Excel;

public class BuildingSpawn : MonoBehaviour
{
    [Header("ID")]
    [SerializeField] public uint buildingId;

    public Building building;
    public List<uint> spawnableUnitsID = new();
    private bool isSpawning = false;
    private float currentTimer = 0f;
    private float trainingTime = 0f;
    private Queue<uint> trainingQueue = new();
    private uint spawnId = 0;

    public static event Action<BuildingSpawn> OnBuildingSelected;
    public static event Action OnBuildingDeselected;

    public void Initialize(Building building)
    {
        this.building = building;
        buildingId = building.buildingID;
        if (GameData.buildingDataMap.ContainsKey(buildingId))
        {
            spawnableUnitsID = GameData.buildingDataMap[buildingId].spawnables;
        }
        else
        {
            Debug.LogError($"Building ID {buildingId} not found in GameData!");
        }
    }

    private void Update()
    {
        if (isSpawning)
        {
            currentTimer += Time.deltaTime;
            if (currentTimer >= trainingTime) FinishSpawningUnit();
        }
    }

    public void StartSpawningUnit(uint troopId, int count)
    {
        if (!spawnableUnitsID.Contains(troopId)) return;
        for (int i = 0; i < count; i++) trainingQueue.Enqueue(troopId);
        BeginNextInQueue();
    }

    public void BeginNextInQueue()
    {
        if (trainingQueue.Count == 0) return;

        spawnId = trainingQueue.Dequeue();
        trainingTime = DebugConstants.IS_INSTANT_TRAINING ? 0f : GameData.troopDataMap[spawnId].trainingTime;
        currentTimer = 0f;
        isSpawning = true;
    }

    private void FinishSpawningUnit()
    {
        isSpawning = false;
        TroopData data = GameData.troopDataMap[spawnId];
        GameObject prefabToSpawn = Resources.Load<GameObject>(data.prefabPath);
        float theta = UnityEngine.Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float spawnOffsetX = Mathf.Cos(theta) * ClientGameConstants.SPAWN_RADIUS;
        float spawnOffsetY = Mathf.Sin(theta) * ClientGameConstants.SPAWN_RADIUS;
        Vector3 spawnPosition = transform.position + new Vector3(spawnOffsetX, spawnOffsetY, 0f);
        GameObject spawnedUnit = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);

        Troop entity = spawnedUnit.GetComponent<Troop>();
        if (entity == null)
        {
            entity = spawnedUnit.AddComponent<Troop>();
        }
        entity.InitializeTroop(1, 1, Position2D.FromUnityVector(spawnPosition), spawnId);

        GameWorld.addEntity(entity);
        BeginNextInQueue();
    }

    public void SelectBuilding()
    {
        if (isSpawning) return;
        OnBuildingSelected?.Invoke(this);
    }

    public static void DeselectBuilding()
    {
        OnBuildingDeselected?.Invoke();
    }
}
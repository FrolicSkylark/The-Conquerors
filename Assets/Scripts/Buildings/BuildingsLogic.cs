using UnityEngine;
using System.Collections.Generic;
using System;
using TheConquerors.Client.Data;

public class BuildingsLogic : MonoBehaviour
{
    [Header("ID")]
    [SerializeField] public int buildingId = 1001;

    public List<int> spawnableUnitsID = new List<int>();
    public int size;
    private bool isSpawning = false;
    private float currentTimer = 0f;
    private float trainingTime = 0f;
    private Queue<int> trainingQueue = new Queue<int>();
    private int spawnID = -1;

    public static event Action<BuildingsLogic> OnBuildingSelected;
    public static event Action OnBuildingDeselected;

    private void Awake()
    {
        if (GameData.buildingDataMap.ContainsKey(buildingId))
        {
            spawnableUnitsID = GameData.buildingDataMap[buildingId].spawnables;
            size = spawnableUnitsID.Count;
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

    public void StartSpawningUnit(int unitIndex, int count)
    {
        if (unitIndex < 0 || unitIndex >= size) return;
        for (int i = 0; i < count; i++) trainingQueue.Enqueue(unitIndex);
        BeginNextInQueue();
    }

    public void BeginNextInQueue()
    {
        if (trainingQueue.Count == 0) return;

        spawnID = trainingQueue.Dequeue();
        trainingTime = GameData.troopDataMap[spawnableUnitsID[spawnID]].trainingTime;
        currentTimer = 0f;
        isSpawning = true;
    }

    private void FinishSpawningUnit()
    {
        GameObject prefabToSpawn = Resources.Load<GameObject>(GameData.troopDataMap[spawnableUnitsID[spawnID]].prefabPath);
        isSpawning = false;
        float theta = UnityEngine.Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float spawnOffsetX = Mathf.Cos(theta) * ClientGameConstants.SPAWN_RADIUS;
        float spawnOffsetY = Mathf.Sin(theta) * ClientGameConstants.SPAWN_RADIUS;
        Vector3 spawnPosition = transform.position + new Vector3(spawnOffsetX, spawnOffsetY, 0f);

        Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);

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
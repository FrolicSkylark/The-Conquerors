using UnityEngine;
//using System.Collections;
using System.Collections.Generic;
using System;

public class BuildingsLogic : MonoBehaviour
{
    [Header("Unit Production")]
    public List<GameObject> spawnableUnits;

    private bool isSpawning = false;
    private float currentTimer = 0f;
    private int spawningUnitIndex = -1;
    private float trainingTime = 0f;
    private Queue<int> trainingQueue = new Queue<int>();

    public static event Action<BuildingsLogic> OnBuildingSelected;
    public static event Action OnBuildingDeselected;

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
        if (unitIndex < 0 || unitIndex >= spawnableUnits.Count) return;
        for (int i = 0; i < count; i++) trainingQueue.Enqueue(unitIndex);
        BeginNextInQueue();
    }

    public void BeginNextInQueue()
    {
        if (trainingQueue.Count == 0) return;

        int nextUnitIndex = trainingQueue.Dequeue();
        GameObject prefabToSpawn = spawnableUnits[nextUnitIndex];
        TroopLogic stats = prefabToSpawn.GetComponent<TroopLogic>();

        if (stats != null)
        {
            trainingTime = stats.timeToSpawn;
            spawningUnitIndex = nextUnitIndex;
            currentTimer = 0f;
            isSpawning = true;
        }
    }

    private void FinishSpawningUnit()
    {
        isSpawning = false;
        float theta = UnityEngine.Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float spawnOffsetX = Mathf.Cos(theta) * ClientGameConstants.SPAWN_RADIUS;
        float spawnOffsetY = Mathf.Sin(theta) * ClientGameConstants.SPAWN_RADIUS;
        Vector3 spawnPosition = transform.position + new Vector3(spawnOffsetX, spawnOffsetY, 0f);

        Instantiate(spawnableUnits[spawningUnitIndex], spawnPosition, Quaternion.identity);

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
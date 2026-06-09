using UnityEngine;
//using System.Collections;
using System.Collections.Generic;
using System;

public class BuildingsLogic : MonoBehaviour
{

    [Header("Placement Rules")]
    public List<char> invalidTiles = new List<char> { '.', 'W' };

    [Header("Unit Production")]
    public List<GameObject> spawnableUnits;
    public float spawnOffsetY = -0.2f;
    public float spawnOffsetX = 0f;

    private bool isSpawning = false;
    private float currentTimer = 0f;
    private int spawningUnitIndex = -1;
    private float trainingTime = 0f;
    private Queue<int> trainingQueue = new Queue<int>();

    public static event Action<BuildingsLogic> OnBuildingSelected;
    public static event Action OnBuildingDeselected;

    private void Update()
    {
        if (!isSpawning && trainingQueue.Count > 0)
        {
            BeginNextInQueue();
        }

        if (isSpawning)
        {
            currentTimer += Time.deltaTime;

            if (currentTimer >= trainingTime)
            {
                FinishSpawningUnit();
            }
        }
    }

    public void StartSpawningUnit(int unitIndex, int count)
    {
        if (unitIndex < 0 || unitIndex >= spawnableUnits.Count) return;

        for (int i = 0; i < count; i++)
        {
            trainingQueue.Enqueue(unitIndex);
        }
    }

    private void BeginNextInQueue()
    {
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

    public void SelectBuilding()
    {
        if (isSpawning) return;
        OnBuildingSelected?.Invoke(this);
    }

    public static void DeselectBuilding()
    {
        OnBuildingDeselected?.Invoke();
    }

    public void StartSpawningUnit(int unitIndex)
    {
        if (unitIndex < 0 || unitIndex >= spawnableUnits.Count) return;

        if (isSpawning) return;
        GameObject prefabToSpawn = spawnableUnits[unitIndex];
        TroopLogic stats = prefabToSpawn.GetComponent<TroopLogic>();

        if (stats != null)
        {
            trainingTime = stats.timeToSpawn;
        }

        spawningUnitIndex = unitIndex;
        currentTimer = 0f;
        isSpawning = true;
    }

    private void FinishSpawningUnit()
    {
        isSpawning = false;
        Vector3 spawnPosition = transform.position + new Vector3(spawnOffsetX, spawnOffsetY, 0);
        Instantiate(spawnableUnits[spawningUnitIndex], spawnPosition, Quaternion.identity);
        spawningUnitIndex = -1;
    }
}

using UnityEngine;
//using System.Collections;
using System.Collections.Generic;
using System;

public class BuildingsLogic : MonoBehaviour
{
    [Header("Placement Rules")]
    public List<char> invalidTiles = new List<char> { ' ', 'W' };

    [Header("Unit Production")]
    public List<GameObject> spawnableUnits;

    [Tooltip("How many seconds does it take to train a unit?")]
    public float timeToSpawn = 3f;

    private bool isSpawning = false;
    private float currentTimer = 0f;
    private int spawningUnitIndex = -1;

    public static event Action<BuildingsLogic> OnBuildingSelected;
    public static event Action OnBuildingDeselected;

    private void Update()
    {
        if (isSpawning)
        {
            currentTimer += Time.deltaTime;

            if (currentTimer >= timeToSpawn)
            {
                FinishSpawningUnit();
            }
        }
    }

    public void SelectBuilding()
    {
        OnBuildingSelected?.Invoke(this);
    }

    public static void DeselectBuilding()
    {
        OnBuildingDeselected?.Invoke();
    }

    public void StartSpawningUnit(int unitIndex)
    {
        if (unitIndex < 0 || unitIndex >= spawnableUnits.Count) return;

        if (isSpawning)
        {
            Debug.Log("Already training a unit! Please wait.");
            return;
        }


        spawningUnitIndex = unitIndex;
        currentTimer = 0f;
        isSpawning = true;

        Debug.Log($"Training {spawnableUnits[unitIndex].name}...");
    }

    private void FinishSpawningUnit()
    {
        isSpawning = false;

        Vector3 spawnPosition = transform.position + new Vector3(0, -0.2f, 0);
        Instantiate(spawnableUnits[spawningUnitIndex], spawnPosition, Quaternion.identity);
        spawningUnitIndex = -1;
    }
}

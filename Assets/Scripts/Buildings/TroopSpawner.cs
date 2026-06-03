using UnityEngine;
using System.Collections;

public class TroopSpawner : MonoBehaviour
{
    [Header("Spawning Settings")]
    public GameObject troopPrefab;
    public float spawnInterval = 5f;
    public int maxTroops = 5;

    [Header("Spawn Location")]
    public Transform spawnPoint;

    private int currentTroops = 0;

    private void Start()
    {
        // Start timer to spawn troops at regular intervals
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (currentTroops < maxTroops && troopPrefab != null)
            {
                SpawnTroop();
            }
        }
    }

    private void SpawnTroop()
    {
        // spawn point, or default to the center of the building
        Vector3 spawnPos = spawnPoint != null ? spawnPoint.position : transform.position;
        GameObject newTroop = Instantiate(troopPrefab, spawnPos, Quaternion.identity);
        SetTroopSorting(newTroop, "Troops", 11);
        currentTroops++;
    }

    public void TroopDied()
    {
        currentTroops--;
    }

    private void SetTroopSorting(GameObject obj, string layerName, int order)
    {
        if (obj == null) return;

        SpriteRenderer[] renderers = obj.GetComponentsInChildren<SpriteRenderer>();

        foreach (SpriteRenderer sr in renderers)
        {
            sr.sortingLayerName = layerName;
            sr.sortingOrder = order;
        }
    }
}

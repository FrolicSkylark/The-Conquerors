using UnityEngine;
using System.Collections.Generic;

public class BuildingsLogic : MonoBehaviour
{
    [Header("Spawnable Troops")]
    public List<GameObject> spawnableUnits;

    [Header("Building invalid tiles")]
    public List<char> invalidTiles = new List<char> { ' ', 'W' };
}

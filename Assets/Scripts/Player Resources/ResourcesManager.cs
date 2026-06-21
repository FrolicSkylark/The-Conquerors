using UnityEngine;
using System;

public class ResourcesManager : MonoBehaviour
{
    public static ResourcesManager Instance { get; private set; }

    [Header("Gold")]
    [SerializeField] private int startingGold = 5000;
    private float currentGold;

    public static event Action<int> OnGoldChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this);
        else Instance = this;
    }

    // Starting gold
    private void Start()
    {
        currentGold = startingGold;
        OnGoldChanged?.Invoke((int)currentGold);
    }

    // Mining Rigs call this
    public void AddGold(float amount)
    {
        currentGold += amount;
        OnGoldChanged?.Invoke((int)currentGold);
    }

    // Check whether can afford stuff, if yes, then buy stuff
    public bool SpendGold(float amount)
    {
        if (currentGold >= amount)
        {
            currentGold -= amount;
            OnGoldChanged?.Invoke((int)currentGold);
            return true;
        }

        // Purchase denied
        return false;
    }
}

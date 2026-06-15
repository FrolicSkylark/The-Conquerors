using UnityEngine;
using System;

public class ResourcesManager : MonoBehaviour
{
    public static ResourcesManager Instance { get; private set; }

    [Header("Gold")]
    [SerializeField] private int startingGold = 500;
    private int currentGold;

    public static event Action<int> OnGoldChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this);
        else Instance = this;
    }

    //Starting gold
    private void Start()
    {
        currentGold = startingGold;
        OnGoldChanged?.Invoke(currentGold);
    }

    //Mining Rigs call this
    public void AddGold(int amount)
    {
        currentGold += amount;
        OnGoldChanged?.Invoke(currentGold);
    }

    //Check whether can afford stuff, if yes, then buy stuff
    public bool SpendGold(int amount)
    {
        if (currentGold >= amount)
        {
            currentGold -= amount;
            OnGoldChanged?.Invoke(currentGold);
            return true;
        }

        //Purchase denied
        return false;
    }
}

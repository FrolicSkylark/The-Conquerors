using UnityEngine;
using System;

public class ResourcesManager : MonoBehaviour
{
    public static ResourcesManager Instance { get; private set; }

    [Header("Gold")]
    public int currentGold;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this);
        else Instance = this;
    }

    //Starting gold
    private void Start()
    {
        currentGold = ClientGameConstants.INITIAL_GOLD;
        ResourcesUI.UpdateGoldDisplay(currentGold);
    }

    //Mining Rigs call this
    public void AddGold(int amount)
    {
        currentGold += amount;
        ResourcesUI.UpdateGoldDisplay(currentGold);
    }


    public bool IsCanAfford(int amount)
    {
        if (currentGold >= amount) return true;
        else return false;
    }

    //Check whether can afford stuff, if yes, then buy stuff
    public void SpendGold(int amount)
    {
        if (!IsCanAfford(amount)) return;
        currentGold -= amount;
        ResourcesUI.UpdateGoldDisplay(currentGold);
    }
}

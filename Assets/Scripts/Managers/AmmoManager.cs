using UnityEngine;
using System;

// Inspector'da görebilmek için oluþturduðumuz veri yapýsý
[System.Serializable]
public struct AmmoConfig
{
    public AmmoType ammoType;
    public int startingAmmo;
    public int maxCapacity;
}

public class AmmoManager : MonoBehaviour
{
    public static AmmoManager Instance;

    public event Action<AmmoType, int> OnAmmoAmountChanged;

    [Header("Cephane Baþlangýç Ayarlarý")]
    public AmmoConfig[] ammoSettings;

    private int[] currentAmmoState;
    private int[] maxAmmoState;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        InitializeAmmoPools();
    }

    private void InitializeAmmoPools()
    {
        int typeCount = Enum.GetNames(typeof(AmmoType)).Length;
        currentAmmoState = new int[typeCount];
        maxAmmoState = new int[typeCount];

        // Inspector'dan girilen ayarlarý performanslý Array'e aktar
        if (ammoSettings != null)
        {
            foreach (var config in ammoSettings)
            {
                if (config.ammoType == AmmoType.None) continue;

                int index = (int)config.ammoType;
                maxAmmoState[index] = config.maxCapacity;
                currentAmmoState[index] = Mathf.Min(config.startingAmmo, config.maxCapacity);
            }
        }
    }

    public int GetAmmo(AmmoType type)
    {
        if (type == AmmoType.None) return 0;
        return currentAmmoState[(int)type];
    }

    public bool HasEnoughAmmo(AmmoType type, int amount)
    {
        if (type == AmmoType.None) return true;
        return currentAmmoState[(int)type] >= amount;
    }

    public void ConsumeAmmo(AmmoType type, int amount)
    {
        if (type == AmmoType.None) return;

        int index = (int)type;
        currentAmmoState[index] = Mathf.Max(0, currentAmmoState[index] - amount);

        OnAmmoAmountChanged?.Invoke(type, currentAmmoState[index]);
    }

    public bool TryAddAmmo(AmmoType type, int amount)
    {
        if (type == AmmoType.None) return false;

        int index = (int)type;

        if (currentAmmoState[index] >= maxAmmoState[index]) return false;

        currentAmmoState[index] = Mathf.Min(currentAmmoState[index] + amount, maxAmmoState[index]);
        OnAmmoAmountChanged?.Invoke(type, currentAmmoState[index]);
        return true;
    }

    public int GetMaxAmmoCapacity(AmmoType type)
    {
        if (type == AmmoType.None) return 0;
        return maxAmmoState[(int)type];
    }
}
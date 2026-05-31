using UnityEngine;

// Mermi Tipleri (Global erişim için en üste veya ayrı bir scripte konulmalı)
public enum AmmoType
{
    None = 0,       // Bıçak veya sınırsız mermili temel silahlar için
    Light_9mm = 1,  // Tabanca, Hafif Makineli
    Heavy_762 = 2,  // Taarruz Tüfekleri, Sniper
    Shells = 3      // Pompalı
}

[CreateAssetMenu(fileName = "WeaponSO", menuName = "Scriptable Objects/WeaponSO")]
public class WeaponSO : ScriptableObject
{
    [Header("Temel Bilgiler")]
    public string weaponName;
    public int price;
    public Sprite weaponIcon;
    public GameObject weaponPrefab;

    [Header("Saldırı (Combat)")]
    public int damage = 1;
    public float fireRate = 0.5f;
    public bool isAutomatic = false;
    public GameObject hitVFX;

    [Header("Bölgesel Hasar Çarpanları")]
    public float headMultiplier = 2.0f;
    public float bodyMultiplier = 1.0f;
    public float limbMultiplier = 0.5f;

    [Header("Cephane (Ammo Config)")]
    [Tooltip("Bu silahın AmmoManager'dan çekeceği mermi tipi")]
    public AmmoType requiredAmmoType;
    public int magCapacity = 30;
    public float reloadTime = 1.5f;

    [Header("Market Ekonomisi")]
    [Tooltip("Marketten bu mermi alınırken harcanacak baz altın miktarı")]
    public int ammoCostPerPurchase = 20;
    [Tooltip("Markette tek satın alımda çantaya eklenecek mermi miktarı")]
    public int ammoAmountPerPurchase = 30;

    [Header("Game Feel & Ses")]
    public string SilahSesi;
    public WeaponRecoilProfile recoilProfile;
}
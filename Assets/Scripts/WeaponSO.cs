using UnityEngine;


[CreateAssetMenu(fileName ="WeaponSO", menuName ="Scriptable Objects/WeaponSO")] 
public class WeaponSO : ScriptableObject
{
   public GameObject hitVFX;
    public int damage = 1;
    public string weaponName;
    public int price;
    public Sprite weaponIcon;
    public GameObject weaponPrefab;
    public float fireRate = 0.5f;
    public bool isAutomatic = false;
    //public bool isUnlocked;
    public int magCapacity = 30;     
    public int maxTotalAmmo = 120;  
    public float reloadTime = 1.5f;


    [Header("Ses Ayarlar�")]
    public string SilahSesi;

    [Header("Game Feel")]
    public WeaponRecoilProfile recoilProfile;

    [Header("B�lgesel Hasar �arpanlar�")]
    public float headMultiplier = 2.0f;
    public float bodyMultiplier = 1.0f;
    public float limbMultiplier = 0.5f;

}

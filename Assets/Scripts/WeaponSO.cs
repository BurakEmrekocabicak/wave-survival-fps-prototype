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
    public bool isUnlocked;
















}

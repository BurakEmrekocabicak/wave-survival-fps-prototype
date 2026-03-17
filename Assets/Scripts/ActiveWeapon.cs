using StarterAssets;
using UnityEngine;

public class ActiveWeapon : MonoBehaviour
{
    [Header("Silah Verileri")]
    [Tooltip("Sýrasýyla silahlarýn verileri (0: Pistol, 1: Machine Gun)")]
    [SerializeField] WeaponSO[] weaponDatas;                                      

    StarterAssetsInputs starterAssetsInputs;
    Weapon currentWeapon;
    float timesSinceLastShot = 0f;
    Animator animator;

    int currentWeaponIndex = 0;
    const string SHOOT_STRING = "Shoot";

    private void Awake()
    {
        starterAssetsInputs = GetComponentInParent<StarterAssetsInputs>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        SilahiKusan(currentWeaponIndex);
    }

    void Update()
    {
        timesSinceLastShot += Time.deltaTime;

        HandleWeaponSwitch();
        HandleShoot();
    }
    void HandleWeaponSwitch()
    {
  
        int previousSelected = currentWeaponIndex;

        // Fare tekerleði ile geçiþ
        if (Input.GetAxis("Mouse ScrollWheel") > 0f)
        {
            currentWeaponIndex++;
            if (currentWeaponIndex >= transform.childCount) currentWeaponIndex = 0;
        }
        else if (Input.GetAxis("Mouse ScrollWheel") < 0f)
        {
            currentWeaponIndex--;
            if (currentWeaponIndex < 0) currentWeaponIndex = transform.childCount - 1;
        }

       
        if (Input.GetKeyDown(KeyCode.Alpha1)) currentWeaponIndex = 0;        
        //1-2 geçiþ
        if (Input.GetKeyDown(KeyCode.Alpha2) && transform.childCount > 1)

            if (weaponDatas[1].isUnlocked == true)
            {
                currentWeaponIndex = 1; 
            }

 
        if (previousSelected != currentWeaponIndex)
        {
            SilahiKusan(currentWeaponIndex);
        }
    }

    void SilahiKusan(int index)
    {
        // ActiveWeapon'un altýndaki tüm çocuklarý (silahlarý) dön ve sadece seçileni aktif et
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(i == index);
        }

        // Aktif olan silahýn kodunu (Weapon.cs) al ve bekleme süresini sýfýrla
        currentWeapon = transform.GetChild(index).GetComponent<Weapon>();
        timesSinceLastShot = 0f;
    }

    void HandleShoot()
    {
        if (!starterAssetsInputs.shoot) return;
        WeaponSO currentSO = weaponDatas[currentWeaponIndex];

        if (timesSinceLastShot > currentSO.fireRate)
        {
            currentWeapon.Shoot(currentSO);
            animator.Play(SHOOT_STRING, 0, 0f);
            timesSinceLastShot = 0f;
        }
        if (!currentSO.isAutomatic)
        {
            starterAssetsInputs.shoot = false;
        }
    }
}
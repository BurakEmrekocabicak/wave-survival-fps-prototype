using StarterAssets;
using UnityEngine;

public class ActiveWeapon : MonoBehaviour
{
   
    [SerializeField] WeaponSO[] weaponDatas;

    StarterAssetsInputs starterAssetsInputs;
    Weapon currentWeapon;
    float timesSinceLastShot = 0f;

    int currentWeaponIndex = 0;

    private void Awake()
    {
        starterAssetsInputs = GetComponentInParent<StarterAssetsInputs>();
    }

    void Start()
    {
      //silahlari oyunun basinda doldur
        for (int i = 0; i < transform.childCount; i++)
        {
            if (i < weaponDatas.Length)
            {
                Weapon w = transform.GetChild(i).GetComponent<Weapon>();
                w.InitializeWeaponData(weaponDatas[i]);
            }
        }

        SilahiKusan(currentWeaponIndex);
    }

    void Update()
    {
        timesSinceLastShot += Time.deltaTime;

        HandleWeaponSwitch();
        HandleShoot();
        HandleReload(); 
    }

    void HandleReload()
    {
        if (Input.GetKeyDown(KeyCode.R) && currentWeapon != null)
        {
            currentWeapon.TryReload();
        }
    }

    void HandleWeaponSwitch()
    {
        int previousSelected = currentWeaponIndex;

        if (Input.GetAxis("Mouse ScrollWheel") > 0f) SonrakiAcikSilahaGec();
        else if (Input.GetAxis("Mouse ScrollWheel") < 0f) OncekiAcikSilahaGec();

        for (int i = 0; i < weaponDatas.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                if (i < transform.childCount && weaponDatas[i].isUnlocked)
                {
                    currentWeaponIndex = i;
                }
            }
        }

        if (previousSelected != currentWeaponIndex)
        {
            SilahiKusan(currentWeaponIndex);
        }
    }

    void SonrakiAcikSilahaGec()
    {
        int denemeSayisi = 0;
        do
        {
            currentWeaponIndex++;
            if (currentWeaponIndex >= weaponDatas.Length) currentWeaponIndex = 0;
            denemeSayisi++;
        }
        while (!weaponDatas[currentWeaponIndex].isUnlocked && denemeSayisi < weaponDatas.Length);
    }

    void OncekiAcikSilahaGec()
    {
        int denemeSayisi = 0;
        do
        {
            currentWeaponIndex--;
            if (currentWeaponIndex < 0) currentWeaponIndex = weaponDatas.Length - 1;
            denemeSayisi++;
        }
        while (!weaponDatas[currentWeaponIndex].isUnlocked && denemeSayisi < weaponDatas.Length);
    }

    void SilahiKusan(int index)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(i == index);
        }

        currentWeapon = transform.GetChild(index).GetComponent<Weapon>();
        timesSinceLastShot = 0f;
    }

    void HandleShoot()
    {
        if (!starterAssetsInputs.shoot) return;

        WeaponSO currentSO = weaponDatas[currentWeaponIndex];

        if (timesSinceLastShot > currentSO.fireRate)
        {
            currentWeapon.Shoot();
            timesSinceLastShot = 0f;
        }

        if (!currentSO.isAutomatic)
        {
            starterAssetsInputs.shoot = false;
        }
    }
}
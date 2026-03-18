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

        if (Input.GetAxis("Mouse ScrollWheel") > 0f)
        {
            SonrakiAcikSilahaGec();
        }
        else if (Input.GetAxis("Mouse ScrollWheel") < 0f)
        {
            OncekiAcikSilahaGec();
        }

       
        // Kaç tane silah varsa, o kadar tuþu otomatik kontrol edecek
        for (int i = 0; i < weaponDatas.Length; i++)
        {
          
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                                                         // Silah listeyi aþmýyorsa ve kilitliyse (satýn alýnmýþsa) geç
                if (i < transform.childCount && weaponDatas[i].isUnlocked)
                {
                    currentWeaponIndex = i;
                }
            }
        }

        // Eðer index deðiþtiyse yeni silahý eline al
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

    // Tekerlek geri: Sadece isUnlocked == true olanlarý bulana kadar döner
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
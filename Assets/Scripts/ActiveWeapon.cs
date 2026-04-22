using StarterAssets;
using UnityEngine;

public class ActiveWeapon : MonoBehaviour
{
    //[SerializeField] WeaponSO[] weaponDatas;

    [Header("Merkez Veritabaný")]
    public SilahVeritabaniSO veritabani;

    StarterAssetsInputs starterAssetsInputs;
    Weapon currentWeapon;
    float timesSinceLastShot = 0f;
    int currentWeaponIndex = 0;
    bool isWeaponActive = true;

    private void Awake()
    {
        starterAssetsInputs = GetComponentInParent<StarterAssetsInputs>();
    }

    private void OnEnable()
    {
        EventManager.Player.OnSilahSecildi += SilahiKusan;
        EventManager.Shop.OnTuzakSecildi += TuzakKusanildigindaSilahiGizle;
    }

    private void OnDisable()
    {
        EventManager.Player.OnSilahSecildi -= SilahiKusan;
        EventManager.Shop.OnTuzakSecildi -= TuzakKusanildigindaSilahiGizle;
    }

    void Start()
    {
        // Silahlarý artýk merkez veritabanýndan dolduruyoz
        for (int i = 0; i < transform.childCount; i++)
        {
            if (i < veritabani.tumSilahlar.Length)
            {
                Weapon w = transform.GetChild(i).GetComponent<Weapon>();
                w.InitializeWeaponData(veritabani.tumSilahlar[i]);
            }
        }
    }

    void Update()
    {
        if (!isWeaponActive) return;

        timesSinceLastShot += Time.deltaTime;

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

    void SilahiKusan(int index)
    {
        isWeaponActive = true;
        currentWeaponIndex = index;

        if (currentWeapon != null)
        {
            Animator anim = currentWeapon.GetComponentInChildren<Animator>();
            if (anim != null)
            {
                anim.ResetTrigger("AtesEt");
                anim.ResetTrigger("Reload");
                anim.Play("Idle", 0, 0f);
            }
        }

        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(i == index);
        }

        currentWeapon = transform.GetChild(index).GetComponent<Weapon>();
        timesSinceLastShot = 0f;
    }

    void TuzakKusanildigindaSilahiGizle(TrapSO trap, int miktar)
    {
        isWeaponActive = false;
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(false);
        }
    }

    void HandleShoot()
    {
        if (currentWeapon == null || veritabani == null || veritabani.tumSilahlar.Length == 0) return;

        if (!starterAssetsInputs.shoot) return;
        WeaponSO currentSO = veritabani.tumSilahlar[currentWeaponIndex];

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
using UnityEngine;

public class ActiveWeapon : MonoBehaviour
{
    public static ActiveWeapon Instance;

    [Header("Şu Anki Aktif Silah")]
    public Weapon currentWeapon;

    private float nextTimeToFire = 0f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void OnEnable()
    {
        EventManager.Player.OnSilahSecildi += SilahDegistir;

        // Yeni: Tuzak seçildiğinde silahları gizle
        EventManager.Shop.OnTuzakSecildi += SilahlariGizle;
    }

    private void OnDisable()
    {
        EventManager.Player.OnSilahSecildi -= SilahDegistir;
        EventManager.Shop.OnTuzakSecildi -= SilahlariGizle;
    }

    private void Start()
    {
        if (currentWeapon == null)
        {
            if (InventoryManager.Instance != null && InventoryManager.Instance.slotlar.Count > 0)
            {
                EnvanterSlotu secili = InventoryManager.Instance.slotlar[InventoryManager.Instance.aktifSlotIndex];
                if (secili.isWeapon) SilahDegistir(secili.weaponIndex);
                else SilahlariGizle(secili.trapData, secili.miktar);
            }
        }
    }

    private void Update()
    {
        if (currentWeapon == null || currentWeapon.currentWeaponData == null) return;
        if (GameManager.Instance != null && GameManager.Instance.anlikDurum != GameManager.OyunDurumu.Oynaniyor) return;

        if (Time.frameCount == BuildManager.LastBuildFrame) return;

        if (currentWeapon.currentWeaponData.isAutomatic)
        {
            if (Input.GetMouseButton(0) && Time.time >= nextTimeToFire) AtesiTetikle();
        }
        else
        {
            if (Input.GetMouseButtonDown(0) && Time.time >= nextTimeToFire) AtesiTetikle();
        }

        if (Input.GetKeyDown(KeyCode.R)) currentWeapon.TryReload();
    }

    private void AtesiTetikle()
    {
        currentWeapon.Shoot();
        nextTimeToFire = Time.time + currentWeapon.currentWeaponData.fireRate;
    }

    private void SilahDegistir(int index)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            bool isToggled = (i == index);
            GameObject childObj = transform.GetChild(i).gameObject;
            childObj.SetActive(isToggled);

            if (isToggled)
            {
                currentWeapon = childObj.GetComponent<Weapon>();

                if (currentWeapon != null)
                {
                    if (currentWeapon.currentWeaponData == null) return;
                    currentWeapon.InitializeWeaponData(currentWeapon.currentWeaponData);

                    // YENİ SİSTEM: Eski parametreli çağrı yerine yeni parametresiz UI güncellemesi
                    if (ShopManager.Instance != null) ShopManager.Instance.UpdateAmmoUI();
                }
            }
        }
    }

    // YENİ FONKSİYON: Tuzak seçilirse tüm silahları kapat
    private void SilahlariGizle(TrapSO trapData, int miktar)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(false);
        }
        currentWeapon = null;

        // YENİ SİSTEM: Market UI'ını tuzağa geçildiği için sıfırla (Mermi alınamasın)
        if (ShopManager.Instance != null)
        {
            ShopManager.Instance.UpdateAmmoUI();
        }
    }
}
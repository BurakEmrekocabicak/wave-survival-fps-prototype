using UnityEngine;
using TMPro;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance;

    [Header("Gelecek Meta Ekraný Ýçin Korunan Veritabanlarý")]
    public SilahVeritabaniSO silahVeritabani;
    public TrapVeritabaniSO tuzakVeritabani;

    [Header("Oyun Ýçi TAB Fiyatlarý / Veriler")]
    public int canFiyati = 100;
    public TrapSO aktifTuzak; // TAB menüsünde satýlacak o anki seçili tuzak

    [Header("UI Referanslari")]
    public TextMeshProUGUI buyAmmoButtonText;
    public TextMeshProUGUI buyHealthButtonText;
    public TextMeshProUGUI buyTrapButtonText;

    [Header("Spam Kontrolü")]
    public float purchaseCooldown = 0.25f;
    private float nextPurchaseTime = 0f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        UpdateAllUI();
    }

    // ==========================================
    // BUTON FONKSÝYONLARI (OnClick Eventlerine Baðlanacak)
    // ==========================================

    public void BuyAmmoQuick()
    {
        // TimeScale deðiþtiði için unscaledTime kullanýlmalýdýr
        if (Time.unscaledTime < nextPurchaseTime) return;

        if (ActiveWeapon.Instance == null || ActiveWeapon.Instance.currentWeapon == null) return;

        WeaponSO currentGun = ActiveWeapon.Instance.currentWeapon.currentWeaponData;
        if (currentGun == null || currentGun.requiredAmmoType == AmmoType.None) return;

        int price = currentGun.ammoCostPerPurchase;

        if (EconomyManager.Instance != null && EconomyManager.Instance.ParaHarcaDene(price))
        {
            bool success = AmmoManager.Instance.TryAddAmmo(currentGun.requiredAmmoType, currentGun.ammoAmountPerPurchase);

            if (success)
            {
                nextPurchaseTime = Time.unscaledTime + purchaseCooldown;
                UpdateAmmoUI();

                EventManager.Player.OnMermiDegisti?.Invoke(
                    ActiveWeapon.Instance.currentWeapon.currentMagAmmo,
                    AmmoManager.Instance.GetAmmo(currentGun.requiredAmmoType)
                );
            }
            else
            {
                // Çanta doluysa parayý iade et
                EconomyManager.Instance.ParaEkle(price);
            }
        }
    }

    public void BuyHealthQuick()
    {
        if (Time.unscaledTime < nextPurchaseTime) return;

        if (EconomyManager.Instance != null && EconomyManager.Instance.ParaHarcaDene(canFiyati))
        {
            // TODO: Kendi can ekleme fonksiyonunu buraya çaðýr.
            // Örnek: PlayerHealthManager.Instance.Heal(50);

            nextPurchaseTime = Time.unscaledTime + purchaseCooldown;
            Debug.Log("Can satýn alýndý!");
        }
    }

    public void BuyTrapQuick()
    {
        if (Time.unscaledTime < nextPurchaseTime) return;
        if (aktifTuzak == null) return;

        if (EconomyManager.Instance != null && EconomyManager.Instance.ParaHarcaDene(aktifTuzak.fiyat))
        {
            EventManager.Shop.OnTuzakSatinAlindi?.Invoke(aktifTuzak);
            nextPurchaseTime = Time.unscaledTime + purchaseCooldown;
        }
    }

    // ==========================================
    // UI GÜNCELLEME SÝSTEMÝ
    // ==========================================

    public void UpdateAllUI()
    {
        UpdateAmmoUI();
        UpdateHealthUI();
        UpdateTrapUI();
    }

    public void UpdateAmmoUI()
    {
        if (buyAmmoButtonText == null) return;

        if (ActiveWeapon.Instance == null || ActiveWeapon.Instance.currentWeapon == null || ActiveWeapon.Instance.currentWeapon.currentWeaponData == null)
        {
            buyAmmoButtonText.text = "MERMÝ\nN/A";
            return;
        }

        WeaponSO gun = ActiveWeapon.Instance.currentWeapon.currentWeaponData;
        if (gun.requiredAmmoType == AmmoType.None)
        {
            buyAmmoButtonText.text = "MERMÝ\nYOK";
            return;
        }

        // Enflasyon kaldýrýldý, WeaponSO içindeki sabit fiyatlar kullanýlýyor.
        buyAmmoButtonText.text = $"MERMI AL\n+{gun.ammoAmountPerPurchase}\n${gun.ammoCostPerPurchase}";
    }

    public void UpdateHealthUI()
    {
        if (buyHealthButtonText != null)
        {
            buyHealthButtonText.text = $"CAN AL\n+50\n${canFiyati}";
        }
    }

    public void UpdateTrapUI()
    {
        if (buyTrapButtonText == null) return;

        if (aktifTuzak == null)
        {
            buyTrapButtonText.text = "TUZAK\nYOK";
        }
        else
        {
            buyTrapButtonText.text = $"{aktifTuzak.tuzakAdi}\n+1\n${aktifTuzak.fiyat}";
        }
    }
}
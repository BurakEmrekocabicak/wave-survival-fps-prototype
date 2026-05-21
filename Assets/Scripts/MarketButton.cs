using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MarketButton : MonoBehaviour
{
    private enum UrunTipi { Silah, Tuzak }

    [Header("UI Baglantilari")]
    public Image silahIkonu;
    public TextMeshProUGUI isimYazisi;
    public TextMeshProUGUI fiyatYazisi;
    public Button satinAlButonu;

    private WeaponSO silahVerisi;
    private TrapSO tuzakVerisi;
    private UrunTipi urunTipi;

    private void OnEnable()
    {
        EventManager.Player.OnSilahSatinAlindi += MarketArayuzunuGuncelle;
        EventManager.Shop.OnTuzakSatinAlindi += TuzakArayuzunuGuncelle;
    }

    private void OnDisable()
    {
        EventManager.Player.OnSilahSatinAlindi -= MarketArayuzunuGuncelle;
        EventManager.Shop.OnTuzakSatinAlindi -= TuzakArayuzunuGuncelle;
    }

    public void KurulumYap(WeaponSO veri, bool sahipMi)
    {
        urunTipi = UrunTipi.Silah;
        silahVerisi = veri;
        tuzakVerisi = null;
        silahIkonu.sprite = veri.weaponIcon;
        isimYazisi.text = veri.weaponName;

        SilahDurumuGuncelle(sahipMi);
    }

    public void KurulumYap(TrapSO veri)
    {
        urunTipi = UrunTipi.Tuzak;
        tuzakVerisi = veri;
        silahVerisi = null;

        if (silahIkonu != null) silahIkonu.sprite = veri.trapIcon;
        if (isimYazisi != null) isimYazisi.text = veri.tuzakAdi;

        TuzakDurumuGuncelle();
    }

    private void SilahDurumuGuncelle(bool sahipMi)
    {
        if (sahipMi)
        {
            fiyatYazisi.text = "SAHIPSIN";
            satinAlButonu.interactable = false;
        }
        else
        {
            fiyatYazisi.text = silahVerisi.price.ToString() + " Altin";
            satinAlButonu.interactable = true;
        }
    }

    private void TuzakDurumuGuncelle()
    {
        if (tuzakVerisi == null) return;

        int sahipSayisi = EnvanterdekiTuzakSayisiniBul(tuzakVerisi);
        fiyatYazisi.text = tuzakVerisi.fiyat + " Altin  |  Canta: " + sahipSayisi;
        satinAlButonu.interactable = true;
    }

    private void MarketArayuzunuGuncelle(WeaponSO alinanSilah)
    {
        if (urunTipi == UrunTipi.Silah && alinanSilah == silahVerisi)
        {
            SilahDurumuGuncelle(true);
        }
    }

    private void TuzakArayuzunuGuncelle(TrapSO alinanTuzak)
    {
        if (urunTipi == UrunTipi.Tuzak && alinanTuzak == tuzakVerisi)
        {
            TuzakDurumuGuncelle();
        }
    }

    private int EnvanterdekiTuzakSayisiniBul(TrapSO hedefTuzak)
    {
        if (InventoryManager.Instance == null) return 0;

        foreach (var slot in InventoryManager.Instance.slotlar)
        {
            if (!slot.isWeapon && slot.trapData == hedefTuzak)
            {
                return slot.miktar;
            }
        }

        return 0;
    }

    // OnClick'e baglanacak fonksiyon
    public void SatinAlTiklandi()
    {
        if (urunTipi == UrunTipi.Silah)
        {
            SilahSatinAl();
        }
        else
        {
            TuzakSatinAl();
        }
    }

    private void SilahSatinAl()
    {
        if (silahVerisi == null)
        {
            Debug.LogWarning("Silah verisi eksik.");
            return;
        }

        if (EconomyManager.Instance != null && EconomyManager.Instance.ParaHarcaDene(silahVerisi.price))
        {
            EventManager.Player.OnSilahSatinAlindi?.Invoke(silahVerisi);
        }
        else
        {
            Debug.LogWarning("Para yetersiz!");
        }
    }

    private void TuzakSatinAl()
    {
        if (tuzakVerisi == null)
        {
            Debug.LogWarning("Tuzak verisi eksik.");
            return;
        }

        if (ShopManager.Instance == null)
        {
            Debug.LogWarning("ShopManager bulunamadi.");
            return;
        }

        if (!ShopManager.Instance.TuzakSatinAl(tuzakVerisi))
        {
            Debug.LogWarning("Para yetersiz!");
        }
    }

    // Geriye donuk prefab callback destegi
    public void OnClickBuy()
    {
        SatinAlTiklandi();
    }
}
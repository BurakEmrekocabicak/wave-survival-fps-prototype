using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MarketButton : MonoBehaviour
{
    [Header("UI Baðlantýlarý")]
    public Image silahIkonu;
    public TextMeshProUGUI isimYazisi;
    public TextMeshProUGUI fiyatYazisi;
    public Button satinAlButonu;

    private WeaponSO silahVerisi;

    // ShopManager bu fonksiyonu çaðýrýp silahýn bilgilerini gönderecek
    public void KurulumYap(WeaponSO veri)
    {
        silahVerisi = veri;
        silahIkonu.sprite = veri.weaponIcon;
        isimYazisi.text = veri.weaponName;

        DurumuGuncelle();
    }

    public void DurumuGuncelle()
    {
        if (silahVerisi.isUnlocked)
        {
            fiyatYazisi.text = "SAHÝPSÝN";
            satinAlButonu.interactable = false;
        }
        else
        {
            fiyatYazisi.text = silahVerisi.price.ToString() + " Altýn";
            satinAlButonu.interactable = true;
        }
    }
    public void SatinAlTiklandi()  //OnClick baglanacak
    {
        if (EconomyManager.Instance.guncelPara >= silahVerisi.price && !silahVerisi.isUnlocked)
        {
            EconomyManager.Instance.ParaHarca(silahVerisi.price);
            silahVerisi.isUnlocked = true;

            DurumuGuncelle();
            Debug.Log(silahVerisi.weaponName + " satýn alýndý!");
        }
        else
        {
            Debug.Log("Para yetersiz veya zaten sende var!");
        }
    }
}
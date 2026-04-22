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

    private void OnEnable()
    {
        EventManager.Player.OnSilahSatinAlindi += MarketArayuzunuGuncelle;
    }

    private void OnDisable()
    {
        EventManager.Player.OnSilahSatinAlindi -= MarketArayuzunuGuncelle;
    }
    public void KurulumYap(WeaponSO veri, bool sahipMi)
    {
        silahVerisi = veri;
        silahIkonu.sprite = veri.weaponIcon;
        isimYazisi.text = veri.weaponName;

        DurumuGuncelle(sahipMi);
    }

    public void DurumuGuncelle(bool sahipMi)
    {
        if (sahipMi)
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

    private void MarketArayuzunuGuncelle(WeaponSO alinanSilah)
    {
        if (alinanSilah == silahVerisi)
        {
            DurumuGuncelle(true);
        }
    }

    // OnClick'e baðlanacak fonksiyon
    public void SatinAlTiklandi()
    {
        if (EconomyManager.Instance.guncelPara >= silahVerisi.price)
        {
  
            EconomyManager.Instance.ParaHarca(silahVerisi.price);
            EventManager.Player.OnSilahSatinAlindi?.Invoke(silahVerisi);

            //ses çalma
            // AudioManager.Instance.Cal2D("KasaSesi");
        }
        else
        {
            Debug.LogWarning("Para yetersiz!");
        }
    }
}
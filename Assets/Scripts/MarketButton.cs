using UnityEngine;
using UnityEngine.UI; 
using TMPro;

public class MarketButon : MonoBehaviour
{
    [Header("Silah Ayarlarý")]
    public WeaponSO satilacakSilah;
    public int silahFiyati;

    [Header("UI Bileþenleri")]
    public TextMeshProUGUI butonYazisi; 
    private Button m_Buton;         

    private void Start()
    {
        m_Buton = GetComponent<Button>();
        DurumuGuncelle();
    }
    public void DurumuGuncelle()
    {
        if (satilacakSilah.isUnlocked)
        {
            butonYazisi.text = "SATIN ALINDI";
            m_Buton.interactable = false; 
        }
        else
        {
            butonYazisi.text = "SATIN AL: " + silahFiyati + " Altýn";
            m_Buton.interactable = true;
        }
    }

    public void SatinAlButonunaBasildi()
    {
    
        if (EconomyManager.Instance.guncelPara >= silahFiyati)
        {
            EconomyManager.Instance.ParaHarca(silahFiyati);

            satilacakSilah.isUnlocked = true;

           
            DurumuGuncelle();

            Debug.Log(satilacakSilah.weaponName + " baþarýyla alýndý!");
        }
        else
        {
            Debug.Log("Yetersiz bakiye!");
         
        }
    }
}
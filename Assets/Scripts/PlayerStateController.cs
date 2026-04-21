using UnityEngine;

public class PlayerStateController : MonoBehaviour
{
    [Header("Oyun Bitince/Market Açýlýnca Kapatýlacak Scriptler")]
    public MonoBehaviour[] kapatilacakScriptler;

    private void OnEnable()
    {
        EventManager.Wave.OnBaseYikildi += OyunBitinceTamamenKapat;
        EventManager.Shop.OnMarketDurumuDegisti += MarketDurumunaGoreAyarla;
    }

    private void OnDisable()
    {
        EventManager.Wave.OnBaseYikildi -= OyunBitinceTamamenKapat;
        EventManager.Shop.OnMarketDurumuDegisti -= MarketDurumunaGoreAyarla;
    }
    private void MarketDurumunaGoreAyarla(bool marketAcikMi)
    {
        // Market açýksa scriptler kapalý (false) olmalý, kapalýysa aktif (true) olmalý.
        bool aktifMi = !marketAcikMi;

        foreach (var script in kapatilacakScriptler)
        {
            if (script != null) script.enabled = aktifMi;
        }
    }

    private void OyunBitinceTamamenKapat()
    {
        foreach (var script in kapatilacakScriptler)
        {
            if (script != null) script.enabled = false;
        }
    }
}
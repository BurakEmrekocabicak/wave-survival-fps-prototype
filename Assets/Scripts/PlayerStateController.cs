using UnityEngine;

public class PlayerStateController : MonoBehaviour
{
    [Header("Oyun Bitince/Market A��l�nca Kapat�lacak Scriptler")]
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
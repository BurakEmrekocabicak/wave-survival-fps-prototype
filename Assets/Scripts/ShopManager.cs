using UnityEngine;
using System.Collections.Generic;

public class ShopManager : MonoBehaviour
{
    [Header("Market Ayarlarý")]
    public List<WeaponSO> tumSilahlar;
    public GameObject satirPrefab; 
    public Transform marketPaneli;   

    void Start()
    {
        MarketListesiniOlustur();
    }

    public void MarketListesiniOlustur()
    {
        foreach (Transform cocuk in marketPaneli)
        {
            Destroy(cocuk.gameObject);
        }

        // Listemizdeki her silah için panele bir satýr ekliyor
        foreach (WeaponSO silah in tumSilahlar)
        {
            //prefabþ kopyala
            GameObject yeniSatir = Instantiate(satirPrefab, marketPaneli);

            MarketButton butonScripti = yeniSatir.GetComponent<MarketButton>();
            butonScripti.KurulumYap(silah);
        }
    }
}
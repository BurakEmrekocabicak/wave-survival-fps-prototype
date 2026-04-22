using UnityEngine;
using System.Collections.Generic;

public class ShopManager : MonoBehaviour
{
    [Header("Merkez Veritabaný")]
    public SilahVeritabaniSO veritabani;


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
        for (int i = 0; i < veritabani.tumSilahlar.Length; i++)
        {
            WeaponSO silah = veritabani.tumSilahlar[i];
            bool oyuncuBuSilahaSahipMi = InventoryManager.Instance.acilanSilahKilitleri.Contains(i);
            GameObject yeniSatir = Instantiate(satirPrefab, marketPaneli);
            MarketButton butonScripti = yeniSatir.GetComponent<MarketButton>();
            butonScripti.KurulumYap(silah, oyuncuBuSilahaSahipMi);
        }
    }
}
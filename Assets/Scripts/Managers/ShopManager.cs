using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance;

    [Header("Merkez Veritabani")]
    public SilahVeritabaniSO silahVeritabani;
    public TrapVeritabaniSO tuzakVeritabani;

    public GameObject satirPrefab;
    public Transform marketPaneli;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        MarketListesiniOlustur();
    }

    public void MarketListesiniOlustur()
    {
        foreach (Transform cocuk in marketPaneli)
        {
            Destroy(cocuk.gameObject);
        }

        if (silahVeritabani != null && silahVeritabani.tumSilahlar != null)
        {
            for (int i = 0; i < silahVeritabani.tumSilahlar.Length; i++)
            {
                WeaponSO silah = silahVeritabani.tumSilahlar[i];
                bool sahipMi = InventoryManager.Instance != null && InventoryManager.Instance.acilanSilahKilitleri.Contains(i);
                GameObject yeniSatir = Instantiate(satirPrefab, marketPaneli);
                yeniSatir.GetComponent<MarketButton>().KurulumYap(silah, sahipMi);
            }
        }

        if (tuzakVeritabani != null && tuzakVeritabani.tumTuzaklar != null)
        {
            foreach (TrapSO tuzak in tuzakVeritabani.tumTuzaklar)
            {
                if (tuzak == null) continue;
                GameObject yeniSatir = Instantiate(satirPrefab, marketPaneli);
                yeniSatir.GetComponent<MarketButton>().KurulumYap(tuzak);
            }
        }
    }

    public bool TuzakSatinAl(TrapSO tuzak)
    {
        if (tuzak == null)
        {
            Debug.LogWarning("Tuzak satin alma basarisiz: Tuzak verisi yok.");
            return false;
        }

        if (EconomyManager.Instance == null)
        {
            Debug.LogWarning("Tuzak satin alma basarisiz: EconomyManager bulunamadi.");
            return false;
        }

        if (!EconomyManager.Instance.ParaHarcaDene(tuzak.fiyat))
        {
            Debug.LogWarning("Tuzak satin alma basarisiz: Para yetersiz.");
            return false;
        }

        EventManager.Shop.OnTuzakSatinAlindi?.Invoke(tuzak);
        return true;
    }
}
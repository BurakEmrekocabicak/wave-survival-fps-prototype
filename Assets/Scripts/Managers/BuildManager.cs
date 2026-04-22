using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance;

    [Header("Ýnþaat Ayarlarý")]
    public LayerMask zeminKatmani; 
    public float maksimumMenzil = 10f;

    private bool insaatModuAktif = false;
    private TrapSO seciliTuzak;
    private GameObject aktifHologram;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void OnEnable()
    {
        EventManager.Shop.OnTuzakSecildi += InsaatModunuAc;
        EventManager.Player.OnSilahSecildi += InsaatModunuKapat;
    }

    private void OnDisable()
    {
        EventManager.Shop.OnTuzakSecildi -= InsaatModunuAc;
        EventManager.Player.OnSilahSecildi -= InsaatModunuKapat;
    }

    private void Update()
    {
        if (!insaatModuAktif || seciliTuzak == null || aktifHologram == null) return;

        HologramiHareketEttir();
    }

    private void InsaatModunuAc(TrapSO tuzak, int miktar)
    {
        insaatModuAktif = true;
        seciliTuzak = tuzak;

        if (aktifHologram != null) Destroy(aktifHologram);
        aktifHologram = Instantiate(tuzak.hologramPrefab);
    }

    private void InsaatModunuKapat(int silahIndex)
    {
        insaatModuAktif = false;
        seciliTuzak = null;

        if (aktifHologram != null) Destroy(aktifHologram);
    }

    private void HologramiHareketEttir()
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maksimumMenzil, zeminKatmani))
        {
            aktifHologram.SetActive(true);
            aktifHologram.transform.position = hit.point;

            if (Input.GetMouseButtonDown(0))
            {
                TuzagiInsaEt(hit.point, hit.normal);
            }
        }
        else
        {
            aktifHologram.SetActive(false);
        }
    }

    private void TuzagiInsaEt(Vector3 pozisyon, Vector3 yuzeyNormali)
    {
        Instantiate(seciliTuzak.tuzakPrefab, pozisyon, Quaternion.identity);

        EventManager.Shop.OnTuzakKuruldu?.Invoke(0);
    }
}
using UnityEngine;
using System.Collections.Generic;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance;

    [Header("Fizik & Katman Ayarlarý")]
    public LayerMask zeminKatmani; 
    public float maksimumMenzil = 15f;

    [Header("Görsel Geri Bildirim")]
    public Material gecerliMateryal; 
    public Material gecersizMateryal;

    private bool insaatModuAktif = false;
    private TrapSO seciliTuzak;
    private GameObject aktifHologram;
    private List<MeshRenderer> hologramRendererleri = new List<MeshRenderer>();

    private ZeminPlakasi bakilanPlaka;
    private bool kurulumGecerliMi = false;
    private Camera mainCamera;

    public static int LastBuildFrame = -1;
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        mainCamera = Camera.main;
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

        if (Input.GetMouseButtonDown(1))
        {
            if (InventoryManager.Instance != null)
            {
                // Silaha geri dön
                EventManager.Player.OnSilahSecildi?.Invoke(InventoryManager.Instance.aktifSlotIndex);
            }
            return;
        }

        HologramiHareketEttirVeKontrolEt();
    }

    private void InsaatModunuAc(TrapSO tuzak, int miktar)
    {
        insaatModuAktif = true;
        seciliTuzak = tuzak;

        if (aktifHologram != null) Destroy(aktifHologram);

        aktifHologram = Instantiate(tuzak.hologramPrefab);

        hologramRendererleri.Clear();
        hologramRendererleri.AddRange(aktifHologram.GetComponentsInChildren<MeshRenderer>());
    }

    private void InsaatModunuKapat(int silahIndex)
    {
        insaatModuAktif = false;
        seciliTuzak = null;

        if (aktifHologram != null) Destroy(aktifHologram);
    }

    private void HologramiHareketEttirVeKontrolEt()
    {
        Ray ray = mainCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maksimumMenzil, zeminKatmani))
        {

            bakilanPlaka = hit.collider.GetComponent<ZeminPlakasi>();

            if (bakilanPlaka != null)
            {
                aktifHologram.SetActive(true);

        
                aktifHologram.transform.position = bakilanPlaka.TuzakKurulmaNoktasi();

                kurulumGecerliMi = !bakilanPlaka.doluMu;


                HologramRenginiGuncelle(kurulumGecerliMi);


                if (kurulumGecerliMi && Input.GetMouseButtonDown(0))
                {
                    TuzagiInsaEt(bakilanPlaka);
                }
            }
        }
        else
        {
            aktifHologram.SetActive(false);
            kurulumGecerliMi = false;
            bakilanPlaka = null;
        }
    }

    private void HologramRenginiGuncelle(bool gecerli)
    {
        Material uygulanacakMateryal = gecerli ? gecerliMateryal : gecersizMateryal;

        foreach (MeshRenderer mr in hologramRendererleri)
        {
            if (mr.sharedMaterial != uygulanacakMateryal)
            {
                mr.sharedMaterial = uygulanacakMateryal;
            }
        }
    }

    private void TuzagiInsaEt(ZeminPlakasi plaka)
    {
     
        Instantiate(seciliTuzak.tuzakPrefab, plaka.TuzakKurulmaNoktasi(), Quaternion.identity);

        plaka.doluMu = true;

        LastBuildFrame = Time.frameCount;

        EventManager.Shop.OnTuzakKuruldu?.Invoke(0);
    }
}
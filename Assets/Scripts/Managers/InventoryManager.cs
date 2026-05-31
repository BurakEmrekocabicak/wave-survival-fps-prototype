using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class EnvanterSlotu
{
    public bool isWeapon;
    public int weaponIndex;
    public TrapSO trapData;
    public int miktar;
}

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    [Header("Merkez Veritabaný")]
    public SilahVeritabaniSO veritabani;



    public List<int> acilanSilahKilitleri = new List<int> { 0 };

    [Header("Envanter Durumu")]
    public List<EnvanterSlotu> slotlar = new List<EnvanterSlotu>();
    public int aktifSlotIndex = 0;


     

    private void OnEnable()
    {
        EventManager.Shop.OnTuzakSatinAlindi += TuzakSatinalindi;
        EventManager.Shop.OnTuzakKuruldu += TuzakKullanildi;
        EventManager.Player.OnSilahSatinAlindi += SilahKilitAcildi;
    }

    private void OnDisable()
    {
        EventManager.Shop.OnTuzakSatinAlindi -= TuzakSatinalindi;
        EventManager.Shop.OnTuzakKuruldu -= TuzakKullanildi;
        EventManager.Player.OnSilahSatinAlindi -= SilahKilitAcildi;
    }

    private void Start()
    {
        slotlar.Clear();

        // SADECE kilidi açýlmýþ index'leri cebimize ekliyoruz
        foreach (int index in acilanSilahKilitleri)
        {
            if (index < veritabani.tumSilahlar.Length)
            {
                slotlar.Add(new EnvanterSlotu { isWeapon = true, weaponIndex = index });
            }
        }

        if (slotlar.Count > 0)
        {
            EsyayiKusan(0);
        }
    }

    private void Update()
    {
        GirdiKontrolu();
    }

    private void GirdiKontrolu()
    {
        if (slotlar.Count == 0) return;

        int oncekiSlot = aktifSlotIndex;

        if (Input.GetAxis("Mouse ScrollWheel") > 0f)
        {
            aktifSlotIndex = (aktifSlotIndex + 1) % slotlar.Count;
        }
        else if (Input.GetAxis("Mouse ScrollWheel") < 0f)
        {
            aktifSlotIndex--;
            if (aktifSlotIndex < 0) aktifSlotIndex = slotlar.Count - 1;
        }

        for (int i = 0; i < slotlar.Count; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                aktifSlotIndex = i;
            }
        }

        if (oncekiSlot != aktifSlotIndex)
        {
            EsyayiKusan(aktifSlotIndex);
        }
    }

    private void EsyayiKusan(int index)
    {
        if (index < 0 || index >= slotlar.Count) return;
        EnvanterSlotu secili = slotlar[index];

        if (secili.isWeapon)
        {
            EventManager.Player.OnSilahSecildi?.Invoke(secili.weaponIndex);
        }
        else
        {
            EventManager.Shop.OnTuzakSecildi?.Invoke(secili.trapData, secili.miktar);
        }
    }
    private void SilahKilitAcildi(WeaponSO yeniSilah)
    {
        for (int i = 0; i < veritabani.tumSilahlar.Length; i++)
        {
            if (veritabani.tumSilahlar[i] == yeniSilah)
            {
                if (!acilanSilahKilitleri.Contains(i))
                {
                    acilanSilahKilitleri.Add(i);
                    slotlar.Add(new EnvanterSlotu { isWeapon = true, weaponIndex = i });
                    slotlar.Sort((a, b) =>
                    {
                        if (a.isWeapon && b.isWeapon) return a.weaponIndex.CompareTo(b.weaponIndex);
                        if (a.isWeapon && !b.isWeapon) return -1;
                        if (!a.isWeapon && b.isWeapon) return 1;
                        return 0;
                    });
                }
                break;
            }
        }
    }

    private void TuzakSatinalindi(TrapSO alinanTuzak)
    {
        foreach (var slot in slotlar)
        {
            if (!slot.isWeapon && slot.trapData == alinanTuzak)
            {
                slot.miktar++;
                if (slotlar[aktifSlotIndex] == slot) EsyayiKusan(aktifSlotIndex);
                return;
            }
        }
        slotlar.Add(new EnvanterSlotu { isWeapon = false, trapData = alinanTuzak, miktar = 1 });
    }

    private void TuzakKullanildi(int parametreGereksiz)
    {
        EnvanterSlotu aktifSlot = slotlar[aktifSlotIndex];

        if (!aktifSlot.isWeapon)
        {
            aktifSlot.miktar--;
            if (aktifSlot.miktar <= 0)
            {
                slotlar.RemoveAt(aktifSlotIndex);
                aktifSlotIndex = 0;
                EsyayiKusan(0);
            }
            else
            {
                EsyayiKusan(aktifSlotIndex);
            }
        }
    }
}
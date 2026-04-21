using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public enum OyunDurumu { Oynaniyor, Duraklatildi, Kazanildi, Kaybedildi };
    public static GameManager Instance;
    public OyunDurumu anlikDurum;

    [Header("Sýfýrlanacak Silahlar")]
    public List<WeaponSO> tumSilahlarListesi; 
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (tumSilahlarListesi.Count > 0)                         //burasi degistirilecek simdilik boyle
        {
            foreach (WeaponSO weapon in tumSilahlarListesi)
            {
                weapon.isUnlocked = false;
            }

            tumSilahlarListesi[0].isUnlocked = true;
        }
    }

    private void Start()
    {
        DurumDegistir(OyunDurumu.Oynaniyor);
    }

    private void OnEnable()
    {
        EventManager.Wave.OnBaseYikildi += OyunuKaybet;
    }

    private void OnDisable()
    {
        EventManager.Wave.OnBaseYikildi -= OyunuKaybet;
    }
    private void OyunuKaybet()
    {
        DurumDegistir(OyunDurumu.Kaybedildi);
        Debug.Log("GAME OVER! Üs Yýkýldý!");
    }

    public void DurumDegistir(OyunDurumu yeniDurum)
    {
        anlikDurum = yeniDurum;

        switch (anlikDurum)
        {
            case OyunDurumu.Oynaniyor:
                Time.timeScale = 1;
                break;
            case OyunDurumu.Duraklatildi:
            case OyunDurumu.Kazanildi:
            case OyunDurumu.Kaybedildi:
                Time.timeScale = 0;
                break;
        }
    }
}
using UnityEngine;
using System;
[System.Serializable]
public class SesKlibi
{
    public string isim;
    public AudioClip clip;
    [Range(0f, 1f)] public float sesSeviyesi = 1f;
    [Range(0.5f, 1.5f)] public float pitch = 1f;

    [Header("3D Ayarlarý (Sadece 3D sesler için)")]
    public float minMesafe = 2f;
    public float maxMesafe = 25f; 
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Ses Kütüphanesi")]
    public SesKlibi[] sesler;

    [Header("Sabit Kaynaklar (2D)")]
    public AudioSource sfxSource;
    public AudioSource muzikSource;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void OnEnable()
    {
        EventManager.Shop.OnMarketDurumuDegisti += MarketSesiCal;
        EventManager.Player.OnSilahSecildi += SilahSesiCal;
        EventManager.Combat.OnDusmanOldu += ZombiOlumSesiCal;
    }

    private void OnDisable()
    {
        EventManager.Shop.OnMarketDurumuDegisti -= MarketSesiCal;
        EventManager.Player.OnSilahSecildi -= SilahSesiCal;
        EventManager.Combat.OnDusmanOldu -= ZombiOlumSesiCal;
    }
    public void Cal2D(string isim)
    {
        SesKlibi s = Array.Find(sesler, ses => ses.isim == isim);
        if (s == null) { Debug.LogWarning("Ses bulunamadý: " + isim); return; }

        sfxSource.pitch = s.pitch;
        sfxSource.PlayOneShot(s.clip, s.sesSeviyesi);
    }
    public void Cal3D(string isim, Vector3 pozisyon)
    {
        SesKlibi s = Array.Find(sesler, ses => ses.isim == isim);
        if (s == null) { Debug.LogWarning("3D Ses bulunamadý: " + isim); return; }

        GameObject sesObjesi = new GameObject("3D_Ses_" + isim);
        sesObjesi.transform.position = pozisyon;

        AudioSource source = sesObjesi.AddComponent<AudioSource>();
        source.clip = s.clip;
        source.volume = s.sesSeviyesi;
        source.pitch = s.pitch;
        source.spatialBlend = 1f; 
        source.rolloffMode = AudioRolloffMode.Linear; // Mesafe uzadýkça ses lineer olarak kýsýlýr
        source.minDistance = s.minMesafe;
        source.maxDistance = s.maxMesafe;
        source.dopplerLevel = 0f;

        source.Play();

        // Sesin uzunluðu kadar bekle ve objeyi sahneden sil
        Destroy(sesObjesi, s.clip.length);


    }
    private void MarketSesiCal(bool acikMi)
    {
        if (acikMi) Cal2D("MarketAc");
        else Cal2D("MarketKapat");
    }

    private void SilahSesiCal(int index)
    {
        Cal2D("SilahCekme");
    }

    private void ZombiOlumSesiCal(int altin)
    {
        Cal2D("AltinSesi");
    }
}
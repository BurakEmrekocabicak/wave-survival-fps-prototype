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
        EventManager.Combat.OnDusmanVuruldu += VurusSesiCal;
    }

    private void OnDisable()
    {
        EventManager.Shop.OnMarketDurumuDegisti -= MarketSesiCal;
        EventManager.Player.OnSilahSecildi -= SilahSesiCal;
        EventManager.Combat.OnDusmanOldu -= ZombiOlumSesiCal;
        EventManager.Combat.OnDusmanVuruldu -= VurusSesiCal;
    }

    public void Cal2D(string isim, float ozelPitch = -1f)
    {
        SesKlibi s = Array.Find(sesler, ses => ses.isim == isim);

        // KRÝTÝK DÜZELTME: Hem obje hem de içindeki AudioClip null kontrolünden geçmeli.
        // FPS düþmemesi için Debug.LogWarning susturuldu. Ses yoksa sessizce çýk.
        if (s == null || s.clip == null) return;

        sfxSource.pitch = ozelPitch > 0f ? ozelPitch : s.pitch;
        sfxSource.PlayOneShot(s.clip, s.sesSeviyesi);
    }

    public void Cal3D(string isim, Vector3 pozisyon)
    {
        SesKlibi s = Array.Find(sesler, ses => ses.isim == isim);

        // KRÝTÝK DÜZELTME: Ses veya klip yoksa boþuna GameObject üretip sistemi yorma.
        if (s == null || s.clip == null) return;

        // NOT: Wave-based bir oyunda mermi/adým sesleri için her seferinde new GameObject yaratmak 
        // GC Alloc (Garbage Collector) spike'larýna neden olur. Þimdilik çalýþýr, ileride Object Pool'a çevrilmeli.
        GameObject sesObjesi = new GameObject("3D_Ses_" + isim);
        sesObjesi.transform.position = pozisyon;

        AudioSource source = sesObjesi.AddComponent<AudioSource>();
        source.clip = s.clip;
        source.volume = s.sesSeviyesi;
        source.pitch = s.pitch;
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = s.minMesafe;
        source.maxDistance = s.maxMesafe;
        source.dopplerLevel = 0f;

        source.Play();

        Destroy(sesObjesi, s.clip.length);
    }

    private void VurusSesiCal(ZombieHitbox.BodyPart bodyPart)
    {
        bool isHeadshot = bodyPart == ZombieHitbox.BodyPart.Head;

        if (isHeadshot)
        {
            float randomPitch = UnityEngine.Random.Range(1.1f, 1.3f);
            Cal2D("HeadshotHit", randomPitch);
        }
        else
        {
            float randomPitch = UnityEngine.Random.Range(0.9f, 1.0f);
            Cal2D("BodyHit", randomPitch);
        }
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
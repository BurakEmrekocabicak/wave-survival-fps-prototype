using UnityEngine;

public class GameManager : MonoBehaviour
{
    public enum OyunDurumu { Oynaniyor, Duraklatildi, Kazanildi, Kaybedildi };
    public static GameManager Instance;
    public OyunDurumu anlikDurum;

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
    }

    private void Start()
    {
        DurumDegistir(OyunDurumu.Oynaniyor);
    }

    private void OnEnable()
    {
        EventManager.Wave.OnBaseYikildi += OyunuKaybet;
        EventManager.Wave.OnTumDalgalarTamamlandi += OyunuKazan;
    }

    private void OnDisable()
    {
        EventManager.Wave.OnBaseYikildi -= OyunuKaybet;
        EventManager.Wave.OnTumDalgalarTamamlandi -= OyunuKazan;
    }

    private void OyunuKaybet()
    {
        DurumDegistir(OyunDurumu.Kaybedildi);
        Debug.Log("GAME OVER! �s Y�k�ld�!");
    }

    private void OyunuKazan()
    {
        DurumDegistir(OyunDurumu.Kazanildi);
        Debug.Log("LEVEL COMPLETE! T�m dalgalar bitti.");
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
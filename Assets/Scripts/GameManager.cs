using UnityEngine;

public class GameManager : MonoBehaviour
{
    public enum OyunDurumu { Oynaniyor, Duraklatildi, Kazanildi, Kaybedildi };

    public static GameManager Instance;

    public OyunDurumu anlikDurum;

    private void Awake()
    {
        if (Instance == null) Instance = this;

        else
            Destroy(gameObject);
    }
    private void Start()
    {
        DurumDegistir(OyunDurumu.Oynaniyor);
    }

    public void DurumDegistir(OyunDurumu yeniDurum)
    {
        anlikDurum = yeniDurum;
        switch (anlikDurum)
        {
            case OyunDurumu.Oynaniyor:
                Time.timeScale = 1; break;
            case OyunDurumu.Duraklatildi:
                Time.timeScale = 0; break;
            case OyunDurumu.Kazanildi:
                Time.timeScale = 0; break;
            case OyunDurumu.Kaybedildi:
                Time.timeScale = 0; break;
                



        }




    }



    void Update()
    {
        
    }
}

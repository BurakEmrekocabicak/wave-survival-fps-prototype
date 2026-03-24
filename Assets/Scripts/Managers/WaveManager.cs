using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    [Header("Dalga Ayarlarý")]
    public WaveSettings[] dalgalar;
    public Transform[] spawnPoints;

    [Header("Arayüz (UI)")]
    public TextMeshProUGUI dalgaBilgiText;
    public TextMeshProUGUI sayacText;

    private int suAnkiDalga = 1;
    private float dalgaArasiSayac = 10f;
    private bool dalgaDevamEdiyor = false;

    private int kalanDusmanSayisi = 0;
    private int aktifDusmanSayisi = 0; 

    private Queue<GameObject> spawnKuyrugu = new Queue<GameObject>();
    private List<GameObject> dalgaTemizlikHavuzu = new List<GameObject>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void OnEnable()
    {
        EventManager.OnDusmanHavuzaDondu += DusmanOldu;
    }

    private void OnDisable()
    {
        EventManager.OnDusmanHavuzaDondu -= DusmanOldu;
    }

    private void Update()
    {
        if (dalgaDevamEdiyor || kalanDusmanSayisi > 0) return;

        if (suAnkiDalga > dalgalar.Length)
        {
            sayacText.text = "Level Complete!";
            return;
        }

        dalgaArasiSayac -= Time.deltaTime;
        sayacText.text = "Next Wave In: " + Mathf.Ceil(dalgaArasiSayac).ToString();

        if (dalgaArasiSayac <= 0)
        {
            StartCoroutine(DalgaBaslat());
            dalgaArasiSayac = 15f;  //dalga arasý burda
        }
    }

    IEnumerator DalgaBaslat()
    {
        dalgaDevamEdiyor = true;
        sayacText.text = "";
        dalgaBilgiText.text = "Wave: " + suAnkiDalga + " / " + dalgalar.Length;

        WaveSettings aktifDalga = dalgalar[suAnkiDalga - 1];
        kalanDusmanSayisi = aktifDalga.GetTotalEnemyCount();
        aktifDusmanSayisi = 0;

        DesteyiHazirlaVeKaristir(aktifDalga);
        while (spawnKuyrugu.Count > 0)
        {
            while (aktifDusmanSayisi >= aktifDalga.maxActiveEnemies)
            {
                yield return null;
            }

            // Destenin en üstünden bir düþman çek
            GameObject siradakiDusman = spawnKuyrugu.Dequeue();

            if (spawnPoints.Length > 0)
            {
                int randomPointIndex = Random.Range(0, spawnPoints.Length);
                siradakiDusman.transform.position = spawnPoints[randomPointIndex].position;
            }
            else
            {
                siradakiDusman.transform.position = Vector3.zero;
            }

            siradakiDusman.SetActive(true);
            aktifDusmanSayisi++; 
            yield return new WaitForSeconds(aktifDalga.spawnRate);
        }

        while (kalanDusmanSayisi > 0)
        {
            yield return null;
        }

        suAnkiDalga++;
        dalgaDevamEdiyor = false;
    }

    //Shuffle
    private void DesteyiHazirlaVeKaristir(WaveSettings aktifDalga)
    {
        foreach (var eskiDusman in dalgaTemizlikHavuzu)
        {
            if (eskiDusman != null) Destroy(eskiDusman);
        }
        dalgaTemizlikHavuzu.Clear();
        spawnKuyrugu.Clear();

        List<GameObject> geciciDeste = new List<GameObject>();
        foreach (var enemySetup in aktifDalga.enemies)
        {
            for (int i = 0; i < enemySetup.spawnCount; i++)
            {
                GameObject obj = Instantiate(enemySetup.enemyPrefab, Vector3.zero, Quaternion.identity);
                obj.SetActive(false); 
                geciciDeste.Add(obj);
                dalgaTemizlikHavuzu.Add(obj);
            }
        }

        //FISHER-YATES ALGORÝTMASI(daha önce goodJobGames'in casesinde kullandim
        for (int i = 0; i < geciciDeste.Count; i++)
        {
            GameObject temp = geciciDeste[i];
            int randomIndex = Random.Range(i, geciciDeste.Count);
            geciciDeste[i] = geciciDeste[randomIndex];
            geciciDeste[randomIndex] = temp;
        }

        foreach (var enemy in geciciDeste)
        {
            spawnKuyrugu.Enqueue(enemy);
        }
    }
    public void DusmanOldu(GameObject olenDusman)
    {
        olenDusman.SetActive(false);
        aktifDusmanSayisi--; 
        kalanDusmanSayisi--;
    }
}
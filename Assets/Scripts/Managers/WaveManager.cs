using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    [Header("Dalga Ayarlarý")]
    public WaveSettings[] dalgalar;
    public Transform [] spawnPoints;
    private int kalanDusmanSayisi = 0;

    [Header("Arayüz (UI)")]
    public TextMeshProUGUI dalgaBilgiText;
    public TextMeshProUGUI sayacText;

    private int suAnkiDalga = 1;
    private float dalgaArasiSayac = 10f;
    private bool dalgaDevamEdiyor = false;

    private Queue<GameObject> enemyPool = new Queue<GameObject>();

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
        // Manager kapanýrsa dinlemeyi býrak 
        EventManager.OnDusmanHavuzaDondu -= DusmanOldu;
    }
    // --------------------------------------------

    private void Update()
    {
        if (dalgaDevamEdiyor || kalanDusmanSayisi > 0) return;

        if (suAnkiDalga > dalgalar.Length)
        {
            sayacText.text = "Bölüm Tamamlandý!";
            return;
        }

        dalgaArasiSayac -= Time.deltaTime;
        sayacText.text = "Sonraki Dalga: " + Mathf.Ceil(dalgaArasiSayac).ToString();

        if (dalgaArasiSayac <= 0)
        {
            StartCoroutine(DalgaBaslat());
            dalgaArasiSayac = 15f;
        }
    }

    IEnumerator DalgaBaslat()
    {
        dalgaDevamEdiyor = true;
        sayacText.text = "";
        dalgaBilgiText.text = "Dalga: " + suAnkiDalga + " / " + dalgalar.Length;

        WaveSettings aktifDalga = dalgalar[suAnkiDalga - 1];
        kalanDusmanSayisi = aktifDalga.totalEnemies;

        HavuzuDoldur(aktifDalga);

        for (int i = 0; i < aktifDalga.totalEnemies; i++)
        {
            while (enemyPool.Count == 0)
            {
                yield return null;
            }

            GameObject siradakiDusman = enemyPool.Dequeue();

            if (spawnPoints.Length > 0)
            {
                int randomPointIndex = Random.Range(0, spawnPoints.Length);
                siradakiDusman.transform.position = spawnPoints[randomPointIndex].position;
            }
            else { 
                siradakiDusman.transform.position = Vector3.zero;

                 }
            siradakiDusman.SetActive(true);
            yield return new WaitForSeconds(aktifDalga.spawnRate);

        }

        suAnkiDalga++;
        dalgaDevamEdiyor = false;
    }

    void HavuzuDoldur(WaveSettings aktifDalga)
    {
        enemyPool.Clear();

        // Sadece o anki dalganýn prefab'ini ve sayýsýný kullanýyoruz
        for (int i = 0; i < aktifDalga.maxActiveEnemies; i++)
        {
            GameObject yeniDusman = Instantiate(aktifDalga.enemyPrefab, Vector3.zero, Quaternion.identity);
            yeniDusman.SetActive(false);
            enemyPool.Enqueue(yeniDusman);
        }
    }

    // Radyodan anons gelince burasý otomatik tetiklenecek
    public void DusmanOldu(GameObject olenDusman)
    {
        olenDusman.SetActive(false);
        enemyPool.Enqueue(olenDusman);
        kalanDusmanSayisi--;
    }
}
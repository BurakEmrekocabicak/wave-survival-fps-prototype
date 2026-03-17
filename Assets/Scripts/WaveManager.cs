using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;                        

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    [Header("Dalga Ayarlarý")]
    public WaveSettings[] dalgalar;
    public Transform spawnPoint;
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

    private void Update()
    {
        if (dalgaDevamEdiyor || kalanDusmanSayisi >0) return;


        if (suAnkiDalga > dalgalar.Length)
        {
            sayacText.text = "Bölüm Tamamlandý!";
            return;

        }
            dalgaArasiSayac -= Time.deltaTime;
        sayacText.text = "Sonraki Dalga: " + Mathf.Ceil(dalgaArasiSayac).ToString();  //bu metod sayacin sacma ondaliklarini duzeltip tam sayi gormemizi sagliyor

        if (dalgaArasiSayac <= 0)
        {
            StartCoroutine(DalgaBaslat());
            dalgaArasiSayac = 60f;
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
            siradakiDusman.transform.position = spawnPoint.position;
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
            GameObject yeniDusman = Instantiate(aktifDalga.enemyPrefab, spawnPoint.position, Quaternion.identity);
            yeniDusman.SetActive(false);
            enemyPool.Enqueue(yeniDusman);
        }
    }

    public void DusmanOldu(GameObject olenDusman)
    {
        olenDusman.SetActive(false);
        enemyPool.Enqueue(olenDusman);
        kalanDusmanSayisi--;
    }
}
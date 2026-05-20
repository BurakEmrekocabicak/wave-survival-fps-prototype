using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    [Header("Dalga Ayarlarý")]
    public WaveSettings[] dalgalar;
    public Transform[] spawnPoints;
    public float hazirlikSuresi = 60f;

    private int suAnkiDalga = 1;
    private float mevcutSayac;
    private bool dalgaDevamEdiyor = false;
    private bool hazirlikEvresindeMi = false;

    private int kalanDusmanSayisi = 0;
    private int aktifDusmanSayisi = 0;
    private int sonGuncellenenSaniye = -1;

    private Queue<GameObject> spawnKuyrugu = new Queue<GameObject>();
    private Dictionary<string, Queue<GameObject>> gercekHavuz = new Dictionary<string, Queue<GameObject>>();

    private void Awake() { if (Instance == null) Instance = this; else Destroy(gameObject); }
    private void OnEnable() { EventManager.Combat.OnDusmanHavuzaDondu += DusmanOldu; }
    private void OnDisable() { EventManager.Combat.OnDusmanHavuzaDondu -= DusmanOldu; }

    private void Start()
    {
        HazirlikBaslat();
    }

    private void Update()
    {
        if (GameManager.Instance.anlikDurum != GameManager.OyunDurumu.Oynaniyor) return;

        if (dalgaDevamEdiyor)
        {
            if (kalanDusmanSayisi <= 0 && spawnKuyrugu.Count == 0)
            {
                dalgaDevamEdiyor = false;
                kalanDusmanSayisi = 0;
                aktifDusmanSayisi = 0;

                suAnkiDalga++;

                if (suAnkiDalga <= dalgalar.Length)
                    HazirlikBaslat();
                else
                    EventManager.Wave.OnOzelSayacMesaji?.Invoke("LEVEL COMPLETE!");
            }
            return;
        }

        if (hazirlikEvresindeMi)
        {
            MolaSayaciniYonet();
        }
    }

    private void HazirlikBaslat()
    {
        hazirlikEvresindeMi = true;
        mevcutSayac = hazirlikSuresi;
        sonGuncellenenSaniye = -1;

        EventManager.Wave.OnHazirlikBasladi?.Invoke();
    }

    private void MolaSayaciniYonet()
    {
        mevcutSayac -= Time.deltaTime;
        int saniye = Mathf.CeilToInt(mevcutSayac);

        if (saniye != sonGuncellenenSaniye)
        {
            EventManager.Wave.OnMolaSayaciDegisti?.Invoke(saniye);
            sonGuncellenenSaniye = saniye;
        }

        if (Input.GetKeyDown(KeyCode.B) || mevcutSayac <= 0)
        {
            SavasBaslat();
        }
    }

    private void SavasBaslat()
    {
        hazirlikEvresindeMi = false;

        EventManager.Wave.OnOzelSayacMesaji?.Invoke("");
        EventManager.Wave.OnDalgaBasladi?.Invoke();

        StartCoroutine(DalgaBaslatCoroutine());
    }

    IEnumerator DalgaBaslatCoroutine()
    {
        dalgaDevamEdiyor = true;
        EventManager.Wave.OnDalgaDegisti?.Invoke(suAnkiDalga, dalgalar.Length);

        WaveSettings aktifDalga = dalgalar[suAnkiDalga - 1];
        kalanDusmanSayisi = aktifDalga.GetTotalEnemyCount();
        aktifDusmanSayisi = 0;

        DesteyiHazirlaVeKaristir(aktifDalga);

        while (spawnKuyrugu.Count > 0)
        {
            while (aktifDusmanSayisi >= aktifDalga.maxActiveEnemies) yield return null;

            GameObject siradakiDusman = spawnKuyrugu.Dequeue();

            Vector3 hamPozisyon = Vector3.zero;
            if (spawnPoints.Length > 0)
                hamPozisyon = spawnPoints[Random.Range(0, spawnPoints.Length)].position;

            UnityEngine.AI.NavMeshHit hit;
            if (UnityEngine.AI.NavMesh.SamplePosition(hamPozisyon, out hit, 4.0f, UnityEngine.AI.NavMesh.AllAreas))
            {
                siradakiDusman.transform.position = hit.position;
            }
            else
            {
                siradakiDusman.transform.position = hamPozisyon;
            }

            siradakiDusman.SetActive(true);

            aktifDusmanSayisi++;
            yield return new WaitForSeconds(aktifDalga.spawnRate);
        }
    }

    private void DesteyiHazirlaVeKaristir(WaveSettings aktifDalga)
    {
        spawnKuyrugu.Clear();
        List<GameObject> geciciDeste = new List<GameObject>();

        foreach (var enemySetup in aktifDalga.enemies)
        {
            string dusmanTipi = enemySetup.enemyPrefab.name;
            if (!gercekHavuz.ContainsKey(dusmanTipi))
            {
                gercekHavuz[dusmanTipi] = new Queue<GameObject>();
            }

            for (int i = 0; i < enemySetup.spawnCount; i++)
            {
                GameObject obj;
                if (gercekHavuz[dusmanTipi].Count > 0)
                {
                    obj = gercekHavuz[dusmanTipi].Dequeue();
                }
                else
                {
                    // FIX: (0,0,0) konumunda NavMesh hatasý alýnmasýný engellemek için geçerli bir baþlangýç pozisyonu atanýr.
                    Vector3 baslangicPozisyonu = (spawnPoints != null && spawnPoints.Length > 0) ? spawnPoints[0].position : Vector3.zero;

                    obj = Instantiate(enemySetup.enemyPrefab, baslangicPozisyonu, Quaternion.identity);
                    obj.name = dusmanTipi;
                }

                obj.SetActive(false);
                geciciDeste.Add(obj);
            }
        }

        // FISHER-YATES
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
        if (gercekHavuz.ContainsKey(olenDusman.name))
        {
            gercekHavuz[olenDusman.name].Enqueue(olenDusman);
        }
    }
}
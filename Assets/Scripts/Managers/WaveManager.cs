using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    [Header("Dalga Ayarlari")]
    public WaveSettings[] dalgalar;
    public Transform[] spawnPoints;
    public float hazirlikSuresi = 60f;

    private int suAnkiDalga = 1;
    private int kalanDusmanSayisi;

    private bool hazirlikEvresindeMi = false;
    private float mevcutSayac;
    private int sonGuncellenenSaniye = -1;
    private bool dalgaDevamEdiyor = false;

    // TEK OTORİTE (Single Source of Truth)
    private HashSet<EnemyHealth> aliveEnemies = new HashSet<EnemyHealth>();
    private Dictionary<int, Queue<GameObject>> havuz = new Dictionary<int, Queue<GameObject>>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        HazirlikBaslat();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.anlikDurum != GameManager.OyunDurumu.Oynaniyor) return;

        if (hazirlikEvresindeMi)
        {
            MolaSayaciniYonet();
        }
    }

    private void HazirlikBaslat()
    {
        hazirlikEvresindeMi = true;
        dalgaDevamEdiyor = false;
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
        dalgaDevamEdiyor = true;

        EventManager.Wave.OnOzelSayacMesaji?.Invoke("");
        EventManager.Wave.OnDalgaBasladi?.Invoke();

        if (dalgalar.Length > 0 && suAnkiDalga <= dalgalar.Length)
        {
            StartCoroutine(WaveRoutine(dalgalar[suAnkiDalga - 1]));
        }
    }

    public void ReportEnemySpawned(EnemyHealth enemy)
    {
        aliveEnemies.Add(enemy);
    }

    public void ReportEnemyDeath(EnemyHealth enemy)
    {
        aliveEnemies.Remove(enemy);
        kalanDusmanSayisi = Mathf.Max(0, kalanDusmanSayisi - 1);

        if (dalgaDevamEdiyor && kalanDusmanSayisi <= 0 && aliveEnemies.Count == 0)
        {
            suAnkiDalga++;
            if (suAnkiDalga <= dalgalar.Length)
            {
                HazirlikBaslat();
            }
            else
            {
                EventManager.Wave.OnTumDalgalarTamamlandi?.Invoke();
                EventManager.Wave.OnOzelSayacMesaji?.Invoke("LEVEL COMPLETE!");
            }
        }
    }

    public void ReturnToPool(GameObject enemy, int prefabID)
    {
        enemy.SetActive(false);
        if (!havuz.ContainsKey(prefabID)) havuz[prefabID] = new Queue<GameObject>();

        if (!havuz[prefabID].Contains(enemy))
        {
            havuz[prefabID].Enqueue(enemy);
        }
    }

    IEnumerator WaveRoutine(WaveSettings wave)
    {
        EventManager.Wave.OnDalgaDegisti?.Invoke(suAnkiDalga, dalgalar.Length);

        kalanDusmanSayisi = wave.GetTotalEnemyCount();
        aliveEnemies.Clear();

        foreach (WaveSegment segment in wave.segments)
        {
            if (segment.enemyPrefab == null)
            {
                yield return new WaitForSeconds(segment.postSegmentDelay);
                continue;
            }

            int prefabID = segment.enemyPrefab.GetInstanceID();

            for (int i = 0; i < segment.spawnCount; i++)
            {
                while (aliveEnemies.Count >= wave.maxActiveEnemies)
                {
                    yield return null;
                }

                // 1. Önce spawn noktasını belirle
                Transform sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
                GameObject enemyObj;

                if (havuz.ContainsKey(prefabID) && havuz[prefabID].Count > 0)
                {
                    enemyObj = havuz[prefabID].Dequeue();
                }
                else
                {
                    // 2. ÇÖZÜM: Zombiyi havada değil, direkt seçilen spawn noktasında Instantiate et.
                    enemyObj = Instantiate(segment.enemyPrefab, sp.position, Quaternion.identity);

                    if (enemyObj.TryGetComponent(out NavMeshAgent tempAgent)) tempAgent.enabled = false;
                    enemyObj.GetComponent<EnemyHealth>().prefabInstanceID = prefabID;
                }

                NavMeshAgent agent = enemyObj.GetComponent<NavMeshAgent>();

                if (agent != null)
                {
                    agent.enabled = false;
                    if (NavMesh.SamplePosition(sp.position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                        enemyObj.transform.position = hit.position;
                    else
                        enemyObj.transform.position = sp.position;

                    enemyObj.SetActive(true);
                    agent.enabled = true;
                }
                else
                {
                    enemyObj.transform.position = sp.position;
                    enemyObj.SetActive(true);
                }

                ReportEnemySpawned(enemyObj.GetComponent<EnemyHealth>());

                if (i < segment.spawnCount - 1)
                {
                    yield return new WaitForSeconds(segment.spawnRate);
                }
            }

            yield return new WaitForSeconds(segment.postSegmentDelay);
        }
    }
}
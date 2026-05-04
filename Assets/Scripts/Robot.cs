using StarterAssets;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Robot : MonoBehaviour
{
    public Transform baseKonumu;
    public float farketmeMesafesi = 5f;
    public float delay = 0.2f;

    private NavMeshAgent agent;
    private FirstPersonController player;

    private float farketmeMesafesiKaresi;
    private bool oyuncuyuKovaliyorMu = false;
    private bool hasAggroed = false; // Tanýmlama buraya alýndý

    public string[] idleSesHavuzu;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        farketmeMesafesiKaresi = farketmeMesafesi * farketmeMesafesi;

        player = FindFirstObjectByType<FirstPersonController>();
        BaseHealth bulunanUs = FindFirstObjectByType<BaseHealth>();
        if (bulunanUs != null) baseKonumu = bulunanUs.transform;
    }

    private void OnEnable()
    {
        hasAggroed = false; // Obje havuzundan çýkarken state sýfýrlanmalý

        if (agent != null) agent.enabled = true;

        if (baseKonumu != null)
        {
            StartCoroutine(UpdatePath());
        }
        StartCoroutine(RastgeleSesCal());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (agent != null && agent.isActiveAndEnabled) agent.enabled = false;
    }

    private IEnumerator RastgeleSesCal()
    {
        while (true)
        {
            float beklemeSuresi = UnityEngine.Random.Range(4f, 12f);
            yield return new WaitForSeconds(beklemeSuresi);

            if (idleSesHavuzu != null && idleSesHavuzu.Length > 0)
            {
                int rastgeleIndex = UnityEngine.Random.Range(0, idleSesHavuzu.Length);
                string secilenSes = idleSesHavuzu[rastgeleIndex];

                AudioManager.Instance.Cal3D(secilenSes, transform.position);
            }
        }
    }

    private IEnumerator UpdatePath()
    {
        HedefBelirle(baseKonumu.position, false);

        while (player != null && baseKonumu != null)
        {
            float oyuncuyaOlanMesafeKaresi = (transform.position - player.transform.position).sqrMagnitude;

            if (oyuncuyaOlanMesafeKaresi <= farketmeMesafesiKaresi)
            {
                HedefBelirle(player.transform.position, true);
            }
            else
            {
                if (oyuncuyuKovaliyorMu == true)
                {
                    HedefBelirle(baseKonumu.position, false);
                }
            }

            yield return new WaitForSeconds(delay);
        }
    }

    private void HedefBelirle(Vector3 hedefPozisyon, bool kovaliyorDurumu)
    {
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.SetDestination(hedefPozisyon);

        
            if (kovaliyorDurumu && !hasAggroed)
            {
                AudioManager.Instance.Cal3D("ZombieAgro", transform.position);
                hasAggroed = true;
            }
            else if (!kovaliyorDurumu && hasAggroed)
            {
                hasAggroed = false;
            }

            oyuncuyuKovaliyorMu = kovaliyorDurumu;
        }
    }
}
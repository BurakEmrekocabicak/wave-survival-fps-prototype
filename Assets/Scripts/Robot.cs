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
        if (agent != null) agent.enabled = true;

        if (baseKonumu != null)
        {
            StartCoroutine(UpdatePath());
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (agent != null && agent.isActiveAndEnabled) agent.enabled = false;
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

            // DEÐÝÞÝKLÝK: Durum deðiþkeni sadece komut baþarýyla iletildiyse güncellenir.
            // Ajan kapalýysa komut iþlenmez ve durum deðiþmez. Böylece ajan açýldýðýnda komut tekrar gönderilebilir.
            oyuncuyuKovaliyorMu = kovaliyorDurumu;
        }
    }
}
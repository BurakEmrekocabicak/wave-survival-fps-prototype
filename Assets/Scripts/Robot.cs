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

    // Optimizasyon: Karekök iþleminden kaçýnmak için mesafenin karesini tutuyoruz
    private float farketmeMesafesiKaresi;
    private bool oyuncuyuKovaliyorMu = false;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        farketmeMesafesiKaresi = farketmeMesafesi * farketmeMesafesi;

                                                                         /* Player ve Base objelerini havuzda her doðuþta
                                                                          aramak yerine Awake içinde 1 kere arayýp hafýzaya alýnýyor*/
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
                                                /*düþman havuza atýldýðýnda (veya öldüðünde)
                                                // döngüyü tamamen durdur ve NavMesh hesaplamalarýný kapa*/
        StopAllCoroutines();
        if (agent != null) agent.enabled = false;
    }

    private IEnumerator UpdatePath()
    {
        HedefBelirle(baseKonumu.position);
        oyuncuyuKovaliyorMu = false;

        while (player != null && baseKonumu != null)
        {
            float oyuncuyaOlanMesafeKaresi = (transform.position - player.transform.position).sqrMagnitude;

            if (oyuncuyaOlanMesafeKaresi <= farketmeMesafesiKaresi)
            {
                HedefBelirle(player.transform.position);
                oyuncuyuKovaliyorMu = true;
            }
            else
            {
                if (oyuncuyuKovaliyorMu == true)
                {
                    HedefBelirle(baseKonumu.position);
                    oyuncuyuKovaliyorMu = false;
                }
            }

            yield return new WaitForSeconds(delay);
        }
    }
    private void HedefBelirle(Vector3 hedefPozisyon)
    {
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.SetDestination(hedefPozisyon);
        }
    }
}
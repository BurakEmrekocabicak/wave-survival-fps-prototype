using StarterAssets;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
                                                                                   //bu kodu optimize ettim eski basit olahn masaüstümde
public class Robot : MonoBehaviour
{
    public Transform baseKonumu;
    public float farketmeMesafesi = 5f;
    public float delay = 0.2f;

    private NavMeshAgent agent;
    private FirstPersonController player;

    //Optimizasyon: Karekök iþleminden kaçýnmak için mesafenin karesini tutuyoruz
    private float farketmeMesafesiKaresi;
    private bool oyuncuyuKovaliyorMu = false;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        // Bilgisayar mesafe ölçerken karekök almak yerine doðrudan 25 ile kýyaslayacak.
        farketmeMesafesiKaresi = farketmeMesafesi * farketmeMesafesi;
    }

    private void OnEnable()
    {
        player = FindFirstObjectByType<FirstPersonController>();
        BaseHealth bulunanUs = FindFirstObjectByType<BaseHealth>();
        if (bulunanUs != null)
        {
            baseKonumu = bulunanUs.transform;
            StartCoroutine(UpdatePath());
        }
    }

    private IEnumerator UpdatePath()
    {
       
        agent.SetDestination(baseKonumu.position);
        oyuncuyuKovaliyorMu = false;
      

        while (player != null && baseKonumu != null)
        {
            // Vector3.Distance yerine, çok daha performanslý olan karesel mesafe ölçümü
            float oyuncuyaOlanMesafeKaresi = (transform.position - player.transform.position).sqrMagnitude;

       
            if (oyuncuyaOlanMesafeKaresi <= farketmeMesafesiKaresi)
            {
               
                agent.SetDestination(player.transform.position);
                oyuncuyuKovaliyorMu = true;
            }
            else 
            {
               
                if (oyuncuyuKovaliyorMu == true)
                {
                    
                    agent.SetDestination(baseKonumu.position);
                    oyuncuyuKovaliyorMu = false;
                }

           
            }

           
            yield return new WaitForSeconds(delay);
        }
    }
}
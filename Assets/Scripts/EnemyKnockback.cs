using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Rigidbody))]
public class EnemyKnockback : MonoBehaviour
{
    public float geriyeItilmeMesafesi = 2.5f;
    public float kaymaSuresi = 0.15f;
    public float sersemlemeSuresi = 1.5f;

    private NavMeshAgent agent;
    private Rigidbody rb;
    private bool isStunned = false;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }
    public void TekmeYedi(Vector3 vurusYonu)
    {
        if (isStunned) return;

        StartCoroutine(KnockbackRoutine(vurusYonu));
    }

    private IEnumerator KnockbackRoutine(Vector3 vurusYonu)
    {
        isStunned = true;
        if (agent != null && agent.isActiveAndEnabled)
        {
            agent.enabled = false;
        }
        Vector3 safYatayYon = new Vector3(vurusYonu.x, 0f, vurusYonu.z).normalized;

        Vector3 baslangicPozisyonu = transform.position;
        Vector3 hedefPozisyon = baslangicPozisyonu + (safYatayYon * geriyeItilmeMesafesi);

        float gecenZaman = 0f;
        while (gecenZaman < kaymaSuresi)
        {
            gecenZaman += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, gecenZaman / kaymaSuresi);

            Vector3 yeniPozisyon = Vector3.Lerp(baslangicPozisyonu, hedefPozisyon, t);


            yeniPozisyon.y = baslangicPozisyonu.y;

            transform.position = yeniPozisyon;

            yield return null;
        }

        hedefPozisyon.y = baslangicPozisyonu.y;
        transform.position = hedefPozisyon;
        float kalanBeklemeSuresi = sersemlemeSuresi - kaymaSuresi;
        if (kalanBeklemeSuresi > 0)
        {
            yield return new WaitForSeconds(kalanBeklemeSuresi);
        }

        if (agent != null)
        {
            NavMeshHit hit;
            // Zombi havada veya duvarda kaldýysa onu en yakýn yürünebilir zemine güvenlice çeker
            if (NavMesh.SamplePosition(transform.position, out hit, 0.05f, NavMesh.AllAreas))
            {
                transform.position = hit.position;
                agent.enabled = true; // tekrar koþmaya baþlasýn
            }
        }

        isStunned = false; 
    }
}
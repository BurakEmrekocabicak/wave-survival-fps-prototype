using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using StarterAssets;

public class Robot : MonoBehaviour
{
    public enum ZombieState { Spawning, Chasing, Attacking, Staggered, Dead }
    [Header("Durum")]
    public ZombieState currentState = ZombieState.Spawning;

    public Transform baseKonumu;
    public float farketmeMesafesi = 5f;
    public float saldiriMesafesi = 2f;
    public float delay = 0.2f;

    private NavMeshAgent agent;
    private FirstPersonController player;
    private Animator animator;

    private float farketmeMesafesiKaresi;
    private float saldiriMesafesiKaresi;
    private bool hasAggroed = false;

    public string[] idleSesHavuzu;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        farketmeMesafesiKaresi = farketmeMesafesi * farketmeMesafesi;
        saldiriMesafesiKaresi = saldiriMesafesi * saldiriMesafesi;

        player = FindFirstObjectByType<FirstPersonController>();
        BaseHealth bulunanUs = FindFirstObjectByType<BaseHealth>();
        if (bulunanUs != null) baseKonumu = bulunanUs.transform;
    }

    private void OnEnable()
    {
        hasAggroed = false;
        currentState = ZombieState.Chasing;

        if (agent != null) agent.enabled = true;

        if (baseKonumu != null)
        {
            StartCoroutine(UpdatePathAndState());
        }
        StartCoroutine(RastgeleSesCal());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (agent != null && agent.isActiveAndEnabled) agent.enabled = false;
    }

    private void Update()
    {
        // Ölü zombinin gereksiz yere fiziksel hýz hesaplamasýný ve animator beslemesini engelliyoruz
        if (currentState == ZombieState.Dead) return;

        if (animator != null && agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            animator.SetFloat("Speed", agent.velocity.magnitude);
        }
    }

    private IEnumerator UpdatePathAndState()
    {
        while (currentState != ZombieState.Dead)
        {
            // KESÝN KORUMA: Ajan aktif deðilse veya NavMesh'e henüz oturmadýysa frame atla
            if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh)
            {
                yield return new WaitForSeconds(delay);
                continue;
            }

            // Sendeleme veya saldýrý durumunda hareket etmesini engelle
            if (currentState == ZombieState.Staggered || currentState == ZombieState.Attacking)
            {
                agent.isStopped = true;
                yield return new WaitForSeconds(delay);
                continue;
            }

            // Takip durumundaysa ve her þey yolundaysa ajaný yürüt
            agent.isStopped = false;

            if (player != null && baseKonumu != null)
            {
                float oyuncuyaOlanMesafeKaresi = (transform.position - player.transform.position).sqrMagnitude;

                // Hedef Seçimi
                Transform guncelHedef = (oyuncuyaOlanMesafeKaresi <= farketmeMesafesiKaresi) ? player.transform : baseKonumu;
                HedefBelirle(guncelHedef.position, guncelHedef == player.transform);

                // Saldýrý Kontrolü
                float hedefeOlanMesafeKaresi = (transform.position - guncelHedef.position).sqrMagnitude;
                if (hedefeOlanMesafeKaresi <= saldiriMesafesiKaresi)
                {
                    StartCoroutine(AttackRoutine());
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
        }
    }

    private IEnumerator AttackRoutine()
    {
        currentState = ZombieState.Attacking;
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh) agent.isStopped = true;

        if (animator != null) animator.SetTrigger("Attack");

        yield return new WaitForSeconds(1.5f);

        // Eðer rutin beklenirken zombi öldüyse durumu tekrar Chasing'e çekmesini engelliyoruz
        if (currentState == ZombieState.Dead) yield break;

        currentState = ZombieState.Chasing;
    }

    public void TakeHitStagger()
    {
        if (currentState == ZombieState.Dead) return;
        StartCoroutine(StaggerRoutine());
    }

    private IEnumerator StaggerRoutine()
    {
        currentState = ZombieState.Staggered;
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh) agent.isStopped = true;

        if (animator != null) animator.SetTrigger("Hit");
        yield return new WaitForSeconds(0.5f);

        if (currentState == ZombieState.Dead) yield break;

        currentState = ZombieState.Chasing;
    }

    public void Die()
    {
        currentState = ZombieState.Dead;
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh) agent.isStopped = true;

        StopAllCoroutines();
    }

    private IEnumerator RastgeleSesCal()
    {
        while (currentState != ZombieState.Dead)
        {
            float beklemeSuresi = UnityEngine.Random.Range(4f, 12f);
            yield return new WaitForSeconds(beklemeSuresi);

            if (idleSesHavuzu != null && idleSesHavuzu.Length > 0 && currentState == ZombieState.Chasing)
            {
                int rastgeleIndex = UnityEngine.Random.Range(0, idleSesHavuzu.Length);
                AudioManager.Instance.Cal3D(idleSesHavuzu[rastgeleIndex], transform.position);
            }
        }
    }
}
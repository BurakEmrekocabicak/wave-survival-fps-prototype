using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using StarterAssets;

public class Robot : MonoBehaviour
{
    public enum ZombieState { Spawning, Chasing, Attacking, Staggered, Dead }

    [Header("State")]
    public ZombieState currentState = ZombieState.Spawning;

    [Header("Target")]
    public Transform baseKonumu;
    private FirstPersonController player;

    [Header("Ranges")]
    public float farketmeMesafesi = 8f;
    public float saldiriMesafesi = 2f;
    [Tooltip("Üs modeli büyükse bu değeri artır, zombi duvarın içine girmeye çalışmasın.")]
    public float baseSaldiriMesafesi = 3.5f;

    [Header("Tuning")]
    [Tooltip("Hedef guncelleme sıkligi. Performans icin 0.2 onerilir.")]
    public float decisionRate = 0.2f;
    [Tooltip("Zombinin iki saldırısı arasındaki bekleme süresi (Saniye)")]
    public float saldiriBeklemeSuresi = 1.0f;

    private NavMeshAgent agent;
    private Animator animator;

    [Header("Combat")]
    [SerializeField] int zombieDamage = 1;

    private bool isKnockbackStunned = false;
    private bool isAttacking = false;
    private bool hasAggroed = false;
    private float nextAttackTime = 0f;

    private Transform currentAttackTarget;
    private float currentAttackRangeLimit;

    public string[] idleSesHavuzu;

    public bool IsKnockbackStunned => isKnockbackStunned;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        player = FindFirstObjectByType<FirstPersonController>();
    }

    private void OnEnable()
    {
        currentState = ZombieState.Chasing;
        isKnockbackStunned = false;
        isAttacking = false;
        hasAggroed = false;
        nextAttackTime = 0f;
        currentAttackTarget = null;

        if (BaseHealth.Instance != null)
        {
            baseKonumu = BaseHealth.Instance.transform;
        }

        if (agent != null)
        {
            agent.enabled = true;
            agent.velocity = Vector3.zero;
            agent.nextPosition = transform.position;

            if (agent.isOnNavMesh)
            {
                agent.ResetPath();

                Transform ilkHedef = GetTarget();
                if (ilkHedef != null)
                {
                    agent.SetDestination(ilkHedef.position);

                    Vector3 lookDir = (ilkHedef.position - transform.position).normalized;
                    lookDir.y = 0;
                    if (lookDir != Vector3.zero)
                    {
                        transform.rotation = Quaternion.LookRotation(lookDir);
                    }
                }
            }
        }

        StartCoroutine(AIUpdateLoop());
        StartCoroutine(RastgeleSesCal());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (agent != null && agent.isActiveAndEnabled)
            agent.enabled = false;
    }

    private void Update()
    {
        if (currentState == ZombieState.Dead) return;

        if (isAttacking && currentAttackTarget != null)
        {
            FaceTarget(currentAttackTarget);
        }

        UpdateAnim();
    }

    private void FaceTarget(Transform target)
    {
        Vector3 direction = (target.position - transform.position).normalized;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 8f);
        }
    }

    private void UpdateAnim()
    {
        if (animator == null || agent == null) return;

        bool locked = isKnockbackStunned || isAttacking || currentState == ZombieState.Staggered;
        float targetSpeed = locked ? 0f : agent.velocity.magnitude;

        animator.SetFloat("Speed", targetSpeed, 0.1f, Time.deltaTime);
    }

    private IEnumerator AIUpdateLoop()
    {
        WaitForSeconds wait = new WaitForSeconds(decisionRate);

        while (currentState != ZombieState.Dead)
        {
            if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh)
            {
                yield return wait;
                continue;
            }

            if (isKnockbackStunned || isAttacking || currentState == ZombieState.Staggered)
            {
                if (!agent.isStopped) agent.isStopped = true;
                yield return wait;
                continue;
            }

            if (agent.isStopped) agent.isStopped = false;

            Transform target = GetTarget();

            if (target != null)
            {
                float dist = Vector3.Distance(transform.position, target.position);

                if (Vector3.Distance(agent.destination, target.position) > 0.5f)
                {
                    agent.SetDestination(target.position);
                }

                if (!hasAggroed && target == player.transform)
                {
                    AudioManager.Instance.Cal3D("ZombieAgro", transform.position);
                    hasAggroed = true;
                }

                float gecerliSaldiriMesafesi = (target == player.transform) ? saldiriMesafesi : baseSaldiriMesafesi;

                if (dist <= gecerliSaldiriMesafesi && !isAttacking && Time.time >= nextAttackTime)
                {
                    StartCoroutine(AttackRoutine(target, gecerliSaldiriMesafesi));
                }
            }

            yield return wait;
        }
    }

    private Transform GetTarget()
    {
        if (player == null || baseKonumu == null) return baseKonumu;

        float playerDist = Vector3.Distance(transform.position, player.transform.position);

        return (playerDist <= farketmeMesafesi) ? player.transform : baseKonumu;
    }

    private IEnumerator AttackRoutine(Transform currentTarget, float rangeLimit)
    {
        isAttacking = true;
        currentState = ZombieState.Attacking;

        currentAttackTarget = currentTarget;
        currentAttackRangeLimit = rangeLimit;

        if (agent != null) agent.isStopped = true;

        if (animator != null)
            animator.SetTrigger("Attack");

        yield return new WaitForSeconds(2.0f);

        if (isAttacking)
        {
            FinishAttackAnimation();
        }
    }

    public void ExecuteAttackHit()
    {
        if (currentState == ZombieState.Dead || currentAttackTarget == null) return;

        float dist = Vector3.Distance(transform.position, currentAttackTarget.position);

        if (dist <= currentAttackRangeLimit + 0.5f)
        {
            if (currentAttackTarget == player.transform)
            {
                PlayerHealth pHealth = currentAttackTarget.GetComponent<PlayerHealth>();
                if (pHealth != null) pHealth.TakeDamage(zombieDamage);
            }
            else if (currentAttackTarget == baseKonumu)
            {
                BaseHealth bHealth = currentAttackTarget.GetComponent<BaseHealth>();
                if (bHealth != null) bHealth.TakeDamage(zombieDamage);
            }
        }
    }

    public void FinishAttackAnimation()
    {
        if (!isAttacking) return;

        isAttacking = false;
        nextAttackTime = Time.time + saldiriBeklemeSuresi;

        if (currentState != ZombieState.Dead)
        {
            currentState = ZombieState.Chasing;
        }
    }

    public void SetKnockbackStun(bool active)
    {
        if (currentState == ZombieState.Dead) return;

        isKnockbackStunned = active;

        if (active)
        {
            currentState = ZombieState.Staggered;

            if (agent != null)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }

            if (animator != null)
                animator.SetTrigger("Hit");

            return;
        }

        currentState = ZombieState.Chasing;
    }

    public void TakeHitStagger(float duration = 0.5f)
    {
        if (currentState == ZombieState.Dead) return;

        // SİSTEM: Eski genel "Hit" trigger'ı kaldırıldı.
        // Zombi Animator'ı artık EnemyHealth.VurusAnimasyonuOynat() ile (trig_HitHead / trig_HitBody) tetikleniyor.
        // NavMeshAgent bilerek durdurulmuyor, zombi hız kesmeden üzerine gelmeye devam edecek.
    }

    public void Die()
    {
        currentState = ZombieState.Dead;
        isKnockbackStunned = false;
        isAttacking = false;

        StopAllCoroutines();

        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
    }

    private IEnumerator RastgeleSesCal()
    {
        while (currentState != ZombieState.Dead)
        {
            yield return new WaitForSeconds(Random.Range(4f, 10f));

            if (currentState == ZombieState.Chasing &&
                idleSesHavuzu != null && idleSesHavuzu.Length > 0)
            {
                int i = Random.Range(0, idleSesHavuzu.Length);
                AudioManager.Instance.Cal3D(idleSesHavuzu[i], transform.position);
            }
        }
    }
}
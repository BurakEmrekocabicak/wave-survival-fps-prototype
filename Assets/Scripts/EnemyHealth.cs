using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Dusman Ayarlari")]
    [SerializeField] float health;
    [SerializeField] int kacAltin = 20;
    public Kalkan zombiKalkani;
    [SerializeField] float olumSuresi = 1.5f;
    private CapsuleCollider anaKapsulCollider;

    [Header("Gorsel Hizalama Ayarlari")]
    [SerializeField] private Transform modelRoot;
    [SerializeField] private SkinnedMeshRenderer zombiMeshRenderer;
    [SerializeField] private Transform rootOffset;
    [SerializeField] private float deathGroundY = 0f;

    [Header("Combat Juice")]
    [SerializeField] private float headshotStaggerDuration = 0.35f;

    Animator anim;
    bool isDead = false;
    NavMeshAgent agent;
    Collider m_collider;
    Robot robotBeyni;
    EnemyDeathFeedback deathFeedback;
    private Vector3 prefabLocalScale;

    private void Awake()
    {
        m_collider = GetComponent<Collider>();
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        robotBeyni = GetComponent<Robot>();
        anaKapsulCollider = GetComponent<CapsuleCollider>();
        deathFeedback = GetComponent<EnemyDeathFeedback>();
        prefabLocalScale = transform.localScale;
    }

    private void OnEnable()
    {
        health = 3f;
        isDead = false;

        if (m_collider != null) m_collider.enabled = true;
        if (anaKapsulCollider != null) anaKapsulCollider.enabled = true;

        if (agent != null)
        {
            agent.enabled = true;
            if (agent.isActiveAndEnabled && agent.isOnNavMesh) agent.isStopped = false;
        }

        if (robotBeyni != null) robotBeyni.enabled = true;

        if (modelRoot != null)
        {
            modelRoot.localPosition = Vector3.zero;
        }

        transform.localScale = prefabLocalScale;
        if (anim != null) anim.speed = 1f;
    }

    public void TakeDamage(float damage, ZombieHitbox.BodyPart bodyPart, Vector3 vurusYonu)
    {
        if (isDead) return;
        health -= damage;

        if (bodyPart == ZombieHitbox.BodyPart.Head)
        {
            AudioManager.Instance.Cal3D("HeadshotHit", transform.position);
        }
        else
        {
            AudioManager.Instance.Cal3D("ZombiHit", transform.position);
        }

        if (health <= 0)
        {
            Die(bodyPart, vurusYonu);
        }
        else if (robotBeyni != null)
        {
            float staggerSure = bodyPart == ZombieHitbox.BodyPart.Head ? headshotStaggerDuration : 0.5f;
            robotBeyni.TakeHitStagger(staggerSure);
        }
    }

    void Die(ZombieHitbox.BodyPart bodyPart, Vector3 vurusYonu)
    {
        if (isDead) return;
        isDead = true;

        var knockback = GetComponent<EnemyKnockback>();
        if (knockback != null) knockback.KnockbackIptalEt();

        if (robotBeyni != null)
        {
            robotBeyni.Die();
            robotBeyni.enabled = false;
        }

        if (anaKapsulCollider != null) anaKapsulCollider.enabled = false;
        if (m_collider != null) m_collider.enabled = false;

        if (agent != null && agent.isActiveAndEnabled)
        {
            if (agent.isOnNavMesh) agent.isStopped = true;
            agent.ResetPath();
            agent.enabled = false;
        }

        if (anim != null)
        {
            anim.applyRootMotion = false;
            anim.SetTrigger("Die");
        }

        if (deathFeedback != null)
        {
            deathFeedback.PlayDeath(bodyPart, vurusYonu, anim);
        }
        else if (anim != null)
        {
            anim.speed = 1f;
        }

        if (zombiKalkani != null) zombiKalkani.ZombiOluKalkaniDusur();

        AudioManager.Instance.Cal3D("ZombieDeath", transform.position);
        EventManager.Combat.OnDusmanOldu?.Invoke(kacAltin);

        StartCoroutine(YokOlmayiBekle());
    }

    private void LateUpdate()
    {
        if (!isDead || rootOffset == null) return;

        rootOffset.localPosition = new Vector3(0f, deathGroundY, 0f);
    }

    IEnumerator YokOlmayiBekle()
    {
        yield return new WaitForSeconds(olumSuresi);
        EventManager.Combat.OnDusmanHavuzaDondu?.Invoke(gameObject);
    }
}

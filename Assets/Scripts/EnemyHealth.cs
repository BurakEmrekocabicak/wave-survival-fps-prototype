using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Düþman Ayarlarý")]
    [SerializeField] float health;
    [SerializeField] int kacAltin = 20;
    public Kalkan zombiKalkani;
    [SerializeField] float olumSuresi = 1.5f;
    private CapsuleCollider anaKapsulCollider;

    [Header("Görsel Hizalama Ayarlarý")]
    [SerializeField] private Transform modelRoot;
    // Zombinin asýl görünür gövdesine ait SkinnedMeshRenderer bileþeni
    [SerializeField] private SkinnedMeshRenderer zombiMeshRenderer;
    [SerializeField] private Transform rootOffset;
    [SerializeField] private float deathGroundY = 0f;
    Animator anim;
    bool isDead = false;
    NavMeshAgent agent;
    Collider m_collider;
    Robot robotBeyni;

    private void Awake()
    {
        m_collider = GetComponent<Collider>();
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        robotBeyni = GetComponent<Robot>();
        anaKapsulCollider = GetComponent<CapsuleCollider>();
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
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;
        health -= damage;
        AudioManager.Instance.Cal3D("ZombiHit", transform.position);

        if (health <= 0)
        {
            Die();
        }
        else
        {
            if (robotBeyni != null) robotBeyni.TakeHitStagger();
        }
    }

    void Die()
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
            anim.speed = 1f;
            anim.SetTrigger("Die");
        }

        if (zombiKalkani != null) zombiKalkani.ZombiOluKalkaniDusur();

        AudioManager.Instance.Cal3D("ZombieDeath", transform.position);
        EventManager.Combat.OnDusmanOldu?.Invoke(kacAltin);

        StartCoroutine(YokOlmayiBekle());
    }

    private void LateUpdate()
    {
        if (!isDead || rootOffset == null) return;

        rootOffset.localPosition = new Vector3(
            0f,
            deathGroundY,
            0f
        );
    }
    IEnumerator YokOlmayiBekle()
    {
        yield return new WaitForSeconds(olumSuresi);
        EventManager.Combat.OnDusmanHavuzaDondu?.Invoke(gameObject);
    }
}
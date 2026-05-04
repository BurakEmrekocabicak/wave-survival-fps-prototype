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

    Animator anim;
    bool isDead = false;
    NavMeshAgent agent;

    Collider collider;
    private void Awake()
    {
        collider= GetComponent<Collider>();
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
    }
    private void OnEnable()
    {
        health = 3f;
        isDead = false;

       
        if (collider != null) collider.enabled = true;

  
        Robot robotBeyni = GetComponent<Robot>();
        if (robotBeyni != null)
        {
            robotBeyni.enabled = true;
        }
    }

    public void TakeDamage(float damage)
    {  
      AudioManager.Instance.Cal3D("ZombiHit", transform.position);
        if (isDead) return;

        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        EnemyKnockback knockback = GetComponent<EnemyKnockback>();
        if (knockback != null)
        {
            knockback.KnockbackIptalEt();
        }

        isDead = true;
        GetComponentInChildren<Animator>().applyRootMotion = true;
        if (anim != null)
        {
            anim.SetTrigger("Dying");
        }
        AudioManager.Instance.Cal3D("ZombieDeath", transform.position);
        gameObject.GetComponent<Collider>().enabled = false;
        GetComponent<UnityEngine.AI.NavMeshAgent>().enabled = false;

        if (collider != null) collider.enabled = false;

        Robot robotBeyni = GetComponent<Robot>();
        if (robotBeyni != null)
        {
            robotBeyni.enabled = false;
        }

        if (zombiKalkani != null)
        {
            zombiKalkani.ZombiOluKalkaniDusur();
        }
    
  
        EventManager.Combat.OnDusmanOldu?.Invoke(kacAltin);
        StartCoroutine(YokOlmayiBekle());

       
    }

    IEnumerator YokOlmayiBekle()
    {
        yield return new WaitForSeconds(olumSuresi);
        // Süre dolduktan sonra WaveManager'a haber ver ve sahneden kaldýr
        // WaveManager.Instance.DusmanOldu(gameObject);
        EventManager.Combat.OnDusmanHavuzaDondu?.Invoke(gameObject);

    }

}
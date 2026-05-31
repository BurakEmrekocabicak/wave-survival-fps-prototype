using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Kalkan (Varsa)")]
    public Kalkan zombiKalkani;
        
    [Header("Zombi Ses Ayarlarý")]
    [SerializeField] private string olumSesiIsmi = "ZombieDeath";

    [Header("Dusman Ayarlari")]
    [SerializeField] float maxHealth = 3f;
    [SerializeField] int kacAltin = 20;
    [SerializeField] float olumSuresi = 4.0f;

    [HideInInspector] public int prefabInstanceID;

    private float health;
    private bool isDead = false;

    Animator anim;
    NavMeshAgent agent;
    Robot robotBeyni;
    EnemyDeathFeedback deathFeedback;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        robotBeyni = GetComponent<Robot>();
        deathFeedback = GetComponent<EnemyDeathFeedback>();
    }

    private void OnEnable()
    {
        if (agent != null && !agent.isOnNavMesh) return;
        health = maxHealth;
        isDead = false;

        if (zombiKalkani != null)
        {
            zombiKalkani.gameObject.SetActive(true);
        }
        // Pool'dan çýkarken sistemleri sýfýrla
        if (agent)
        {
            agent.enabled = true;
            agent.isStopped = false;
        }
        if (robotBeyni) robotBeyni.enabled = true;
        if (anim)
        {
            anim.enabled = true; // Animator'ý tekrar aktif et
            anim.applyRootMotion = true; // Koþarken Root Motion açýk olmalý
        }

        if (deathFeedback != null) deathFeedback.ResetDeathState(anim);
    }

    public void TakeDamage(float damage, ZombieHitbox.BodyPart bodyPart, Vector3 vurusYonu)
    {
        if (isDead) return;

        health -= damage;
        EventManager.Combat.OnDusmanVuruldu?.Invoke(bodyPart);
        if (deathFeedback != null) deathFeedback.PlayHitFlash();

        if (health <= 0)
        {
            Die(bodyPart, vurusYonu);
        }
        else if (robotBeyni != null)
        {
            robotBeyni.TakeHitStagger(0.5f);
        }
    }

    void Die(ZombieHitbox.BodyPart bodyPart, Vector3 vurusYonu)
    {
        if (isDead) return;
        isDead = true;

        // 1. Otorite Bildirimi
        if (WaveManager.Instance != null) WaveManager.Instance.ReportEnemyDeath(this);
        EventManager.Combat.OnDusmanOldu?.Invoke(kacAltin);
        AudioManager.Instance.Cal3D(olumSesiIsmi, transform.position);

        // 2. AI ve Hareket Sistemlerini Anýnda Kilitle
        if (robotBeyni) robotBeyni.Die();
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        // 3. Ölüm Animasyonu
        if (anim)
        {
            if (zombiKalkani != null)
            {
                zombiKalkani.ZombiOluKalkaniDusur();
            }
            anim.applyRootMotion = false; // Ölüm anýnda Root Motion'ý kapat (Süzülmeyi durdurur)
            anim.SetTrigger("Die");
        }

        // 4. Fizik Geri Bildirimi
        if (deathFeedback != null) deathFeedback.PlayDeath(bodyPart, vurusYonu, anim);

        StartCoroutine(DespawnRoutine());
    }

    IEnumerator DespawnRoutine()
    {
        yield return new WaitForSeconds(olumSuresi);

        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.ReturnToPool(gameObject, prefabInstanceID);
        }
    }
    public void VurusAnimasyonuOynat(ZombieHitbox.BodyPart bodyPart)
    {
        if (anim == null || isDead) return;
        anim.SetTrigger("Hit");
    }
}
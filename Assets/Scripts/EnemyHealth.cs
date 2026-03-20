using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Düþman Ayarlarý")]

    [SerializeField] float health = 3f;
    [SerializeField] int kacAltin = 20;

    [SerializeField] float olumSuresi = 1.5f;

    Animator anim;
    bool isDead = false;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void TakeDamage(float damage)
    {
      
        if (isDead) return;

        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true; 

        if (anim != null)
        {
            anim.SetTrigger("Dying");
        }

        EconomyManager.Instance.ParaEkle(kacAltin);

      gameObject.GetComponent<Collider>().enabled = false;
      
         GetComponent<UnityEngine.AI.NavMeshAgent>().enabled = false;
      
        StartCoroutine(YokOlmayiBekle());
    }

    IEnumerator YokOlmayiBekle()
    {
        yield return new WaitForSeconds(olumSuresi);
        // Süre dolduktan sonra WaveManager'a haber ver ve sahneden kaldýr
        WaveManager.Instance.DusmanOldu(gameObject);
    }

    private void OnEnable()
    {
        // Havuz (Object Pool) sistemi için düþman yeniden doðduðunda deðerleri sýfýrla
        health = 3f;
        isDead = false;

        // Eðer yukarýda Collider veya NavMesh kapatýrsam geri açarým
        // Örnek: GetComponent<Collider>().enabled = true;
    }
}
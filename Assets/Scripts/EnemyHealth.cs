using System.Security.Cryptography;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] float health = 3f;
    [SerializeField] int kacAltin = 20;
    public void TakeDamage(float damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }
       void Die()
        {
        WaveManager.Instance.DusmanOldu(gameObject);
        EconomyManager.Instance.ParaEkle(kacAltin);
    }
    private void OnEnable()
    {
        health = 3f;

    }
}

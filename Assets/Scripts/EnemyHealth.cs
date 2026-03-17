using System.Security.Cryptography;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] float health = 3f;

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
        EconomyManager.Instance.ParaEkle(15);
    }
    private void OnEnable()
    {
        health = 3f;

    }
}

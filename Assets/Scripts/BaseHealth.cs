using UnityEngine;

public class BaseHealth : MonoBehaviour
{
    [SerializeField] float baseHealth = 5F;

    private void Start()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other == null) return;

        if (other.gameObject.CompareTag("Enemy"))
        {

            baseHealth--;
            WaveManager.Instance.DusmanOldu(other.gameObject);

            if (baseHealth <= 0)
            {
                GameOver();

            }

        }
    }

    void GameOver()
        {
        GameManager.Instance.DurumDegistir(GameManager.OyunDurumu.Kaybedildi);
            Destroy(gameObject);
        }
    }




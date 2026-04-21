using UnityEngine;

public class BaseHealth : MonoBehaviour
{
    [SerializeField] int baseHealth = 5;

    private void Start()
    {
        EventManager.Wave.OnBaseCanDegisti?.Invoke(baseHealth);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other == null) return;

        if (other.gameObject.CompareTag("Enemy"))
        {
            baseHealth--;
            EventManager.Combat.OnDusmanHavuzaDondu?.Invoke(other.gameObject);
            EventManager.Wave.OnBaseCanDegisti?.Invoke(baseHealth);
            //EventManager.OnBaseHasarAldi?.Invoke();

            if (baseHealth <= 0)
            {
                GameOver();
            }
        }
    }

    void GameOver()
    {
        EventManager.Wave.OnBaseYikildi?.Invoke();
        gameObject.SetActive(false);
    }
}